using Microsoft.AspNetCore.Mvc;
using PresupuestoMaestro.Application.Interfaces;
using PresupuestoMaestro.Domain.Entities;

namespace PresupuestoMaestro.API.Controllers;

/// <summary>
/// Controlador para gestión de departamentos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DepartmentsController> _logger;

    public DepartmentsController(IUnitOfWork unitOfWork, ILogger<DepartmentsController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Department>>> GetAll()
    {
        var departments = await _unitOfWork.Repository<Department>().GetAllAsync();
        return Ok(departments);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Department>> GetById(int id)
    {
        var department = await _unitOfWork.Repository<Department>().GetByIdAsync(id);
        if (department is null)
            return NotFound(new { mensaje = "Departamento no encontrado." });

        return Ok(department);
    }

    [HttpPost]
    public async Task<ActionResult<Department>> Create([FromBody] Department department)
    {
        await _unitOfWork.Repository<Department>().AddAsync(department);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Departamento creado: {Code} - {Name}",
            department.DepartmentCode, department.DepartmentName);

        return CreatedAtAction(nameof(GetById),
            new { id = department.DepartmentId }, department);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Department department)
    {
        var existing = await _unitOfWork.Repository<Department>().GetByIdAsync(id);
        if (existing is null)
            return NotFound(new { mensaje = "Departamento no encontrado." });

        existing.DepartmentCode = department.DepartmentCode;
        existing.DepartmentName = department.DepartmentName;
        existing.Manager = department.Manager;
        existing.LastModifiedBy = department.LastModifiedBy;

        await _unitOfWork.Repository<Department>().UpdateAsync(existing);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _unitOfWork.Repository<Department>().GetByIdAsync(id);
        if (existing is null)
            return NotFound(new { mensaje = "Departamento no encontrado." });

        existing.IsActive = false;
        await _unitOfWork.Repository<Department>().UpdateAsync(existing);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Departamento desactivado: {Id}", id);
        return NoContent();
    }
}
