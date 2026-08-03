using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PresupuestoMaestro.Domain.Common;

namespace PresupuestoMaestro.Domain.Entities;

/// <summary>
/// Catálogo de cuentas contables.
/// Representa cada cuenta del plan de cuentas utilizado para clasificar el gasto.
/// </summary>
[Table("Cuentas", Schema = "admindb")]
public class Account : AuditableEntity
{
    [Key]
    [Column("cuenta_id")]
    public int AccountId { get; set; }

    /// <summary>
    /// Código único de la cuenta contable (ej. "5101-001").
    /// </summary>
    [Required]
    [MaxLength(50)]
    [Column("codigo_cuenta")]
    public string AccountCode { get; set; } = string.Empty;

    /// <summary>
    /// Nombre descriptivo de la cuenta (ej. "Sueldos y Salarios").
    /// </summary>
    [Required]
    [MaxLength(200)]
    [Column("nombre_cuenta")]
    public string AccountName { get; set; } = string.Empty;

    /// <summary>
    /// Descripción adicional o notas sobre la cuenta.
    /// </summary>
    [MaxLength(500)]
    [Column("descripcion")]
    public string? Description { get; set; }

    /// <summary>
    /// Naturaleza de la cuenta: "Deudora" o "Acreedora".
    /// </summary>
    [Required]
    [MaxLength(20)]
    [Column("naturaleza")]
    public string Nature { get; set; } = "Deudora";

    /// <summary>
    /// Nivel jerárquico de la cuenta (1 = grupo, 2 = subgrupo, 3 = cuenta de detalle).
    /// </summary>
    [Column("nivel")]
    public int Level { get; set; } = 1;

    /// <summary>
    /// ID de la cuenta padre para la estructura jerárquica. Null si es cuenta raíz.
    /// </summary>
    [Column("cuenta_padre_id")]
    public int? ParentAccountId { get; set; }

    // ── Navegación ──────────────────────────────────────────
    [ForeignKey(nameof(ParentAccountId))]
    public virtual Account? ParentAccount { get; set; }

    public virtual ICollection<Account> ChildAccounts { get; set; } = new List<Account>();

    public virtual ICollection<MasterBudget> MasterBudgets { get; set; } = new List<MasterBudget>();
}
