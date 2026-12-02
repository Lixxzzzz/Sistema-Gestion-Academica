
using GestionAcademica.Data;
using GestionAcademica.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GestionAcademicaWeb.Pages.Asignaturas;

public class CreateModel : PageModel
{
    private readonly AcademicaContext _context;

    public CreateModel(AcademicaContext context)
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

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        bool asignaturaExiste = await _context.Asignaturas
            .AnyAsync(a => a.Nombre == Input.Nombre.Trim());

        if (asignaturaExiste)
        {
            ModelState.AddModelError("Input.Nombre",
                "Ya existe una asignatura con ese nombre.");

            return Page();
        }

        var asignatura = new Asignatura
        {
            Nombre = Input.Nombre.Trim(),
            Creditos = Input.Creditos
        };

        _context.Asignaturas.Add(asignatura);

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "¡Asignatura registrada correctamente!";

        return RedirectToPage("Index");
    }
}
