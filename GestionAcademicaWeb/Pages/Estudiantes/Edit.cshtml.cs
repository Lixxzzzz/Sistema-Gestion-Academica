
using GestionAcademica.Data;
using GestionAcademica.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GestionAcademicaWeb.Pages.Estudiantes;

public class EditModel : PageModel
{
    private readonly AcademicaContext _context;

    public EditModel(AcademicaContext context)
    {
        _context = context;
    }

    [BindProperty]
    public EstudianteInput Input { get; set; } = new();

    public class EstudianteInput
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

        [Required(ErrorMessage = "La matrícula es obligatoria.")]
        [StringLength(20)]
        public string Matricula { get; set; } = string.Empty;

        [Required(ErrorMessage = "La carrera es obligatoria.")]
        [StringLength(100)]
        public string Carrera { get; set; } = string.Empty;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var estudiante = await _context.Estudiantes
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);

        if (estudiante == null)
            return NotFound();

        Input = new EstudianteInput
        {
            Nombre = estudiante.Nombre,
            Apellido = estudiante.Apellido,
            Correo = estudiante.Correo,
            Matricula = estudiante.Matricula,
            Carrera = estudiante.Carrera
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid)
            return Page();

        var estudiante = await _context.Estudiantes
            .FirstOrDefaultAsync(e => e.Id == id);

        if (estudiante == null)
            return NotFound();

        bool correoExiste = await _context.Personas
            .AnyAsync(p => p.Correo == Input.Correo && p.Id != id);

        if (correoExiste)
        {
            ModelState.AddModelError("Input.Correo",
                "Ese correo ya está registrado.");
            return Page();
        }

        bool matriculaExiste = await _context.Estudiantes
            .AnyAsync(e => e.Matricula == Input.Matricula && e.Id != id);

        if (matriculaExiste)
        {
            ModelState.AddModelError("Input.Matricula",
                "Esa matrícula ya está registrada.");
            return Page();
        }

        estudiante.Nombre = Input.Nombre.Trim();
        estudiante.Apellido = Input.Apellido.Trim();
        estudiante.Correo = Input.Correo.Trim();
        estudiante.Matricula = Input.Matricula.Trim();
        estudiante.Carrera = Input.Carrera.Trim();

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "Estudiante actualizado correctamente.";

        return RedirectToPage("Index");
    }
}
