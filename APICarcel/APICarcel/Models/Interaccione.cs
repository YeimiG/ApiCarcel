using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APICarcel.Models;

[Table("interacciones")]
[Index("IdUsuario", "FechaInteraccion", Name = "idx_interacciones_usuario_fecha")]
public partial class Interaccione
{
    [Key]
    [Column("id_interaccion")]
    public int IdInteraccion { get; set; }

    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Column("fecha_interaccion", TypeName = "datetime")]
    public DateTime? FechaInteraccion { get; set; }

    [Column("tipo_interaccion")]
    [StringLength(50)]
    public string TipoInteraccion { get; set; } = null!;

    [Column("detalles")]
    public string? Detalles { get; set; }

    [ForeignKey("IdUsuario")]
    [InverseProperty("Interacciones")]
    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
