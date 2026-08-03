namespace PresupuestoMaestro.Application.Interfaces;

/// <summary>
/// Contrato del patrón Unit of Work.
/// Agrupa los repositorios y centraliza el SaveChanges para mantener
/// la consistencia transaccional.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IRepository<T> Repository<T>() where T : class;
    IMasterBudgetRepository MasterBudgets { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
