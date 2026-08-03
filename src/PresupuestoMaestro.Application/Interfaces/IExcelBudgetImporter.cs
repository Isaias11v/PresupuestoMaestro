namespace PresupuestoMaestro.Application.Interfaces;

public record BudgetImportRow(
    int RowNumber, int FiscalYear, string AccountCode, string DepartmentCode,
    string CostCenterCode, decimal AnnualBudget, decimal[] MonthlyAmounts);

public record BudgetImportParseResult(
    IReadOnlyList<BudgetImportRow> Rows, IReadOnlyList<string> FormatErrors);

/// <summary>
/// Contrato del motor de lectura de .xlsx. La implementación vive en Infrastructure
/// porque depende de una librería concreta (ClosedXML). No toca la base de datos.
/// </summary>
public interface IExcelBudgetImporter
{
    BudgetImportParseResult Parse(Stream xlsxStream);
}
