namespace PresupuestoMaestro.Domain.Enums;

/// <summary>
/// Estados del flujo de aprobación jerárquico del presupuesto.
/// Borrador → Pendiente → Autorizado / Rechazado
/// </summary>
public enum BudgetStatus
{
    /// <summary>Borrador: El presupuesto está en edición inicial.</summary>
    Draft = 0,

    /// <summary>Pendiente: Enviado para revisión/autorización.</summary>
    Pending = 1,

    /// <summary>Autorizado: Aprobado por el responsable.</summary>
    Approved = 2,

    /// <summary>Rechazado: No aprobado, requiere correcciones.</summary>
    Rejected = 3
}
