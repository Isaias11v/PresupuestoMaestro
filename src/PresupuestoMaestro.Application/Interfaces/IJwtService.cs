using PresupuestoMaestro.Domain.Entities;

namespace PresupuestoMaestro.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(AppUser user);
}
