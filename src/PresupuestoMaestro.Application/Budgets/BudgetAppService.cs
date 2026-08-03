using PresupuestoMaestro.Application.Budgets.Dtos;
using PresupuestoMaestro.Application.Common;
using PresupuestoMaestro.Application.Interfaces;
using PresupuestoMaestro.Domain.Entities;
using PresupuestoMaestro.Domain.Enums;

namespace PresupuestoMaestro.Application.Budgets;

/// <summary>
/// Casos de uso del Presupuesto Maestro. Centraliza la regla financiera,
/// el mapeo entidad↔DTO (manual, sin AutoMapper) y escribe la historia de
/// estado en la misma transacción que el cambio.
/// </summary>
public class BudgetAppService
{
    private readonly IUnitOfWork _uow;
    private readonly INotificationService _notifications;

    public BudgetAppService(IUnitOfWork uow, INotificationService notifications)
    {
        _uow = uow;
        _notifications = notifications;
    }

    public async Task<IEnumerable<BudgetResponse>> GetByFiscalYearAsync(int year)
        => (await _uow.MasterBudgets.GetByFiscalYearAsync(year)).Select(Map);

    public async Task<BudgetResponse?> GetByIdAsync(int id)
    {
        var b = await _uow.MasterBudgets.GetWithDetailsAsync(id);
        return b is null ? null : Map(b);
    }

    public async Task<Result<BudgetResponse>> CreateAsync(CreateBudgetCommand cmd)
    {
        if (cmd.Details.Any() && cmd.Details.Sum(d => d.MonthlyAmount) != cmd.AnnualBudget)
            return Result<BudgetResponse>.Fail(
                "La suma de los montos mensuales no coincide con el presupuesto anual.");

        var entity = new MasterBudget
        {
            FiscalYear = cmd.FiscalYear,
            AccountId = cmd.AccountId,
            DepartmentId = cmd.DepartmentId,
            CostCenterId = cmd.CostCenterId,
            AnnualBudget = cmd.AnnualBudget,
            Status = BudgetStatus.Draft.ToString(),
            CreatedBy = cmd.CreatedBy,
            BudgetDetails = cmd.Details
                .Select(d => new BudgetDetail { Month = d.Month, MonthlyAmount = d.MonthlyAmount, Notes = d.Notes })
                .ToList()
        };

        await _uow.MasterBudgets.AddAsync(entity);
        await _uow.SaveChangesAsync();
        return Result<BudgetResponse>.Ok(Map(entity));
    }

    public async Task<Result<BudgetResponse>> UpdateAsync(int id, UpdateBudgetCommand cmd)
    {
        var budget = await _uow.MasterBudgets.GetWithDetailsAsync(id);
        if (budget is null)
            return Result<BudgetResponse>.Fail("Presupuesto no encontrado.");

        if (budget.Status != BudgetStatus.Draft.ToString())
            return Result<BudgetResponse>.Fail("Solo se pueden editar presupuestos en estado Borrador.");

        if (cmd.Details.Any() && cmd.Details.Sum(d => d.MonthlyAmount) != cmd.AnnualBudget)
            return Result<BudgetResponse>.Fail(
                "La suma de los montos mensuales no coincide con el presupuesto anual.");

        budget.FiscalYear = cmd.FiscalYear;
        budget.AccountId = cmd.AccountId;
        budget.DepartmentId = cmd.DepartmentId;
        budget.CostCenterId = cmd.CostCenterId;
        budget.AnnualBudget = cmd.AnnualBudget;
        budget.LastModifiedBy = cmd.ModifiedBy;
        budget.LastModifiedAt = DateTime.UtcNow;

        // Reemplazar detalles mensuales
        budget.BudgetDetails.Clear();
        foreach (var d in cmd.Details)
            budget.BudgetDetails.Add(new BudgetDetail
            {
                MasterBudgetId = budget.MasterBudgetId,
                Month = d.Month,
                MonthlyAmount = d.MonthlyAmount,
                Notes = d.Notes
            });

        await _uow.MasterBudgets.UpdateAsync(budget);
        await _uow.SaveChangesAsync();

        // Re-cargar con navegación para devolver nombres
        var updated = await _uow.MasterBudgets.GetWithDetailsAsync(id);
        return Result<BudgetResponse>.Ok(Map(updated!));
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var budget = await _uow.MasterBudgets.GetWithDetailsAsync(id);
        if (budget is null)
            return Result<bool>.Fail("Presupuesto no encontrado.");

        if (budget.Status != BudgetStatus.Draft.ToString())
            return Result<bool>.Fail("Solo se pueden eliminar presupuestos en estado Borrador.");

        budget.IsActive = false;
        budget.LastModifiedAt = DateTime.UtcNow;
        await _uow.MasterBudgets.UpdateAsync(budget);
        await _uow.SaveChangesAsync();
        return Result<bool>.Ok(true);
    }

