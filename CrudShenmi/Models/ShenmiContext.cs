using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace CrudShenmi.Models;

public partial class ShenmiContext : DbContext
{
    public ShenmiContext()
    {
    }

    public ShenmiContext(DbContextOptions<ShenmiContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Accione> Acciones { get; set; }

    public virtual DbSet<Jugador> Jugadors { get; set; }

    public virtual DbSet<Mundo> Mundos { get; set; }

    public virtual DbSet<Mundo1> Mundos1 { get; set; }

    public virtual DbSet<Nivele> Niveles { get; set; }

    public virtual DbSet<Pregunta> Preguntas { get; set; }

    public virtual DbSet<ProgresoJugador> ProgresoJugadors { get; set; }

    public virtual DbSet<RespuestasJugador> RespuestasJugadors { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<RolHasAccione> RolHasAcciones { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Accione>(entity =>
        {
            entity.HasKey(e => e.IdAccion).HasName("PRIMARY");

            entity
                .ToTable("acciones")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.IdAccion)
                .HasColumnType("int(11)")
                .HasColumnName("ID_ACCION");
            entity.Property(e => e.NombreAccion)
                .HasMaxLength(45)
                .HasColumnName("NOMBRE_ACCION");
        });

        modelBuilder.Entity<Jugador>(entity =>
        {
            entity.HasKey(e => e.IdJugador).HasName("PRIMARY");

            entity
                .ToTable("jugador")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.IdJugador)
                .HasColumnType("int(11)")
                .HasColumnName("ID_JUGADOR");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasColumnName("estado");
            entity.Property(e => e.FechaRegistro).HasColumnName("FECHA_REGISTRO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
            entity.Property(e => e.Progreso)
                .HasColumnType("int(11)")
                .HasColumnName("progreso");
            entity.Property(e => e.ProgresoJugadorIdProgresoJugador)
                .HasColumnType("int(11)")
                .HasColumnName("PROGRESO_JUGADOR_ID_PROGRESO_JUGADOR");
            entity.Property(e => e.UltimaConexion).HasColumnName("ULTIMA_CONEXION");
            entity.Property(e => e.UsuarioIdUsuario)
                .HasColumnType("int(11)")
                .HasColumnName("usuario_ID_USUARIO");
        });

        modelBuilder.Entity<Mundo>(entity =>
        {
            entity.HasKey(e => e.IdMundos).HasName("PRIMARY");

            entity
                .ToTable("mundos")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.IdMundos)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("ID_MUNDOS");
            entity.Property(e => e.NombreMundo)
                .HasMaxLength(45)
                .HasColumnName("NOMBRE_MUNDO");
        });

        modelBuilder.Entity<Mundo1>(entity =>
        {
            entity.HasKey(e => e.IdMundo).HasName("PRIMARY");

            entity.ToTable("mundo");

            entity.Property(e => e.IdMundo)
                .HasColumnType("int(11)")
                .HasColumnName("id_mundo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Nivele>(entity =>
        {
            entity.HasKey(e => e.IdNiveles).HasName("PRIMARY");

            entity
                .ToTable("niveles")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.IdNiveles)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("ID_NIVELES");
            entity.Property(e => e.Completado)
                .HasColumnType("tinyint(4)")
                .HasColumnName("COMPLETADO");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.MundosIdMundos)
                .HasColumnType("int(11)")
                .HasColumnName("mundos_ID_MUNDOS");
            entity.Property(e => e.NombreNivel)
                .HasMaxLength(45)
                .HasColumnName("NOMBRE_NIVEL");
            entity.Property(e => e.PreguntasIdPreguntas)
                .HasColumnType("int(11)")
                .HasColumnName("PREGUNTAS_ID_PREGUNTAS");
            entity.Property(e => e.PuntajeMaximo)
                .HasColumnType("int(11)")
                .HasColumnName("PUNTAJE_MAXIMO");
            entity.Property(e => e.PuntajeMinimo)
                .HasColumnType("int(11)")
                .HasColumnName("PUNTAJE_MINIMO");
        });

        modelBuilder.Entity<Pregunta>(entity =>
        {
            entity.HasKey(e => e.IdPreguntas).HasName("PRIMARY");

            entity
                .ToTable("preguntas")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.IdPreguntas)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("ID_PREGUNTAS");
            entity.Property(e => e.Explicacion)
                .HasColumnType("text")
                .HasColumnName("EXPLICACION");
            entity.Property(e => e.NivelesIdNiveles)
                .HasColumnType("int(11)")
                .HasColumnName("NIVELES_ID_NIVELES");
            entity.Property(e => e.OpcionesRespuesta)
                .HasMaxLength(100)
                .HasColumnName("OPCIONES_RESPUESTA");
            entity.Property(e => e.Puntos)
                .HasColumnType("int(11)")
                .HasColumnName("PUNTOS");
            entity.Property(e => e.RespuestaCorrecta)
                .HasMaxLength(45)
                .HasColumnName("RESPUESTA_CORRECTA");
            entity.Property(e => e.RespuestasJugadorIdRespuestasJugador)
                .HasColumnType("int(11)")
                .HasColumnName("RESPUESTAS_JUGADOR_ID_RESPUESTAS_JUGADOR");
            entity.Property(e => e.TextoPregunta)
                .HasColumnType("text")
                .HasColumnName("TEXTO_PREGUNTA");
        });

