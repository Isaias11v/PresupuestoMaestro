using Microsoft.AspNetCore.Mvc;
using PresupuestoMaestro.Application.Auth;
using PresupuestoMaestro.Infrastructure.Services;

namespace PresupuestoMaestro.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthAppService _authService;

    public AuthController(AuthAppService authService) => _authService = authService;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { mensaje = "Usuario y contraseña son requeridos." });

        var result = await _authService.LoginAsync(request);
        if (result is null)
            return Unauthorized(new { mensaje = "Credenciales incorrectas." });

        return Ok(result);
    }
}
