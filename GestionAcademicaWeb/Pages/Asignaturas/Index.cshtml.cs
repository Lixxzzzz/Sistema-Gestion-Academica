
using GestionAcademica.Data;
using GestionAcademica.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionAcademicaWeb.Pages.Asignaturas;

public class IndexModel : PageModel
{
    private readonly AcademicaContext _context;

    public IList<Asignatura> Asignaturas { get; set; } =
        new List<Asignatura>();

    public IndexModel(AcademicaContext context)
    {
        _context = context;
    }

    public async Task OnGetAsync()
    {
        Asignaturas = await _context.Asignaturas
            .AsNoTracking()
            .OrderBy(a => a.Nombre)
            .ToListAsync();
    }
}