        modelBuilder.Entity<ProgresoJugador>(entity =>
        {
            entity.HasKey(e => e.IdProgresoJugador).HasName("PRIMARY");

            entity
                .ToTable("progreso_jugador")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.IdProgresoJugador)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("ID_PROGRESO_JUGADOR");
            entity.Property(e => e.FechaCompletado)
                .HasColumnType("datetime")
                .HasColumnName("FECHA_COMPLETADO");
            entity.Property(e => e.NivelCompletado)
                .HasColumnType("tinyint(4)")
                .HasColumnName("NIVEL_COMPLETADO");
            entity.Property(e => e.NivelesIdNiveles)
                .HasColumnType("int(11)")
                .HasColumnName("NIVELES_ID_NIVELES");
            entity.Property(e => e.PuntajeNivel)
                .HasColumnType("int(11)")
                .HasColumnName("PUNTAJE_NIVEL");
            entity.Property(e => e.TiempoJugado)
                .HasColumnType("int(11)")
                .HasColumnName("TIEMPO_JUGADO");
        });

        modelBuilder.Entity<RespuestasJugador>(entity =>
        {
            entity.HasKey(e => e.IdRespuestasJugador).HasName("PRIMARY");

            entity
                .ToTable("respuestas_jugador")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.IdRespuestasJugador)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("ID_RESPUESTAS_JUGADOR");
            entity.Property(e => e.Correcta)
                .HasColumnType("tinyint(4)")
                .HasColumnName("CORRECTA");
            entity.Property(e => e.JugadorIdJugador)
                .HasColumnType("int(11)")
                .HasColumnName("jugador_ID_JUGADOR");
            entity.Property(e => e.PreguntasIdPreguntas)
                .HasColumnType("int(11)")
                .HasColumnName("PREGUNTAS_ID_PREGUNTAS");
            entity.Property(e => e.RespuestasJugador1)
                .HasMaxLength(45)
                .HasColumnName("RESPUESTAS_JUGADOR");
            entity.Property(e => e.TiempoRespuesta)
                .HasColumnType("int(11)")
                .HasColumnName("TIEMPO_RESPUESTA");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PRIMARY");

            entity
                .ToTable("rol")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.IdRol)
                .HasColumnType("int(11)")
                .HasColumnName("ID_ROL");
            entity.Property(e => e.NombreRol)
                .HasMaxLength(45)
                .HasColumnName("NOMBRE_ROL");
        });

        modelBuilder.Entity<RolHasAccione>(entity =>
        {
            entity.HasKey(e => e.IdRolAccion).HasName("PRIMARY");

            entity
                .ToTable("rol_has_acciones")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.IdRolAccion)
                .HasColumnType("int(11)")
                .HasColumnName("ID_ROL_ACCION");
            entity.Property(e => e.AccionesIdAccion)
                .HasColumnType("int(11)")
                .HasColumnName("acciones_ID_ACCION");
            entity.Property(e => e.RolIdRol)
                .HasColumnType("int(11)")
                .HasColumnName("rol_ID_ROL");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");

            entity
                .ToTable("usuario")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.IdUsuario)
                .HasColumnType("int(11)")
                .HasColumnName("ID_USUARIO");
            entity.Property(e => e.ApellidoUsuario)
                .HasMaxLength(45)
                .HasColumnName("APELLIDO_USUARIO");
            entity.Property(e => e.Contrasena)
                .HasMaxLength(100)
                .HasColumnName("CONTRASENA");
            entity.Property(e => e.CorreoUsuario)
                .HasMaxLength(100)
                .HasColumnName("CORREO_USUARIO");
            entity.Property(e => e.EstadoUsuario)
                .HasMaxLength(255)
                .HasColumnName("ESTADO_USUARIO");
            entity.Property(e => e.FechaCreacion)
                .HasColumnType("datetime")
                .HasColumnName("FECHA_CREACION");
            entity.Property(e => e.NombreUsuario)
                .HasMaxLength(45)
                .HasColumnName("NOMBRE_USUARIO");
            entity.Property(e => e.ResetToken)
                .HasMaxLength(255)
                .HasColumnName("reset_token");
            entity.Property(e => e.ResetTokenExpiration)
                .HasColumnType("datetime")
                .HasColumnName("reset_token_expiration");
            entity.Property(e => e.RolIdRol)
                .HasColumnType("int(11)")
                .HasColumnName("rol_ID_ROL");
            entity.Property(e => e.TelUsuario)
                .HasMaxLength(45)
                .HasColumnName("TEL_USUARIO");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
