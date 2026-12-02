using GestionAcademica.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace GestionAcademica.Data;

public class AcademicaContext : DbContext
{
    // Solo se registran las entidades "raíz". Estudiante y Profesor se consultan
    // con Personas.OfType<...>() o con los DbSet derivados de abajo.
    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    public DbSet<Profesor> Profesores => Set<Profesor>();
    public DbSet<Asignatura> Asignaturas => Set<Asignatura>();
    public DbSet<Inscripcion> Inscripciones => Set<Inscripcion>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured) return;

        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        // Conexión a PostgreSQL mediante Npgsql
        optionsBuilder.UseNpgsql(config.GetConnectionString("Academica"));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---------- HERENCIA (TPH) ----------
        modelBuilder.Entity<Persona>(entity =>
        {
            entity.ToTable("Personas");
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Apellido).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Correo).IsRequired().HasMaxLength(150);
            entity.HasIndex(p => p.Correo).IsUnique();

            // Una sola tabla para toda la jerarquía; la columna "TipoPersona"
            // indica si la fila es un Estudiante o un Profesor.
            entity.HasDiscriminator<string>("TipoPersona")
                  .HasValue<Estudiante>("Estudiante")
                  .HasValue<Profesor>("Profesor");
        });

        modelBuilder.Entity<Estudiante>(entity =>
        {
            entity.Property(e => e.Matricula).HasMaxLength(20);
            entity.Property(e => e.Carrera).HasMaxLength(100);
            entity.HasIndex(e => e.Matricula).IsUnique();
        });

        modelBuilder.Entity<Profesor>(entity =>
        {
            entity.Property(p => p.Especialidad).HasMaxLength(100);
            entity.Property(p => p.Salario).HasPrecision(12, 2);
        });

        // ---------- ASIGNATURAS ----------
        modelBuilder.Entity<Asignatura>(entity =>
        {
            entity.ToTable("Asignaturas");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Nombre).IsRequired().HasMaxLength(100);
            entity.HasIndex(a => a.Nombre).IsUnique();
        });

        // ---------- INSCRIPCIONES (tabla de unión con clave propia) ----------
        modelBuilder.Entity<Inscripcion>(entity =>
        {
            entity.ToTable("Inscripciones");
            entity.HasKey(i => i.Id);

            // FK -> Personas(Id) (solo estudiantes)
            entity.HasOne(i => i.Estudiante)
                  .WithMany(e => e.Inscripciones)
                  .HasForeignKey(i => i.EstudianteId)
                  .OnDelete(DeleteBehavior.Cascade);

            // FK -> Asignaturas(Id)
            entity.HasOne(i => i.Asignatura)
                  .WithMany(a => a.Inscripciones)
                  .HasForeignKey(i => i.AsignaturaId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Un estudiante no puede inscribirse dos veces en la misma asignatura.
            entity.HasIndex(i => new { i.EstudianteId, i.AsignaturaId }).IsUnique();
        });
    }
}
