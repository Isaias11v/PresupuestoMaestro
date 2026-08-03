using PresupuestoMaestro.Application.Interfaces;
using PresupuestoMaestro.Domain.Entities;
using PresupuestoMaestro.Domain.Enums;

namespace PresupuestoMaestro.Application.Budgets;

public record ImportRowResult(int RowNumber, bool Inserted, string? Error);

public record ImportSummary(
    int Inserted, int Failed, IReadOnlyList<ImportRowResult> Details,
    IReadOnlyList<string> FormatErrors);

/// <summary>
/// Orquesta la importación: parsea (Infraestructura), valida que cuentas,
/// departamentos y centros de costo existan, valida la regla financiera por
/// fila e inserta en lote en una sola transacción.
/// </summary>
public class BudgetImportAppService
{
    private readonly IExcelBudgetImporter _importer;
    private readonly IUnitOfWork _uow;

    public BudgetImportAppService(IExcelBudgetImporter importer, IUnitOfWork uow)
    {
        _importer = importer;
        _uow = uow;
    }

    public async Task<ImportSummary> ImportAsync(Stream xlsx, string user)
    {
        var parsed = _importer.Parse(xlsx);

        // Catálogos en memoria para validación cruzada (cardinalidad baja)
        var accounts = (await _uow.Repository<Account>().GetAllAsync())
            .ToDictionary(a => a.AccountCode, a => a.AccountId);
        var departments = (await _uow.Repository<Department>().GetAllAsync())
            .ToDictionary(d => d.DepartmentCode, d => d.DepartmentId);
        var costCenters = (await _uow.Repository<CostCenter>().GetAllAsync())
            .ToDictionary(cc => cc.CostCenterCode, cc => cc.CostCenterId);

        var results = new List<ImportRowResult>();
        var toInsert = new List<MasterBudget>();

        foreach (var row in parsed.Rows)
        {
            if (!accounts.TryGetValue(row.AccountCode, out var accountId))
            { results.Add(new(row.RowNumber, false, $"Cuenta '{row.AccountCode}' inexistente.")); continue; }
            if (!departments.TryGetValue(row.DepartmentCode, out var departmentId))
            { results.Add(new(row.RowNumber, false, $"Departamento '{row.DepartmentCode}' inexistente.")); continue; }
            if (!costCenters.TryGetValue(row.CostCenterCode, out var costCenterId))
            { results.Add(new(row.RowNumber, false, $"Centro de costo '{row.CostCenterCode}' inexistente.")); continue; }

            if (row.MonthlyAmounts.Sum() != row.AnnualBudget)
            { results.Add(new(row.RowNumber, false, "Suma mensual distinta del presupuesto anual.")); continue; }

            toInsert.Add(new MasterBudget
            {
                FiscalYear = row.FiscalYear,
                AccountId = accountId,
                DepartmentId = departmentId,
                CostCenterId = costCenterId,
                AnnualBudget = row.AnnualBudget,
                Status = BudgetStatus.Draft.ToString(),
                CreatedBy = user,
                BudgetDetails = Enumerable.Range(0, 12)
                    .Select(i => new BudgetDetail { Month = i + 1, MonthlyAmount = row.MonthlyAmounts[i] })
                    .ToList()
            });
            results.Add(new(row.RowNumber, true, null));
        }

        foreach (var mb in toInsert)
            await _uow.MasterBudgets.AddAsync(mb);
        await _uow.SaveChangesAsync();   // una sola transacción para todo el lote

        return new ImportSummary(
            toInsert.Count, results.Count(r => !r.Inserted), results, parsed.FormatErrors);
    }
}
