using PresupuestoMaestro.Domain.Enums;

namespace PresupuestoMaestro.Application.Users.Dtos;

public record UserDto(
    int Id,
    string Username,
    string DisplayName,
    string Email,
    string Role,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? LastLoginAt,
    int? DepartmentId,
    string? DepartmentName
);

public record CreateUserRequest(
    string Username,
    string DisplayName,
    string Email,
    string Password,
    AppRole Role,
    int? DepartmentId
);

public record UpdateUserRequest(
    string DisplayName,
    string Email,
    AppRole Role,
    bool IsActive,
    int? DepartmentId,
    string? NewPassword   // null = no cambiar contraseña
);
