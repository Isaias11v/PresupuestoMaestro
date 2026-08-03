using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PresupuestoMaestro.Domain.Entities;

/// <summary>
/// Presupuesto Detalle (mensual).
/// Cada registro representa el monto asignado para un mes específico
/// dentro de un Presupuesto Maestro.
/// Regla: La suma de los 12 MonthlyAmount debe ser igual al AnnualBudget del maestro.
/// </summary>
[Table("Presupuesto_Detalle", Schema = "admindb")]
public class BudgetDetail
{
    [Key]
    [Column("presupuesto_detalle_id")]
    public int BudgetDetailId { get; set; }

    /// <summary>
    /// FK al presupuesto maestro padre.
    /// </summary>
    [Column("presupuesto_maestro_id")]
    public int MasterBudgetId { get; set; }

    /// <summary>
    /// Número del mes (1 = Enero, 2 = Febrero, ..., 12 = Diciembre).
    /// </summary>
    [Required]
    [Column("mes")]
    [Range(1, 12)]
    public int Month { get; set; }

    /// <summary>
    /// Monto presupuestado para el mes.
    /// </summary>
    [Required]
    [Column("monto_mensual", TypeName = "numeric(18,2)")]
    public decimal MonthlyAmount { get; set; }

    /// <summary>
    /// Notas u observaciones opcionales para el mes.
    /// </summary>
    [MaxLength(500)]
    [Column("notas")]
    public string? Notes { get; set; }

    // ── Navegación ──────────────────────────────────────────
    [ForeignKey(nameof(MasterBudgetId))]
    public virtual MasterBudget MasterBudget { get; set; } = null!;
}
