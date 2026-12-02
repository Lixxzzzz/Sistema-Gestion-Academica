
using GestionAcademica.Data;
using GestionAcademica.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionAcademicaWeb.Pages.Estudiantes;

public class DeleteModel : PageModel
{
    private readonly AcademicaContext _context;

    public DeleteModel(AcademicaContext context)
    {
        _context = context;
    }

    public Estudiante? Estudiante { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Estudiante = await _context.Estudiantes
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);

        if (Estudiante == null)
            return NotFound();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var estudiante = await _context.Estudiantes
            .FirstOrDefaultAsync(e => e.Id == id);

        if (estudiante == null)
            return NotFound();

        _context.Estudiantes.Remove(estudiante);

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "Estudiante eliminado correctamente.";

        return RedirectToPage("Index");
    }
}
