using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PresupuestoMaestro.Domain.Entities;
using PresupuestoMaestro.Infrastructure.Persistence;

namespace PresupuestoMaestro.API.Controllers;

/// <summary>
/// CRUD sobre el catálogo de grupos de proveedores (cat_grupo_proveedor).
/// La PK es string (clave), por eso se inyecta DbContext directamente
/// en lugar del repositorio genérico que asume int.
/// </summary>
[ApiController]
[Route("api/grupo-proveedores")]
public class GrupoProveedoresController : ControllerBase
{
    private readonly BudgetDbContext _context;
    private readonly ILogger<GrupoProveedoresController> _logger;

    public GrupoProveedoresController(BudgetDbContext context, ILogger<GrupoProveedoresController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GrupoProveedor>>> GetAll()
    {
        var grupos = await _context.GruposProveedor
            .OrderBy(g => g.Clave)
            .ToListAsync();
        return Ok(grupos);
    }

    [HttpGet("{clave}")]
    public async Task<ActionResult<GrupoProveedor>> GetByClave(string clave)
    {
        var grupo = await _context.GruposProveedor.FindAsync(clave);
        if (grupo is null)
            return NotFound(new { mensaje = "Grupo de proveedor no encontrado." });
        return Ok(grupo);
    }

    [HttpPost]
    public async Task<ActionResult<GrupoProveedor>> Create([FromBody] GrupoProveedor grupo)
    {
        if (await _context.GruposProveedor.AnyAsync(g => g.Clave == grupo.Clave))
            return Conflict(new { mensaje = $"Ya existe un grupo con la clave '{grupo.Clave}'." });

        _context.GruposProveedor.Add(grupo);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Grupo proveedor creado: {Clave} - {Nombre}", grupo.Clave, grupo.Nombre);
        return CreatedAtAction(nameof(GetByClave), new { clave = grupo.Clave }, grupo);
    }

    [HttpPut("{clave}")]
    public async Task<IActionResult> Update(string clave, [FromBody] GrupoProveedor grupo)
    {
        var existing = await _context.GruposProveedor.FindAsync(clave);
        if (existing is null)
            return NotFound(new { mensaje = "Grupo de proveedor no encontrado." });

        existing.Nombre = grupo.Nombre;
        existing.EmpresaRfc = grupo.EmpresaRfc;
        existing.GrupoPortal = grupo.GrupoPortal;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{clave}")]
    public async Task<IActionResult> Delete(string clave)
    {
        var existing = await _context.GruposProveedor.FindAsync(clave);
        if (existing is null)
            return NotFound(new { mensaje = "Grupo de proveedor no encontrado." });

        _context.GruposProveedor.Remove(existing);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Grupo proveedor eliminado: {Clave}", clave);
        return NoContent();
    }
}
