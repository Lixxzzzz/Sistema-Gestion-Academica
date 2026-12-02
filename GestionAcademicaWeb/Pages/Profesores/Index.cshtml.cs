
using GestionAcademica.Data;
using GestionAcademica.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionAcademicaWeb.Pages.Profesores;

public class IndexModel : PageModel
{
    private readonly AcademicaContext _context;

    public IList<Profesor> Profesores { get; set; } = new List<Profesor>();

    public IndexModel(AcademicaContext context)
    {
        _context = context;
    }

    public async Task OnGetAsync()
    {
        Profesores = await _context.Profesores
            .AsNoTracking()
            .OrderBy(p => p.Apellido)
            .ThenBy(p => p.Nombre)
            .ToListAsync();
    }
}

