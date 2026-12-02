
using GestionAcademica.Data;
using GestionAcademica.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionAcademicaWeb.Pages.Asignaturas;

public class DeleteModel : PageModel
{
    private readonly AcademicaContext _context;

    public DeleteModel(AcademicaContext context)
    {
        _context = context;
    }

    public Asignatura? Asignatura { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Asignatura = await _context.Asignaturas
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        if (Asignatura == null)
            return NotFound();

        ViewData["TotalInscripciones"] = await _context.Inscripciones
            .CountAsync(i => i.AsignaturaId == id);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var asignatura = await _context.Asignaturas
            .FirstOrDefaultAsync(a => a.Id == id);

        if (asignatura == null)
            return NotFound();

        int totalInscripciones = await _context.Inscripciones
            .CountAsync(i => i.AsignaturaId == id);

        if (totalInscripciones > 0)
        {
            TempData["Mensaje"] =
                "No se puede eliminar esta asignatura porque tiene inscripciones relacionadas.";

            return RedirectToPage("Index");
        }

        _context.Asignaturas.Remove(asignatura);
        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "Asignatura eliminada correctamente.";

        return RedirectToPage("Index");
    }
}
