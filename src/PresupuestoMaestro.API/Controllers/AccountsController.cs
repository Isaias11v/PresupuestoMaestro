using Microsoft.AspNetCore.Mvc;
using PresupuestoMaestro.Application.Interfaces;
using PresupuestoMaestro.Domain.Entities;

namespace PresupuestoMaestro.API.Controllers;

/// <summary>
/// Controlador para gestión de cuentas contables.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AccountsController> _logger;

    public AccountsController(IUnitOfWork unitOfWork, ILogger<AccountsController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todas las cuentas contables activas.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Account>>> GetAll()
    {
        var accounts = await _unitOfWork.Repository<Account>().GetAllAsync();
        return Ok(accounts);
    }

    /// <summary>
    /// Obtiene una cuenta contable por su ID.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Account>> GetById(int id)
    {
        var account = await _unitOfWork.Repository<Account>().GetByIdAsync(id);
        if (account is null)
            return NotFound(new { mensaje = "Cuenta contable no encontrada." });

        return Ok(account);
    }

    /// <summary>
    /// Crea una nueva cuenta contable.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Account>> Create([FromBody] Account account)
    {
        await _unitOfWork.Repository<Account>().AddAsync(account);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Cuenta contable creada: {Code} - {Name}",
            account.AccountCode, account.AccountName);

        return CreatedAtAction(nameof(GetById),
            new { id = account.AccountId }, account);
    }

    /// <summary>
    /// Actualiza una cuenta contable existente.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Account account)
    {
        var existing = await _unitOfWork.Repository<Account>().GetByIdAsync(id);
        if (existing is null)
            return NotFound(new { mensaje = "Cuenta contable no encontrada." });

        existing.AccountCode = account.AccountCode;
        existing.AccountName = account.AccountName;
        existing.Description = account.Description;
        existing.Nature = account.Nature;
        existing.Level = account.Level;
        existing.ParentAccountId = account.ParentAccountId;
        existing.LastModifiedBy = account.LastModifiedBy;

        await _unitOfWork.Repository<Account>().UpdateAsync(existing);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Elimina (borrado lógico) una cuenta contable.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _unitOfWork.Repository<Account>().GetByIdAsync(id);
        if (existing is null)
            return NotFound(new { mensaje = "Cuenta contable no encontrada." });

        existing.IsActive = false;
        await _unitOfWork.Repository<Account>().UpdateAsync(existing);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Cuenta contable desactivada: {Id}", id);
        return NoContent();
    }
}
