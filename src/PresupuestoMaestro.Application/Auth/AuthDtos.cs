using PresupuestoMaestro.Domain.Enums;

namespace PresupuestoMaestro.Application.Auth;

public record LoginRequest(string Username, string Password);

public record LoginResponse(
    string Token,
    string Username,
    string DisplayName,
    string Role,
    int? DepartmentId,
    string? DepartmentName
);
