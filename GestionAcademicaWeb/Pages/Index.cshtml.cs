
using GestionAcademica.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionAcademicaWeb.Pages;

public class IndexModel : PageModel
{
    private readonly AcademicaContext _context;

    public int TotalEstudiantes { get; set; }
    public int TotalProfesores { get; set; }
    public int TotalAsignaturas { get; set; }
    public int TotalInscripciones { get; set; }

    public IndexModel(AcademicaContext context)
    {
        _context = context;
    }

    public async Task OnGetAsync()
    {
        TotalEstudiantes = await _context.Estudiantes.CountAsync();
        TotalProfesores = await _context.Profesores.CountAsync();
        TotalAsignaturas = await _context.Asignaturas.CountAsync();
        TotalInscripciones = await _context.Inscripciones.CountAsync();
    }
}
