
using GestionAcademica.Data;
using GestionAcademica.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GestionAcademicaWeb.Pages.Profesores;

public class EditModel : PageModel
{
    private readonly AcademicaContext _context;

    public EditModel(AcademicaContext context)
    {
        _context = context;
    }

    [BindProperty]
    public ProfesorInput Input { get; set; } = new();

    public class ProfesorInput
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(100)]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Introduce un correo válido.")]
        [StringLength(150)]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La especialidad es obligatoria.")]
        [StringLength(100)]
        public string Especialidad { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "9999999999",
            ErrorMessage = "Introduce un salario válido.")]
        public decimal Salario { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var profesor = await _context.Profesores
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (profesor == null)
            return NotFound();

        Input = new ProfesorInput
        {
            Nombre = profesor.Nombre,
            Apellido = profesor.Apellido,
            Correo = profesor.Correo,
            Especialidad = profesor.Especialidad,
            Salario = profesor.Salario
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid)
            return Page();

        var profesor = await _context.Profesores
            .FirstOrDefaultAsync(p => p.Id == id);

        if (profesor == null)
            return NotFound();

        bool correoExiste = await _context.Personas
            .AnyAsync(p => p.Correo == Input.Correo.Trim()
                        && p.Id != id);

        if (correoExiste)
        {
            ModelState.AddModelError("Input.Correo",
                "Ese correo ya está registrado.");
            return Page();
        }

        profesor.Nombre = Input.Nombre.Trim();
        profesor.Apellido = Input.Apellido.Trim();
        profesor.Correo = Input.Correo.Trim();
        profesor.Especialidad = Input.Especialidad.Trim();
        profesor.Salario = Input.Salario;

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "Profesor actualizado correctamente.";

        return RedirectToPage("Index");
    }
}
