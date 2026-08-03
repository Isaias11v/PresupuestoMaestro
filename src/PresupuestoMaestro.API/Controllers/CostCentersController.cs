using Microsoft.AspNetCore.Mvc;
using PresupuestoMaestro.Application.Interfaces;
using PresupuestoMaestro.Domain.Entities;

namespace PresupuestoMaestro.API.Controllers;

/// <summary>
/// Controlador para gestión de centros de costo.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CostCentersController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CostCentersController> _logger;

    public CostCentersController(IUnitOfWork unitOfWork, ILogger<CostCentersController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CostCenter>>> GetAll()
    {
        var costCenters = await _unitOfWork.Repository<CostCenter>().GetAllAsync();
        return Ok(costCenters);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CostCenter>> GetById(int id)
    {
        var costCenter = await _unitOfWork.Repository<CostCenter>().GetByIdAsync(id);
        if (costCenter is null)
            return NotFound(new { mensaje = "Centro de costo no encontrado." });

        return Ok(costCenter);
    }

    [HttpPost]
    public async Task<ActionResult<CostCenter>> Create([FromBody] CostCenter costCenter)
    {
        await _unitOfWork.Repository<CostCenter>().AddAsync(costCenter);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Centro de costo creado: {Code} - {Name}",
            costCenter.CostCenterCode, costCenter.CostCenterName);

        return CreatedAtAction(nameof(GetById),
            new { id = costCenter.CostCenterId }, costCenter);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CostCenter costCenter)
    {
        var existing = await _unitOfWork.Repository<CostCenter>().GetByIdAsync(id);
        if (existing is null)
            return NotFound(new { mensaje = "Centro de costo no encontrado." });

        existing.CostCenterCode = costCenter.CostCenterCode;
        existing.CostCenterName = costCenter.CostCenterName;
        existing.DepartmentId = costCenter.DepartmentId;
        existing.LastModifiedBy = costCenter.LastModifiedBy;

        await _unitOfWork.Repository<CostCenter>().UpdateAsync(existing);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _unitOfWork.Repository<CostCenter>().GetByIdAsync(id);
        if (existing is null)
            return NotFound(new { mensaje = "Centro de costo no encontrado." });

        existing.IsActive = false;
        await _unitOfWork.Repository<CostCenter>().UpdateAsync(existing);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Centro de costo desactivado: {Id}", id);
        return NoContent();
    }
}
