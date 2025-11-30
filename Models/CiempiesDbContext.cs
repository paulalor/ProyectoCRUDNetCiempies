using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace EjemploBD.Models;

public partial class CiempiesDbContext : DbContext
{
    public CiempiesDbContext()
    {
    }

    public CiempiesDbContext(DbContextOptions<CiempiesDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Asistencia> Asistencias { get; set; }

    public virtual DbSet<Colegio> Colegios { get; set; }

    public virtual DbSet<ColegioJornadum> ColegioJornada { get; set; }

    public virtual DbSet<Estudiante> Estudiantes { get; set; }

    public virtual DbSet<Jornada> Jornadas { get; set; }

    public virtual DbSet<Monitore> Monitores { get; set; }

    public virtual DbSet<Ruta> Rutas { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Zona> Zonas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Asistencia>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("asistencias");

            entity.HasIndex(e => new { e.FkColegio, e.Fecha }, "idx_asis_colegio_fecha");

            entity.HasIndex(e => e.FkEstudiante, "idx_asis_estudiante");

            entity.HasIndex(e => e.Fecha, "idx_asis_fecha");

            entity.HasIndex(e => e.FkMonitor, "idx_asis_monitor");

            entity.HasIndex(e => new { e.FkEstudiante, e.Fecha, e.TipoRecorrido }, "uk_asistencia_unica").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.EstadoAsistencia)
                .HasMaxLength(20)
                .HasComment("PRESENTE, AUSENTE, JUSTIFICADO")
                .HasColumnName("estado_asistencia");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.FkColegio).HasColumnName("fk_colegio");
            entity.Property(e => e.FkEstudiante).HasColumnName("fk_estudiante");
            entity.Property(e => e.FkMonitor).HasColumnName("fk_monitor");
            entity.Property(e => e.HoraRegistro)
                .HasColumnType("time")
                .HasColumnName("hora_registro");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(500)
                .HasColumnName("observaciones");
            entity.Property(e => e.TipoRecorrido)
                .HasMaxLength(20)
                .HasComment("IDA, REGRESO")
                .HasColumnName("tipo_recorrido");

            entity.HasOne(d => d.FkColegioNavigation).WithMany(p => p.Asistencia)
                .HasForeignKey(d => d.FkColegio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_asis_colegio");

            entity.HasOne(d => d.FkEstudianteNavigation).WithMany(p => p.Asistencia)
                .HasForeignKey(d => d.FkEstudiante)
                .HasConstraintName("fk_asis_estudiante");

            entity.HasOne(d => d.FkMonitorNavigation).WithMany(p => p.Asistencia)
                .HasForeignKey(d => d.FkMonitor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_asis_monitor");
        });

        modelBuilder.Entity<Colegio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("colegios");

            entity.HasIndex(e => e.FkZona, "idx_colegio_zona");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("activo");
            entity.Property(e => e.FkZona).HasColumnName("fk_zona");
            entity.Property(e => e.NombreColegio)
                .HasMaxLength(200)
                .HasColumnName("nombre_colegio");

