
using GestionAcademica.Data;
using GestionAcademica.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionAcademicaWeb.Pages.Inscripciones
{
    public class IndexModel : PageModel
    {
        private readonly AcademicaContext _context;

        public IList<Inscripcion> Inscripciones { get; set; } =
            new List<Inscripcion>();

        public IndexModel(AcademicaContext context)
        {
            _context = context;
        }

        public async Task OnGetAsync()
        {
            Inscripciones = await _context.Inscripciones
                .AsNoTracking()
                .Include(i => i.Estudiante)
                .Include(i => i.Asignatura)
                .OrderByDescending(i => i.FechaInscripcion)
                .ToListAsync();
        }
    }
}

