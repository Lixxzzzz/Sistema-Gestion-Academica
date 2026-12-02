namespace GestionAcademica.Models;

/// <summary>
/// Entidad de unión entre Estudiante y Asignatura (relación muchos a muchos).
/// Cada inscripción pertenece a UN estudiante y a UNA asignatura.
/// </summary>
public class Inscripcion
{
    public int Id { get; set; }

    // Claves foráneas
    public int EstudianteId { get; set; }
    public int AsignaturaId { get; set; }

    public DateTime FechaInscripcion { get; set; }

    // Propiedades de navegación
    public Estudiante Estudiante { get; set; } = null!;
    public Asignatura Asignatura { get; set; } = null!;
}