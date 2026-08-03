using ClosedXML.Excel;
using PresupuestoMaestro.Application.Interfaces;

namespace PresupuestoMaestro.Infrastructure.Excel;

/// <summary>
/// Lee un .xlsx con ClosedXML. Formato esperado (fila 1 = encabezados):
/// ejercicio | cuenta | departamento | centro_costo | presupuesto_anual | ene..dic (12 columnas)
/// Solo parsea y valida estructura/formato; no toca la base de datos.
/// </summary>
public class ClosedXmlBudgetImporter : IExcelBudgetImporter
{
    public BudgetImportParseResult Parse(Stream xlsxStream)
    {
        var rows = new List<BudgetImportRow>();
        var errors = new List<string>();

        using var wb = new XLWorkbook(xlsxStream);
        var ws = wb.Worksheets.First();
        var lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;

        for (int r = 2; r <= lastRow; r++)
        {
            var row = ws.Row(r);
            if (row.IsEmpty()) continue;

            try
            {
                var fiscalYear = (int)row.Cell(1).GetDouble();
                var accountCode = row.Cell(2).GetString().Trim();
                var departmentCode = row.Cell(3).GetString().Trim();
                var costCenterCode = row.Cell(4).GetString().Trim();
                var annual = (decimal)row.Cell(5).GetDouble();

                var months = new decimal[12];
                for (int m = 0; m < 12; m++)
                    months[m] = (decimal)row.Cell(6 + m).GetDouble();

                if (string.IsNullOrWhiteSpace(accountCode) ||
                    string.IsNullOrWhiteSpace(departmentCode) ||
                    string.IsNullOrWhiteSpace(costCenterCode))
                {
                    errors.Add($"Fila {r}: cuenta, departamento o centro de costo vacío.");
                    continue;
                }

                rows.Add(new BudgetImportRow(
                    r, fiscalYear, accountCode, departmentCode, costCenterCode, annual, months));
            }
            catch
            {
                errors.Add($"Fila {r}: formato de celda inválido (se esperaban números en los montos).");
            }
        }

        return new BudgetImportParseResult(rows, errors);
    }
}
