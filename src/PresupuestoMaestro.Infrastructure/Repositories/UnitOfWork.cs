using System.Collections.Concurrent;
using PresupuestoMaestro.Application.Interfaces;
using PresupuestoMaestro.Infrastructure.Persistence;

namespace PresupuestoMaestro.Infrastructure.Repositories;

/// <summary>
/// Implementación del patrón Unit of Work.
/// Centraliza la gestión de transacciones y repositorios.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly BudgetDbContext _context;
    private readonly ConcurrentDictionary<Type, object> _repositories = new();
    private IMasterBudgetRepository? _masterBudgets;
    private bool _disposed;

    public UnitOfWork(BudgetDbContext context)
    {
        _context = context;
    }

    public IMasterBudgetRepository MasterBudgets =>
        _masterBudgets ??= new MasterBudgetRepository(_context);

    public IRepository<T> Repository<T>() where T : class
    {
        return (IRepository<T>)_repositories.GetOrAdd(
            typeof(T),
            _ => new Repository<T>(_context));
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _context.Dispose();
            _disposed = true;
        }

        GC.SuppressFinalize(this);
    }
}
