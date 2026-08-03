using PresupuestoMaestro.Application.Interfaces;
using PresupuestoMaestro.Domain.Entities;

namespace PresupuestoMaestro.Application.Notifications;

public record NotificationDto(
    int NotificationId, string Type, string Message, bool IsRead,
    int? MasterBudgetId, DateTime CreatedAt);

/// <summary>
/// Consulta y marca como leídas las alertas del panel de notificaciones.
/// El despacho (creación) lo hace INotificationService desde el workflow.
/// </summary>
public class NotificationAppService
{
    private readonly IUnitOfWork _uow;
    public NotificationAppService(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<NotificationDto>> GetForRecipientAsync(string recipient, bool onlyUnread)
    {
        var all = await _uow.Repository<Notification>().GetAllAsync();
        return all
            .Where(n => n.Recipient == recipient && (!onlyUnread || !n.IsRead))
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationDto(
                n.NotificationId, n.Type, n.Message, n.IsRead, n.MasterBudgetId, n.CreatedAt));
    }

    public async Task MarkAsReadAsync(int notificationId)
    {
        var n = await _uow.Repository<Notification>().GetByIdAsync(notificationId);
        if (n is null) return;
        n.IsRead = true;
        await _uow.Repository<Notification>().UpdateAsync(n);
        await _uow.SaveChangesAsync();
    }
}
