using Microsoft.AspNetCore.Mvc;
using PresupuestoMaestro.Application.Notifications;

namespace PresupuestoMaestro.API.Controllers;

/// <summary>
/// Panel de notificaciones. El frontend consulta por polling con el usuario actual.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly NotificationAppService _notifications;
    public NotificationsController(NotificationAppService notifications) => _notifications = notifications;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<NotificationDto>>> Get(
        [FromQuery] string recipient, [FromQuery] bool unread = false)
        => Ok(await _notifications.GetForRecipientAsync(recipient, unread));

    [HttpPatch("{id:int}/read")]
    public async Task<IActionResult> MarkRead(int id)
    {
        await _notifications.MarkAsReadAsync(id);
        return NoContent();
    }
}
