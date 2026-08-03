using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PresupuestoMaestro.Domain.Common;
using PresupuestoMaestro.Domain.Enums;

namespace PresupuestoMaestro.Domain.Entities;

/// <summary>
/// Presupuesto Maestro (anual).
/// Representa la asignación presupuestal anual para una combinación única de
/// cuenta contable + departamento + centro de costo.
/// Regla financiera: La suma de BudgetDetails.MonthlyAmount debe ser igual a AnnualBudget.
/// </summary>
[Table("Presupuesto_Maestro", Schema = "admindb")]
public class MasterBudget : AuditableEntity
{
    [Key]
    [Column("presupuesto_maestro_id")]
    public int MasterBudgetId { get; set; }

    /// <summary>
    /// Ejercicio fiscal (ej. 2026).
    /// </summary>
    [Required]
    [Column("ejercicio")]
    public int FiscalYear { get; set; }

    /// <summary>
    /// FK a la cuenta contable asociada.
    /// </summary>
    [Column("cuenta_id")]
    public int AccountId { get; set; }

    /// <summary>
    /// FK al departamento asociado.
    /// </summary>
    [Column("departamento_id")]
    public int DepartmentId { get; set; }

    /// <summary>
    /// FK al centro de costo asociado.
    /// </summary>
    [Column("centro_costo_id")]
    public int CostCenterId { get; set; }

    /// <summary>
    /// Monto total del presupuesto anual.
    /// Debe coincidir exactamente con la suma de los 12 detalles mensuales.
    /// </summary>
    [Required]
    [Column("presupuesto_anual", TypeName = "numeric(18,2)")]
    public decimal AnnualBudget { get; set; }

    /// <summary>
    /// Estado del flujo de aprobación (Borrador, Pendiente, Autorizado, Rechazado).
    /// </summary>
    [Required]
    [Column("estatus")]
    [MaxLength(20)]
    public string Status { get; set; } = BudgetStatus.Draft.ToString();

    /// <summary>
    /// Nombre o ID del usuario que autorizó/rechazó el presupuesto.
    /// </summary>
    [MaxLength(200)]
    [Column("autorizado_por")]
    public string? ApprovedBy { get; set; }

    /// <summary>
    /// Fecha y hora en que se autorizó o rechazó.
    /// </summary>
    [Column("fecha_autorizacion")]
    public DateTime? ApprovedAt { get; set; }

    /// <summary>
    /// Comentarios del autorizador (motivo de rechazo, observaciones, etc.).
    /// </summary>
    [MaxLength(1000)]
    [Column("comentarios_autorizacion")]
    public string? ApprovalComments { get; set; }

    // ── Navegación ──────────────────────────────────────────
    [ForeignKey(nameof(AccountId))]
    public virtual Account Account { get; set; } = null!;

    [ForeignKey(nameof(DepartmentId))]
    public virtual Department Department { get; set; } = null!;

    [ForeignKey(nameof(CostCenterId))]
    public virtual CostCenter CostCenter { get; set; } = null!;

    public virtual ICollection<BudgetDetail> BudgetDetails { get; set; } = new List<BudgetDetail>();
}
