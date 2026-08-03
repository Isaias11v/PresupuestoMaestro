namespace PresupuestoMaestro.Domain.Entities;

/// <summary>
/// Alerta dirigida a un usuario (capturador o autorizador) generada por las
/// transiciones del workflow. El frontend la consulta por polling.
/// </summary>
public class Notification
{
    public int NotificationId { get; set; }

    /// <summary>Usuario destinatario (capturador o autorizador).</summary>
    public string Recipient { get; set; } = string.Empty;

    /// <summary>Presupuesto relacionado (opcional).</summary>
    public int? MasterBudgetId { get; set; }

    /// <summary>Tipo/categoría de la alerta (Pending, Approved, Rejected, ...).</summary>
    public string Type { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
