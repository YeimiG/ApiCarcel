using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APICarcel.Models;

[Table("progresos_usuarios")]
[Index("IdUsuario", "IdProceso", Name = "idx_progreso_usuario_proceso")]
public partial class ProgresosUsuario
{
    [Key]
    [Column("id_progreso")]
    public int IdProgreso { get; set; }

    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Column("id_proceso")]
    public int IdProceso { get; set; }

    [Column("etapa_actual")]
    [StringLength(100)]
    public string EtapaActual { get; set; } = null!;

    [Column("porcentaje")]
    public int Porcentaje { get; set; }

    [Column("datos_especificos")]
    public string? DatosEspecificos { get; set; }

    [Column("ultima_actualizacion", TypeName = "datetime")]
    public DateTime? UltimaActualizacion { get; set; }

    [ForeignKey("IdProceso")]
    [InverseProperty("ProgresosUsuarios")]
    public virtual Proceso IdProcesoNavigation { get; set; } = null!;

    [ForeignKey("IdUsuario")]
    [InverseProperty("ProgresosUsuarios")]
    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
