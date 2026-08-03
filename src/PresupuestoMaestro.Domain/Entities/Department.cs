using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PresupuestoMaestro.Domain.Common;

namespace PresupuestoMaestro.Domain.Entities;

/// <summary>
/// Catálogo de departamentos de la organización.
/// Cada departamento agrupa centros de costo y presupuestos.
/// </summary>
[Table("Departamentos", Schema = "admindb")]
public class Department : AuditableEntity
{
    [Key]
    [Column("departamento_id")]
    public int DepartmentId { get; set; }

    /// <summary>
    /// Código único del departamento (ej. "DEPT-001").
    /// </summary>
    [Required]
    [MaxLength(50)]
    [Column("codigo_departamento")]
    public string DepartmentCode { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del departamento (ej. "Recursos Humanos").
    /// </summary>
    [Required]
    [MaxLength(200)]
    [Column("nombre_departamento")]
    public string DepartmentName { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del responsable del departamento.
    /// </summary>
    [MaxLength(200)]
    [Column("responsable")]
    public string? Manager { get; set; }

    // ── Navegación ──────────────────────────────────────────
    public virtual ICollection<CostCenter> CostCenters { get; set; } = new List<CostCenter>();

    public virtual ICollection<MasterBudget> MasterBudgets { get; set; } = new List<MasterBudget>();
}
