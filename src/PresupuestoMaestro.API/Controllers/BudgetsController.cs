using Microsoft.AspNetCore.Mvc;
using PresupuestoMaestro.Application.Budgets;
using PresupuestoMaestro.Application.Budgets.Dtos;
using PresupuestoMaestro.Application.Common;

namespace PresupuestoMaestro.API.Controllers;

/// <summary>
/// Controlador delgado del Presupuesto Maestro. No inyecta IUnitOfWork ni
/// expone entidades de dominio: delega todo a los casos de uso de Application
/// y recibe/devuelve únicamente DTOs.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class BudgetsController : ControllerBase
{
    private readonly BudgetAppService _budgets;
    private readonly BudgetImportAppService _importService;

    public BudgetsController(BudgetAppService budgets, BudgetImportAppService importService)
    {
        _budgets = budgets;
        _importService = importService;
    }

    [HttpGet("year/{fiscalYear:int}")]
    public async Task<ActionResult<IEnumerable<BudgetResponse>>> GetByFiscalYear(int fiscalYear)
        => Ok(await _budgets.GetByFiscalYearAsync(fiscalYear));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BudgetResponse>> GetById(int id)
    {
        var dto = await _budgets.GetByIdAsync(id);
        return dto is null ? NotFound(new { mensaje = "Presupuesto no encontrado." }) : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<BudgetResponse>> Create([FromBody] CreateBudgetCommand cmd)
    {
        var result = await _budgets.CreateAsync(cmd);
        return result.Success
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.MasterBudgetId }, result.Value)
            : BadRequest(new { mensaje = result.Error });
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BudgetResponse>> Update(int id, [FromBody] UpdateBudgetCommand cmd)
    {
        var result = await _budgets.UpdateAsync(id, cmd);
        return result.Success ? Ok(result.Value) : BadRequest(new { mensaje = result.Error });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _budgets.DeleteAsync(id);
        return result.Success
            ? Ok(new { mensaje = "Presupuesto eliminado." })
            : BadRequest(new { mensaje = result.Error });
    }

    [HttpPatch("{id:int}/submit")]
    public async Task<IActionResult> Submit(int id, [FromBody] ApprovalCommand cmd)
        => Resolve(await _budgets.SubmitAsync(id, cmd.ActorUser), "Presupuesto enviado a revisión.");

    [HttpPatch("{id:int}/approve")]
    public async Task<IActionResult> Approve(int id, [FromBody] ApprovalCommand cmd)
        => Resolve(await _budgets.ApproveAsync(id, cmd), "Presupuesto autorizado.");

    [HttpPatch("{id:int}/reject")]
    public async Task<IActionResult> Reject(int id, [FromBody] ApprovalCommand cmd)
        => Resolve(await _budgets.RejectAsync(id, cmd), "Presupuesto rechazado.");

    [HttpPost("import")]
    public async Task<ActionResult<ImportSummary>> Import(IFormFile file, [FromQuery] string user)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { mensaje = "Archivo .xlsx vacío o no enviado." });

        await using var stream = file.OpenReadStream();
        var summary = await _importService.ImportAsync(stream, user);
        return Ok(summary);
    }

    private IActionResult Resolve(Result<bool> r, string okMessage)
        => r.Success ? Ok(new { mensaje = okMessage }) : BadRequest(new { mensaje = r.Error });
}
