
using GestionAcademica.Data;
using GestionAcademica.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionAcademicaWeb.Pages.Estudiantes;

public class IndexModel : PageModel
{
    private readonly AcademicaContext _context;

    public IList<Estudiante> Estudiantes { get; set; } =
        new List<Estudiante>();

    public string? MatriculaBuscada { get; set; }

    public bool BusquedaRealizada { get; set; }

    public IndexModel(AcademicaContext context)
    {
        _context = context;
    }

    public async Task OnGetAsync(string? matriculaBuscada)
    {
        MatriculaBuscada = matriculaBuscada;
        BusquedaRealizada = !string.IsNullOrWhiteSpace(matriculaBuscada);

        var consulta = _context.Estudiantes
            .AsNoTracking()
            .Include(e => e.Inscripciones)
                .ThenInclude(i => i.Asignatura)
            .AsQueryable();

        if (BusquedaRealizada)
        {
            consulta = consulta.Where(e =>
                e.Matricula.ToLower() ==
                matriculaBuscada!.Trim().ToLower());
        }

        Estudiantes = await consulta
            .OrderBy(e => e.Apellido)
            .ThenBy(e => e.Nombre)
            .ToListAsync();
    }
}
