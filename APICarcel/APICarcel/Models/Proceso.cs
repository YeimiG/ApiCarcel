using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APICarcel.Models;

[Table("procesos")]
[Index("NombreProceso", Name = "UQ__procesos__AAFE8994C3A4D2ED", IsUnique = true)]
public partial class Proceso
{
    [Key]
    [Column("id_proceso")]
    public int IdProceso { get; set; }

    [Column("nombre_proceso")]
    [StringLength(100)]
    public string NombreProceso { get; set; } = null!;

    [Column("descripcion")]
    public string? Descripcion { get; set; }

    [Column("total_etapas")]
    public int TotalEtapas { get; set; }

    [Column("configuracion")]
    public string? Configuracion { get; set; }

    [Column("ruta_activo")]
    [StringLength(255)]
    public string? RutaActivo { get; set; }

    [Column("creado_en", TypeName = "datetime")]
    public DateTime? CreadoEn { get; set; }

    [InverseProperty("IdProcesoNavigation")]
    public virtual ICollection<Animacione> Animaciones { get; set; } = new List<Animacione>();

    [InverseProperty("IdProcesoNavigation")]
    public virtual ICollection<ProgresosUsuario> ProgresosUsuarios { get; set; } = new List<ProgresosUsuario>();
}
