
using GestionAcademica.Data;
using GestionAcademica.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GestionAcademicaWeb.Pages.Asignaturas;

public class EditModel : PageModel
{
    private readonly AcademicaContext _context;

    public EditModel(AcademicaContext context)
    {
        _context = context;
    }

    [BindProperty]
    public AsignaturaInput Input { get; set; } = new();

    public class AsignaturaInput
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Range(1, 20, ErrorMessage = "Los créditos deben estar entre 1 y 20.")]
        public int Creditos { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var asignatura = await _context.Asignaturas
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        if (asignatura == null)
            return NotFound();

        Input = new AsignaturaInput
        {
            Nombre = asignatura.Nombre,
            Creditos = asignatura.Creditos
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid)
            return Page();

        var asignatura = await _context.Asignaturas
            .FirstOrDefaultAsync(a => a.Id == id);

        if (asignatura == null)
            return NotFound();

        string nombre = Input.Nombre.Trim();

        bool existe = await _context.Asignaturas
            .AnyAsync(a => a.Nombre == nombre && a.Id != id);

        if (existe)
        {
            ModelState.AddModelError(
                "Input.Nombre",
                "Ya existe otra asignatura con ese nombre."
            );

            return Page();
        }

        asignatura.Nombre = nombre;
        asignatura.Creditos = Input.Creditos;

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "¡Asignatura actualizada correctamente!";

        return RedirectToPage("Index");
    }
}

