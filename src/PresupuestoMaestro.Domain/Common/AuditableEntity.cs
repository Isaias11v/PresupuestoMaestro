namespace PresupuestoMaestro.Domain.Common;

/// <summary>
/// Clase base que provee campos de auditoría para todas las entidades principales.
/// Registra quién creó, modificó y las fechas correspondientes.
/// </summary>
public abstract class AuditableEntity
{
    /// <summary>
    /// Nombre o identificador del usuario que creó el registro.
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// Fecha y hora (UTC) en que se creó el registro.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Nombre o identificador del último usuario que modificó el registro.
    /// </summary>
    public string? LastModifiedBy { get; set; }

    /// <summary>
    /// Fecha y hora (UTC) de la última modificación.
    /// </summary>
    public DateTime? LastModifiedAt { get; set; }

    /// <summary>
    /// Indica si el registro está activo (borrado lógico).
    /// </summary>
    public bool IsActive { get; set; } = true;
}
