using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APICarcel.Models;

[Table("auditoria")]
public partial class Auditorium
{
    [Key]
    [Column("id_log")]
    public int IdLog { get; set; }

    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Column("tipo_accion")]
    [StringLength(50)]
    public string TipoAccion { get; set; } = null!;

    [Column("detalles")]
    public string? Detalles { get; set; }

    [Column("fecha_accion", TypeName = "datetime")]
    public DateTime? FechaAccion { get; set; }

    [ForeignKey("IdUsuario")]
    [InverseProperty("Auditoria")]
    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
