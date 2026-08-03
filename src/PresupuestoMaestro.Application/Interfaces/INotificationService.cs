using PresupuestoMaestro.Domain.Entities;
using PresupuestoMaestro.Domain.Enums;

namespace PresupuestoMaestro.Application.Interfaces;

/// <summary>
/// Despacha alertas al panel de notificaciones a partir de las transiciones
/// del workflow. Se invoca DESPUÉS de persistir el cambio de estado, nunca
/// dentro de la misma operación, para no acoplar la persistencia al envío.
/// </summary>
public interface INotificationService
{
    Task NotifyStatusChangeAsync(MasterBudget budget, BudgetStatus newStatus, string actor);
}
