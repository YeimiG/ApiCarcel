using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APICarcel.Models;

[Table("animaciones")]
[Index("NombreAnimacion", Name = "UQ__animacio__6C48D682FC11A5EB", IsUnique = true)]
[Index("RutaAnimacion", Name = "idx_animaciones_ruta")]
public partial class Animacione
{
    [Key]
    [Column("id_animacion")]
    public int IdAnimacion { get; set; }

    [Column("nombre_animacion")]
    [StringLength(100)]
    public string NombreAnimacion { get; set; } = null!;

    [Column("ruta_animacion")]
    [StringLength(255)]
    public string RutaAnimacion { get; set; } = null!;

    [Column("descripcion")]
    public string? Descripcion { get; set; }

    [Column("id_proceso")]
    public int? IdProceso { get; set; }

    [Column("duracion_segundos")]
    public int? DuracionSegundos { get; set; }

    [Column("tipo_animacion")]
    [StringLength(50)]
    public string? TipoAnimacion { get; set; }

    [Column("requiere_rol_estudiante")]
    public bool? RequiereRolEstudiante { get; set; }

    [Column("requiere_rol_maestro")]
    public bool? RequiereRolMaestro { get; set; }

    [ForeignKey("IdProceso")]
    [InverseProperty("Animaciones")]
    public virtual Proceso? IdProcesoNavigation { get; set; }
}
