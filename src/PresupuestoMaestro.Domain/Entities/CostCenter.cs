using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PresupuestoMaestro.Domain.Common;

namespace PresupuestoMaestro.Domain.Entities;

/// <summary>
/// Catálogo de centros de costo.
/// Un centro de costo pertenece a un departamento y permite un nivel adicional
/// de clasificación del gasto.
/// </summary>
[Table("CentrosCosto", Schema = "admindb")]
public class CostCenter : AuditableEntity
{
    [Key]
    [Column("centro_costo_id")]
    public int CostCenterId { get; set; }

    /// <summary>
    /// Código único del centro de costo (ej. "CC-RH-001").
    /// </summary>
    [Required]
    [MaxLength(50)]
    [Column("codigo_centro_costo")]
    public string CostCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// Nombre descriptivo del centro de costo (ej. "Nómina Administrativa").
    /// </summary>
    [Required]
    [MaxLength(200)]
    [Column("nombre_centro_costo")]
    public string CostCenterName { get; set; } = string.Empty;

    /// <summary>
    /// FK al departamento al que pertenece este centro de costo.
    /// </summary>
    [Column("departamento_id")]
    public int DepartmentId { get; set; }

    // ── Navegación ──────────────────────────────────────────
    [ForeignKey(nameof(DepartmentId))]
    public virtual Department Department { get; set; } = null!;

    public virtual ICollection<MasterBudget> MasterBudgets { get; set; } = new List<MasterBudget>();
}
