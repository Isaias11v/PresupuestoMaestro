using PresupuestoMaestro.Domain.Entities;

namespace PresupuestoMaestro.Application.Interfaces;

/// <summary>
/// Contrato específico para operaciones del Presupuesto Maestro.
/// Extiende el repositorio genérico con consultas de negocio.
/// </summary>
public interface IMasterBudgetRepository : IRepository<MasterBudget>
{
    /// <summary>
    /// Obtiene todos los presupuestos de un ejercicio fiscal con sus detalles mensuales.
    /// </summary>
    Task<IEnumerable<MasterBudget>> GetByFiscalYearAsync(int fiscalYear);

    /// <summary>
    /// Obtiene un presupuesto maestro con toda su información de navegación
    /// (cuenta, departamento, centro de costo y detalles mensuales).
    /// </summary>
    Task<MasterBudget?> GetWithDetailsAsync(int masterBudgetId);

    /// <summary>
    /// Obtiene presupuestos filtrados por departamento y ejercicio.
    /// </summary>
    Task<IEnumerable<MasterBudget>> GetByDepartmentAsync(int departmentId, int fiscalYear);

    /// <summary>
    /// Valida que la suma de los detalles mensuales sea igual al presupuesto anual.
    /// </summary>
    Task<bool> ValidateAnnualTotalAsync(int masterBudgetId);
}