            entity.HasOne(d => d.FkZonaNavigation).WithMany(p => p.Colegios)
                .HasForeignKey(d => d.FkZona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_colegio_zona");
        });

        modelBuilder.Entity<ColegioJornadum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("colegio_jornada");

            entity.HasIndex(e => e.FkColegio, "idx_coljor_colegio");

            entity.HasIndex(e => e.FkJornada, "idx_coljor_jornada");

            entity.HasIndex(e => new { e.FkColegio, e.FkJornada }, "uk_colegio_jornada").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activa)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("activa");
            entity.Property(e => e.FkColegio).HasColumnName("fk_colegio");
            entity.Property(e => e.FkJornada).HasColumnName("fk_jornada");

            entity.HasOne(d => d.FkColegioNavigation).WithMany(p => p.ColegioJornada)
                .HasForeignKey(d => d.FkColegio)
                .HasConstraintName("fk_coljor_colegio");

            entity.HasOne(d => d.FkJornadaNavigation).WithMany(p => p.ColegioJornada)
                .HasForeignKey(d => d.FkJornada)
                .HasConstraintName("fk_coljor_jornada");
        });

        modelBuilder.Entity<Estudiante>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("estudiantes");

            entity.HasIndex(e => e.Activo, "idx_estudiante_activo");

            entity.HasIndex(e => e.FkColegio, "idx_estudiante_colegio");

            entity.HasIndex(e => e.EstadoInscripcion, "idx_estudiante_estado_insc");

            entity.HasIndex(e => e.FkJornada, "idx_estudiante_jornada");

            entity.HasIndex(e => e.FkRuta, "idx_estudiante_ruta");

            entity.HasIndex(e => e.NumId, "uk_estudiante_numid").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("activo");
            entity.Property(e => e.Curso)
                .HasMaxLength(50)
                .HasColumnName("curso");
            entity.Property(e => e.Direccion)
                .HasMaxLength(200)
                .HasColumnName("direccion");
            entity.Property(e => e.DireccionAcudiente)
                .HasMaxLength(300)
                .HasColumnName("direccion_acudiente");
            entity.Property(e => e.Discapacidad)
                .HasMaxLength(200)
                .HasColumnName("discapacidad");
            entity.Property(e => e.EmailAcudiente)
                .HasMaxLength(150)
                .HasColumnName("email_acudiente");
            entity.Property(e => e.Eps)
                .HasMaxLength(100)
                .HasColumnName("eps");
            entity.Property(e => e.EstadoInscripcion)
                .HasMaxLength(20)
                .HasDefaultValueSql("'ACTIVA'")
                .HasComment("ACTIVA, SUSPENDIDA, FINALIZADA")
                .HasColumnName("estado_inscripcion");
            entity.Property(e => e.Etnia)
                .HasMaxLength(100)
                .HasColumnName("etnia");
            entity.Property(e => e.FechaInscripcion).HasColumnName("fecha_inscripcion");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.FechaRegistro).HasColumnName("fecha_registro");
            entity.Property(e => e.FkColegio).HasColumnName("fk_colegio");
            entity.Property(e => e.FkJornada).HasColumnName("fk_jornada");
            entity.Property(e => e.FkRuta).HasColumnName("fk_ruta");
            entity.Property(e => e.NombreAcudiente)
                .HasMaxLength(300)
                .HasColumnName("nombre_acudiente");
            entity.Property(e => e.NumId)
                .HasMaxLength(50)
                .HasColumnName("num_id");
            entity.Property(e => e.ObservacionesInscripcion)
                .HasMaxLength(500)
                .HasColumnName("observaciones_inscripcion");
            entity.Property(e => e.PrimerApellido)
                .HasMaxLength(100)
                .HasColumnName("primer_apellido");
            entity.Property(e => e.PrimerNombre)
                .HasMaxLength(100)
                .HasColumnName("primer_nombre");
            entity.Property(e => e.SegundoApellido)
                .HasMaxLength(100)
                .HasColumnName("segundo_apellido");
            entity.Property(e => e.SegundoNombre)
                .HasMaxLength(100)
                .HasColumnName("segundo_nombre");
            entity.Property(e => e.Sexo)
                .HasMaxLength(10)
                .HasColumnName("sexo");
            entity.Property(e => e.TelefonoAcudiente)
                .HasMaxLength(20)
                .HasColumnName("telefono_acudiente");
            entity.Property(e => e.TipoId)
                .HasMaxLength(50)
                .HasColumnName("tipo_id");

            entity.HasOne(d => d.FkColegioNavigation).WithMany(p => p.Estudiantes)
                .HasForeignKey(d => d.FkColegio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_estudiante_colegio");

            entity.HasOne(d => d.FkJornadaNavigation).WithMany(p => p.Estudiantes)
                .HasForeignKey(d => d.FkJornada)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_estudiante_jornada");

            entity.HasOne(d => d.FkRutaNavigation).WithMany(p => p.Estudiantes)
                .HasForeignKey(d => d.FkRuta)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_estudiante_ruta");
        });

        modelBuilder.Entity<Jornada>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("jornadas");

            entity.HasIndex(e => e.FkZona, "idx_jornada_zona");

            entity.HasIndex(e => e.CodJornada, "uk_cod_jornada").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activa)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("activa");
            entity.Property(e => e.CodJornada)
                .HasMaxLength(50)
                .HasColumnName("cod_jornada");
            entity.Property(e => e.FkZona).HasColumnName("fk_zona");
            entity.Property(e => e.NombreJornada)
                .HasMaxLength(100)
                .HasColumnName("nombre_jornada");

            entity.HasOne(d => d.FkZonaNavigation).WithMany(p => p.Jornada)
                .HasForeignKey(d => d.FkZona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_jornada_zona");
        });

        modelBuilder.Entity<Monitore>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("monitores");

            entity.HasIndex(e => e.FkJornada, "idx_monitor_jornada");

            entity.HasIndex(e => e.FkZona, "idx_monitor_zona");

            entity.HasIndex(e => e.FkUsuario, "uk_usuario_monitor").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("activo");
            entity.Property(e => e.FechaAsignacion).HasColumnName("fecha_asignacion");
            entity.Property(e => e.FkJornada).HasColumnName("fk_jornada");
            entity.Property(e => e.FkUsuario).HasColumnName("fk_usuario");
            entity.Property(e => e.FkZona).HasColumnName("fk_zona");

            entity.HasOne(d => d.FkJornadaNavigation).WithMany(p => p.Monitores)
                .HasForeignKey(d => d.FkJornada)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_monitor_jornada");

            entity.HasOne(d => d.FkUsuarioNavigation).WithOne(p => p.Monitore)
                .HasForeignKey<Monitore>(d => d.FkUsuario)
                .HasConstraintName("fk_monitor_usuario");

            entity.HasOne(d => d.FkZonaNavigation).WithMany(p => p.Monitores)
                .HasForeignKey(d => d.FkZona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_monitor_zona");
        });

        modelBuilder.Entity<Ruta>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("rutas");

            entity.HasIndex(e => e.FkZona, "idx_ruta_zona");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activa)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("activa");
            entity.Property(e => e.FkZona).HasColumnName("fk_zona");
            entity.Property(e => e.NombreRuta)
                .HasMaxLength(200)
                .HasColumnName("nombre_ruta");
            entity.Property(e => e.TipoRuta)
                .HasMaxLength(20)
                .HasComment("IDA, REGRESO")
                .HasColumnName("tipo_ruta");

            entity.HasOne(d => d.FkZonaNavigation).WithMany(p => p.Ruta)
                .HasForeignKey(d => d.FkZona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ruta_zona");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("usuarios");

            entity.HasIndex(e => e.Rol, "idx_usuario_rol");

            entity.HasIndex(e => e.Email, "uk_email").IsUnique();

            entity.HasIndex(e => e.NumId, "uk_num_id").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("activo");
            entity.Property(e => e.Contrasena)
                .HasMaxLength(255)
                .HasComment("Encriptada con BCrypt")
                .HasColumnName("contrasena");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.NumId)
                .HasMaxLength(50)
                .HasColumnName("num_id");
            entity.Property(e => e.PrimerApellido)
                .HasMaxLength(100)
                .HasColumnName("primer_apellido");
            entity.Property(e => e.PrimerNombre)
                .HasMaxLength(100)
                .HasColumnName("primer_nombre");
            entity.Property(e => e.Rol)
                .HasMaxLength(20)
                .HasComment("ADMINISTRADOR, ENCARGADO, MONITOR")
                .HasColumnName("rol");
            entity.Property(e => e.SegundoApellido)
                .HasMaxLength(100)
                .HasColumnName("segundo_apellido");
            entity.Property(e => e.SegundoNombre)
                .HasMaxLength(100)
                .HasColumnName("segundo_nombre");
            entity.Property(e => e.TipoId)
                .HasMaxLength(50)
                .HasColumnName("tipo_id");
        });

        modelBuilder.Entity<Zona>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("zonas");

            entity.HasIndex(e => e.CodZona, "uk_cod_zona").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activa)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("activa");
            entity.Property(e => e.CodZona)
                .HasMaxLength(50)
                .HasColumnName("cod_zona");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(500)
                .HasColumnName("descripcion");
            entity.Property(e => e.NombreZona)
                .HasMaxLength(200)
                .HasColumnName("nombre_zona");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