    public async Task<Result<bool>> SubmitAsync(int id, string actor)
        => await TransitionAsync(id, BudgetStatus.Draft, BudgetStatus.Pending, actor, null,
               requireFinancialRule: true);

    public async Task<Result<bool>> ApproveAsync(int id, ApprovalCommand cmd)
        => await TransitionAsync(id, BudgetStatus.Pending, BudgetStatus.Approved, cmd.ActorUser, cmd.Comments);

    public async Task<Result<bool>> RejectAsync(int id, ApprovalCommand cmd)
        => await TransitionAsync(id, BudgetStatus.Pending, BudgetStatus.Rejected, cmd.ActorUser, cmd.Comments);

    private async Task<Result<bool>> TransitionAsync(
        int id, BudgetStatus from, BudgetStatus to, string actor, string? comments,
        bool requireFinancialRule = false)
    {
        var budget = await _uow.MasterBudgets.GetWithDetailsAsync(id);
        if (budget is null) return Result<bool>.Fail("Presupuesto no encontrado.");

        if (budget.Status != from.ToString())
            return Result<bool>.Fail($"Transición inválida: el presupuesto debe estar en estado {from}.");

        if (requireFinancialRule && budget.BudgetDetails.Sum(d => d.MonthlyAmount) != budget.AnnualBudget)
            return Result<bool>.Fail("La suma mensual no coincide con el presupuesto anual.");

        budget.Status = to.ToString();
        if (to is BudgetStatus.Approved or BudgetStatus.Rejected)
        {
            budget.ApprovedBy = actor;
            budget.ApprovedAt = DateTime.UtcNow;
            budget.ApprovalComments = comments;
        }

        // Auditoría inmutable de la transición (misma transacción)
        await _uow.Repository<BudgetStatusHistory>().AddAsync(new BudgetStatusHistory
        {
            MasterBudgetId = budget.MasterBudgetId,
            FromStatus = from.ToString(),
            ToStatus = to.ToString(),
            ChangedBy = actor,
            Comments = comments
        });

        await _uow.MasterBudgets.UpdateAsync(budget);
        await _uow.SaveChangesAsync();

        // Despacho de alerta DESPUÉS de persistir
        await _notifications.NotifyStatusChangeAsync(budget, to, actor);
        return Result<bool>.Ok(true);
    }

    internal static BudgetResponse Map(MasterBudget b) => new(
        b.MasterBudgetId, b.FiscalYear, b.AccountId, b.DepartmentId, b.CostCenterId,
        b.AnnualBudget, b.Status, b.ApprovedBy, b.ApprovedAt, b.ApprovalComments,
        b.BudgetDetails.OrderBy(d => d.Month)
            .Select(d => new BudgetDetailDto(d.Month, d.MonthlyAmount, d.Notes)).ToList(),
        b.Account?.AccountName, b.Department?.DepartmentName, b.CostCenter?.CostCenterName);
}
