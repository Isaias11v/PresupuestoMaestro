using Microsoft.EntityFrameworkCore;
using PresupuestoMaestro.Application.Auth;
using PresupuestoMaestro.Application.Interfaces;
using PresupuestoMaestro.Infrastructure.Persistence;

namespace PresupuestoMaestro.Infrastructure.Services;

public class AuthAppService
{
    private readonly BudgetDbContext _context;
    private readonly IJwtService _jwt;

    public AuthAppService(BudgetDbContext context, IJwtService jwt)
    {
        _context = context;
        _jwt = jwt;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _context.AppUsers
            .Include(u => u.Department)
            .FirstOrDefaultAsync(u => u.Username == request.Username && u.IsActive);

        if (user is null) return null;
        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash)) return null;

        user.LastLoginAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        var token = _jwt.GenerateToken(user);

        return new LoginResponse(
            Token: token,
            Username: user.Username,
            DisplayName: user.DisplayName,
            Role: user.Role.ToString().ToLower(),
            DepartmentId: user.DepartmentId,
            DepartmentName: user.Department?.DepartmentName
        );
    }
}
