using Microsoft.EntityFrameworkCore;
using PresupuestoMaestro.Application.Interfaces;
using PresupuestoMaestro.Infrastructure.Persistence;

namespace PresupuestoMaestro.Infrastructure.Repositories;

/// <summary>
/// Implementación genérica del repositorio usando EF Core.
/// </summary>
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly BudgetDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(BudgetDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        return entity;
    }

    public Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity is not null)
        {
            _dbSet.Remove(entity);
        }
    }
}
