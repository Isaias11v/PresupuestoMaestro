using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PresupuestoMaestro.Domain.Entities;

/// <summary>
/// Catálogo de grupos de proveedores.
/// Mapea la tabla existente admindb.cat_grupo_proveedor.
/// No hereda AuditableEntity porque la tabla no tiene campos de auditoría.
/// </summary>
[Table("cat_grupo_proveedor", Schema = "admindb")]
public class GrupoProveedor
{
    [Key]
    [MaxLength(20)]
    [Column("clave")]
    public string Clave { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    [Column("empresa_rfc")]
    public string EmpresaRfc { get; set; } = string.Empty;

    [MaxLength(50)]
    [Column("grupo_portal")]
    public string? GrupoPortal { get; set; }
}
