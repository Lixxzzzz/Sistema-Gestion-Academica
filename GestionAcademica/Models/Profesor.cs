namespace GestionAcademica.Models;

/// <summary>Profesor: hereda Id, Nombre, Apellido y Correo de Persona.</summary>
public class Profesor : Persona
{
    public string Especialidad { get; set; } = string.Empty;
    public decimal Salario { get; set; }
}
