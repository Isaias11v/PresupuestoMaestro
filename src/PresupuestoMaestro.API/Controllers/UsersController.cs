using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresupuestoMaestro.Application.Users.Dtos;
using PresupuestoMaestro.Infrastructure.Services;

namespace PresupuestoMaestro.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly UserAppService _userService;

    public UsersController(UserAppService userService) => _userService = userService;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _userService.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userService.GetByIdAsync(id);
        return user is null ? NotFound(new { mensaje = "Usuario no encontrado." }) : Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
    {
        var (user, error) = await _userService.CreateAsync(request);
        if (error is not null) return Conflict(new { mensaje = error });
        return CreatedAtAction(nameof(GetById), new { id = user!.Id }, user);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequest request)
    {
        var (ok, error) = await _userService.UpdateAsync(id, request);
        if (!ok) return error == "Usuario no encontrado."
            ? NotFound(new { mensaje = error })
            : Conflict(new { mensaje = error });
        return NoContent();
    }
}
