
using GestionAcademica.Data;
using GestionAcademica.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionAcademicaWeb.Pages.Inscripciones;

public class DeleteModel : PageModel
{
    private readonly AcademicaContext _context;

    public DeleteModel(AcademicaContext context)
    {
        _context = context;
    }

    public Inscripcion? Inscripcion { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Inscripcion = await _context.Inscripciones
            .AsNoTracking()
            .Include(i => i.Estudiante)
            .Include(i => i.Asignatura)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (Inscripcion == null)
            return NotFound();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var inscripcion = await _context.Inscripciones
            .FirstOrDefaultAsync(i => i.Id == id);

        if (inscripcion == null)
            return NotFound();

        _context.Inscripciones.Remove(inscripcion);

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "Inscripción cancelada correctamente.";

        return RedirectToPage("Index");
    }
}

