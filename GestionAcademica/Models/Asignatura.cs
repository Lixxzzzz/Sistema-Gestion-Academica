namespace GestionAcademica.Models;

public class Asignatura
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Creditos { get; set; }

    // Una asignatura puede tener muchos estudiantes inscritos (a través de Inscripcion).
    public List<Inscripcion> Inscripciones { get; set; } = new();
}
