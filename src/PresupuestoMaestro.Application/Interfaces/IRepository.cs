using PresupuestoMaestro.Domain.Entities;

namespace PresupuestoMaestro.Application.Interfaces;

/// <summary>
/// Contrato genérico para operaciones CRUD sobre cualquier entidad.
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}
