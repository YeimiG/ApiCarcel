using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APICarcel.Models;

[Table("notificaciones")]
[Index("IdUsuarioDestino", Name = "idx_notificaciones_destino")]
public partial class Notificacione
{
    [Key]
    [Column("id_notificacion")]
    public int IdNotificacion { get; set; }

    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Column("id_usuario_destino")]
    public int? IdUsuarioDestino { get; set; }

    [Column("tipo_notificacion")]
    [StringLength(50)]
    public string TipoNotificacion { get; set; } = null!;

    [Column("datos")]
    public string? Datos { get; set; }

    [Column("creado_en", TypeName = "datetime")]
    public DateTime? CreadoEn { get; set; }

    [Column("entregado")]
    public bool? Entregado { get; set; }

    [ForeignKey("IdUsuarioDestino")]
    [InverseProperty("NotificacioneIdUsuarioDestinoNavigations")]
    public virtual Usuario? IdUsuarioDestinoNavigation { get; set; }

    [ForeignKey("IdUsuario")]
    [InverseProperty("NotificacioneIdUsuarioNavigations")]
    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
