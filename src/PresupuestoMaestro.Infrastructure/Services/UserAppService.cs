using Microsoft.EntityFrameworkCore;
using PresupuestoMaestro.Application.Users.Dtos;
using PresupuestoMaestro.Domain.Entities;
using PresupuestoMaestro.Infrastructure.Persistence;

namespace PresupuestoMaestro.Infrastructure.Services;

public class UserAppService
{
    private readonly BudgetDbContext _context;

    public UserAppService(BudgetDbContext context) => _context = context;

    public async Task<List<UserDto>> GetAllAsync()
    {
        return await _context.AppUsers
            .Include(u => u.Department)
            .OrderBy(u => u.Username)
            .Select(u => ToDto(u))
            .ToListAsync();
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await _context.AppUsers.Include(u => u.Department).FirstOrDefaultAsync(u => u.Id == id);
        return user is null ? null : ToDto(user);
    }

    public async Task<(UserDto? user, string? error)> CreateAsync(CreateUserRequest req)
    {
        if (await _context.AppUsers.AnyAsync(u => u.Username == req.Username))
            return (null, $"El usuario '{req.Username}' ya existe.");

        if (await _context.AppUsers.AnyAsync(u => u.Email == req.Email))
            return (null, $"El correo '{req.Email}' ya está registrado.");

        var user = new AppUser
        {
            Username     = req.Username.Trim(),
            DisplayName  = req.DisplayName.Trim(),
            Email        = req.Email.Trim().ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            Role         = req.Role,
            DepartmentId = req.DepartmentId,
            IsActive     = true,
            CreatedAt    = DateTime.UtcNow,
        };

        _context.AppUsers.Add(user);
        await _context.SaveChangesAsync();

        await _context.Entry(user).Reference(u => u.Department).LoadAsync();
        return (ToDto(user), null);
    }

    public async Task<(bool ok, string? error)> UpdateAsync(int id, UpdateUserRequest req)
    {
        var user = await _context.AppUsers.FindAsync(id);
        if (user is null) return (false, "Usuario no encontrado.");

        if (await _context.AppUsers.AnyAsync(u => u.Email == req.Email && u.Id != id))
            return (false, $"El correo '{req.Email}' ya está en uso.");

        user.DisplayName  = req.DisplayName.Trim();
        user.Email        = req.Email.Trim().ToLower();
        user.Role         = req.Role;
        user.IsActive     = req.IsActive;
        user.DepartmentId = req.DepartmentId;

        if (!string.IsNullOrWhiteSpace(req.NewPassword))
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);

        await _context.SaveChangesAsync();
        return (true, null);
    }

    private static UserDto ToDto(AppUser u) => new(
        u.Id, u.Username, u.DisplayName, u.Email,
        u.Role.ToString().ToLower(),
        u.IsActive, u.CreatedAt, u.LastLoginAt,
        u.DepartmentId, u.Department?.DepartmentName
    );
}
