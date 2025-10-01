using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APICarcel.Models;

[Table("usuarios")]
[Index("Correo", Name = "UQ__usuarios__2A586E0B3639FB7B", IsUnique = true)]
[Index("NombreUsuario", Name = "UQ__usuarios__D4D22D746ED3D1EB", IsUnique = true)]
public partial class Usuario
{
    [Key]
    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Column("nombre_usuario")]
    [StringLength(50)]
    public string NombreUsuario { get; set; } = null!;

    [Column("correo")]
    [StringLength(255)]
    public string Correo { get; set; } = null!;

    [Column("contrasena")]
    [StringLength(255)]
    public string Contrasena { get; set; } = null!;

    [Column("creado_en", TypeName = "datetime")]
    public DateTime? CreadoEn { get; set; }

    [Column("ultimo_inicio", TypeName = "datetime")]
    public DateTime? UltimoInicio { get; set; }

    [Column("id_permiso")]
    public int IdPermiso { get; set; }

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<Auditorium> Auditoria { get; set; } = new List<Auditorium>();

    [InverseProperty("IdUsuarioResponsableNavigation")]
    public virtual ICollection<Entorno> Entornos { get; set; } = new List<Entorno>();

    [ForeignKey("IdPermiso")]
    [InverseProperty("Usuarios")]
    public virtual Permiso IdPermisoNavigation { get; set; } = null!;

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<Interaccione> Interacciones { get; set; } = new List<Interaccione>();

    [InverseProperty("IdUsuarioDestinoNavigation")]
    public virtual ICollection<Notificacione> NotificacioneIdUsuarioDestinoNavigations { get; set; } = new List<Notificacione>();

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<Notificacione> NotificacioneIdUsuarioNavigations { get; set; } = new List<Notificacione>();

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<ProgresosUsuario> ProgresosUsuarios { get; set; } = new List<ProgresosUsuario>();
}
