namespace GestionAcademica.Models;

/// <summary>Estudiante: hereda Id, Nombre, Apellido y Correo de Persona.</summary>
public class Estudiante : Persona
{
    public string Matricula { get; set; } = string.Empty;
    public string Carrera { get; set; } = string.Empty;

    // Un estudiante puede tener muchas inscripciones (lado "uno" de la relación 1:N).
    public List<Inscripcion> Inscripciones { get; set; } = new();
}
