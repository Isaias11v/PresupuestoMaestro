using Microsoft.EntityFrameworkCore;
using PresupuestoMaestro.Application.Interfaces;
using PresupuestoMaestro.Domain.Entities;
using PresupuestoMaestro.Infrastructure.Persistence;

namespace PresupuestoMaestro.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio especializado de Presupuesto Maestro.
/// Incluye consultas de negocio y validación de la regla financiera.
/// </summary>
public class MasterBudgetRepository : Repository<MasterBudget>, IMasterBudgetRepository
{
    public MasterBudgetRepository(BudgetDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<MasterBudget>> GetByFiscalYearAsync(int fiscalYear)
    {
        return await _dbSet
            .Include(mb => mb.Account)
            .Include(mb => mb.Department)
            .Include(mb => mb.CostCenter)
            .Include(mb => mb.BudgetDetails)
            .Where(mb => mb.FiscalYear == fiscalYear && mb.IsActive)
            .OrderBy(mb => mb.Department.DepartmentName)
            .ThenBy(mb => mb.Account.AccountCode)
            .ToListAsync();
    }

    public async Task<MasterBudget?> GetWithDetailsAsync(int masterBudgetId)
    {
        return await _dbSet
            .Include(mb => mb.Account)
            .Include(mb => mb.Department)
            .Include(mb => mb.CostCenter)
            .Include(mb => mb.BudgetDetails.OrderBy(bd => bd.Month))
            .FirstOrDefaultAsync(mb => mb.MasterBudgetId == masterBudgetId);
    }

    public async Task<IEnumerable<MasterBudget>> GetByDepartmentAsync(int departmentId, int fiscalYear)
    {
        return await _dbSet
            .Include(mb => mb.Account)
            .Include(mb => mb.CostCenter)
            .Include(mb => mb.BudgetDetails)
            .Where(mb => mb.DepartmentId == departmentId
                      && mb.FiscalYear == fiscalYear
                      && mb.IsActive)
            .OrderBy(mb => mb.Account.AccountCode)
            .ToListAsync();
    }

    /// <summary>
    /// Valida la regla financiera: Σ MonthlyAmount == AnnualBudget.
    /// </summary>
    public async Task<bool> ValidateAnnualTotalAsync(int masterBudgetId)
    {
        var budget = await _dbSet
            .Include(mb => mb.BudgetDetails)
            .FirstOrDefaultAsync(mb => mb.MasterBudgetId == masterBudgetId);

        if (budget is null) return false;

        var monthlySum = budget.BudgetDetails.Sum(d => d.MonthlyAmount);
        return monthlySum == budget.AnnualBudget;
    }
}
