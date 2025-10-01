using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace APICarcel.Models;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Animacione> Animaciones { get; set; }

    public virtual DbSet<Auditorium> Auditoria { get; set; }

    public virtual DbSet<Entorno> Entornos { get; set; }

    public virtual DbSet<Interaccione> Interacciones { get; set; }

    public virtual DbSet<Notificacione> Notificaciones { get; set; }

    public virtual DbSet<Permiso> Permisos { get; set; }

    public virtual DbSet<Proceso> Procesos { get; set; }

    public virtual DbSet<ProgresosUsuario> ProgresosUsuarios { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Animacione>(entity =>
        {
            entity.HasKey(e => e.IdAnimacion).HasName("PK__animacio__1B89AB48C21EE84D");

            entity.Property(e => e.RequiereRolEstudiante).HasDefaultValue(false);
            entity.Property(e => e.RequiereRolMaestro).HasDefaultValue(false);

            entity.HasOne(d => d.IdProcesoNavigation).WithMany(p => p.Animaciones)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__animacion__id_pr__5812160E");
        });

        modelBuilder.Entity<Auditorium>(entity =>
        {
            entity.HasKey(e => e.IdLog).HasName("PK__auditori__6CC851FE84AE27AB");

            entity.Property(e => e.FechaAccion).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Auditoria).HasConstraintName("FK__auditoria__id_us__619B8048");
        });

        modelBuilder.Entity<Entorno>(entity =>
        {
            entity.HasKey(e => e.IdEntorno).HasName("PK__entornos__50AFA166C5733B35");

            entity.Property(e => e.CreadoEn).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.IdUsuarioResponsableNavigation).WithMany(p => p.Entornos)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__entornos__id_usu__5165187F");
        });

        modelBuilder.Entity<Interaccione>(entity =>
        {
            entity.HasKey(e => e.IdInteraccion).HasName("PK__interacc__0152426CC23C633C");

            entity.Property(e => e.FechaInteraccion).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Interacciones).HasConstraintName("FK__interacci__id_us__4CA06362");
        });

        modelBuilder.Entity<Notificacione>(entity =>
        {
            entity.HasKey(e => e.IdNotificacion).HasName("PK__notifica__8270F9A51619CCCA");

            entity.Property(e => e.CreadoEn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Entregado).HasDefaultValue(false);

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.NotificacioneIdUsuarioNavigations).HasConstraintName("FK_Notif_Usuario");

            entity.HasOne(d => d.IdUsuarioDestinoNavigation).WithMany(p => p.NotificacioneIdUsuarioDestinoNavigations).HasConstraintName("FK_Notif_UsuarioDestino");
        });

        modelBuilder.Entity<Permiso>(entity =>
        {
            entity.HasKey(e => e.IdPermiso).HasName("PK__permisos__228F224FF6EA665F");
        });

        modelBuilder.Entity<Proceso>(entity =>
        {
            entity.HasKey(e => e.IdProceso).HasName("PK__procesos__4D1766E43EFD28A2");

            entity.Property(e => e.CreadoEn).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<ProgresosUsuario>(entity =>
        {
            entity.HasKey(e => e.IdProgreso).HasName("PK__progreso__D5CCDD4B1653DEED");

            entity.Property(e => e.UltimaActualizacion).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.IdProcesoNavigation).WithMany(p => p.ProgresosUsuarios).HasConstraintName("FK__progresos__id_pr__48CFD27E");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.ProgresosUsuarios).HasConstraintName("FK__progresos__id_us__47DBAE45");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__usuarios__4E3E04AD2B115430");

            entity.Property(e => e.CreadoEn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IdPermiso).HasDefaultValueSql("([dbo].[ObtenerIdPermisoPorNombre]('estudiante'))");

            entity.HasOne(d => d.IdPermisoNavigation).WithMany(p => p.Usuarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__usuarios__id_per__3E52440B");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
