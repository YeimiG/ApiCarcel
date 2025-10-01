using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APICarcel.Models;

[Table("entornos")]
[Index("NombreEntorno", Name = "UQ__entornos__DE210B22727E385D", IsUnique = true)]
[Index("RutaNivel", Name = "idx_entornos_ruta")]
public partial class Entorno
{
    [Key]
    [Column("id_entorno")]
    public int IdEntorno { get; set; }

    [Column("nombre_entorno")]
    [StringLength(100)]
    public string NombreEntorno { get; set; } = null!;

    [Column("ruta_nivel")]
    [StringLength(255)]
    public string RutaNivel { get; set; } = null!;

    [Column("configuracion")]
    public string? Configuracion { get; set; }

    [Column("creado_en", TypeName = "datetime")]
    public DateTime? CreadoEn { get; set; }

    [Column("ultima_modificacion", TypeName = "datetime")]
    public DateTime? UltimaModificacion { get; set; }

    [Column("id_usuario_responsable")]
    public int? IdUsuarioResponsable { get; set; }

    [ForeignKey("IdUsuarioResponsable")]
    [InverseProperty("Entornos")]
    public virtual Usuario? IdUsuarioResponsableNavigation { get; set; }
}
