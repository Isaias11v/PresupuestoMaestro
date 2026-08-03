namespace PresupuestoMaestro.Application.Budgets.Dtos;

public record BudgetDetailDto(int Month, decimal MonthlyAmount, string? Notes);

public record CreateBudgetCommand(
    int FiscalYear, int AccountId, int DepartmentId, int CostCenterId,
    decimal AnnualBudget, string CreatedBy, IReadOnlyList<BudgetDetailDto> Details);

public record UpdateBudgetCommand(
    int FiscalYear, int AccountId, int DepartmentId, int CostCenterId,
    decimal AnnualBudget, string ModifiedBy, IReadOnlyList<BudgetDetailDto> Details);

public record ApprovalCommand(string ActorUser, string? Comments);

public record BudgetResponse(
    int MasterBudgetId, int FiscalYear, int AccountId, int DepartmentId, int CostCenterId,
    decimal AnnualBudget, string Status, string? ApprovedBy, DateTime? ApprovedAt,
    string? ApprovalComments, IReadOnlyList<BudgetDetailDto> Details,
    string? AccountName, string? DepartmentName, string? CostCenterName);
