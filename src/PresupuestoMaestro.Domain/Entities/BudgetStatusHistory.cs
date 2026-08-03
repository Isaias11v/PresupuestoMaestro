namespace PresupuestoMaestro.Domain.Entities;

/// <summary>
/// Registro append-only (inmutable) de cada transición de estado del presupuesto.
/// Nunca se actualiza ni se borra: cada cambio de estado inserta una fila nueva.
/// </summary>
public class BudgetStatusHistory
{
    public int BudgetStatusHistoryId { get; set; }
    public int MasterBudgetId { get; set; }
    public string FromStatus { get; set; } = string.Empty;
    public string ToStatus { get; set; } = string.Empty;
    public string ChangedBy { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    public string? Comments { get; set; }

    public virtual MasterBudget MasterBudget { get; set; } = null!;
}
