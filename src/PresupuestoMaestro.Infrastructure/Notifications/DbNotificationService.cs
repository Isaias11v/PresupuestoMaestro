using PresupuestoMaestro.Application.Interfaces;
using PresupuestoMaestro.Domain.Entities;
using PresupuestoMaestro.Domain.Enums;
using PresupuestoMaestro.Infrastructure.Persistence;

namespace PresupuestoMaestro.Infrastructure.Notifications;

/// <summary>
/// Persiste alertas en la tabla notifications según la transición:
///  - Pending  → notifica al autorizador (responsable del departamento).
///  - Approved → notifica al capturador (CreatedBy).
///  - Rejected → notifica al capturador (CreatedBy).
/// El frontend las consume por polling.
/// </summary>
public class DbNotificationService : INotificationService
{
    private readonly BudgetDbContext _context;
    public DbNotificationService(BudgetDbContext context) => _context = context;

    public async Task NotifyStatusChangeAsync(MasterBudget budget, BudgetStatus newStatus, string actor)
    {
        string recipient;
        string message;

        switch (newStatus)
        {
            case BudgetStatus.Pending:
                recipient = budget.Department?.Manager ?? "autorizador";
                message = $"El presupuesto #{budget.MasterBudgetId} fue enviado a revisión por {actor}.";
                break;
            case BudgetStatus.Approved:
                recipient = budget.CreatedBy;
                message = $"Tu presupuesto #{budget.MasterBudgetId} fue autorizado por {actor}.";
                break;
            case BudgetStatus.Rejected:
                recipient = budget.CreatedBy;
                message = $"Tu presupuesto #{budget.MasterBudgetId} fue rechazado por {actor}.";
                break;
            default:
                return; // Draft u otros estados no generan alerta
        }

        _context.Notifications.Add(new Notification
        {
            Recipient = recipient,
            MasterBudgetId = budget.MasterBudgetId,
            Type = newStatus.ToString(),
            Message = message
        });

        await _context.SaveChangesAsync();
    }
}
