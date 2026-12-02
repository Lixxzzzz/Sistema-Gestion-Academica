
using GestionAcademica.Data;
using GestionAcademica.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionAcademicaWeb.Pages.Profesores;

public class DeleteModel : PageModel
{
    private readonly AcademicaContext _context;

    public DeleteModel(AcademicaContext context)
    {
        _context = context;
    }

    public Profesor? Profesor { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Profesor = await _context.Profesores
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (Profesor == null)
            return NotFound();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var profesor = await _context.Profesores
            .FirstOrDefaultAsync(p => p.Id == id);

        if (profesor == null)
            return NotFound();

        _context.Profesores.Remove(profesor);

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "Profesor eliminado correctamente.";

        return RedirectToPage("Index");
    }
}

