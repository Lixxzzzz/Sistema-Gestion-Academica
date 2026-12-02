namespace GestionAcademica.Models;

/// <summary>
/// Clase base de la jerarquía. Es abstracta: en la base de datos nunca existe
/// una "Persona" a secas, siempre es un Estudiante o un Profesor.
/// Con la estrategia TPH, toda la jerarquía se guarda en la tabla "Personas".
/// </summary>
public abstract class Persona
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;

    public string NombreCompleto => $"{Nombre} {Apellido}";
}
