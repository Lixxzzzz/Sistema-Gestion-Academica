
using GestionAcademica.Data;
using GestionAcademica.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GestionAcademicaWeb.Pages.Estudiantes;

public class CreateModel : PageModel
{
    private readonly AcademicaContext _context;

    public CreateModel(AcademicaContext context)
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

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        bool correoExiste = await _context.Personas
            .AnyAsync(p => p.Correo == Input.Correo);

        if (correoExiste)
        {
            ModelState.AddModelError("Input.Correo",
                "Ya existe una persona registrada con ese correo.");

            return Page();
        }

        bool matriculaExiste = await _context.Estudiantes
            .AnyAsync(e => e.Matricula == Input.Matricula);

        if (matriculaExiste)
        {
            ModelState.AddModelError("Input.Matricula",
                "Esta matrícula ya está registrada.");

            return Page();
        }

        var estudiante = new Estudiante
        {
            Nombre = Input.Nombre.Trim(),
            Apellido = Input.Apellido.Trim(),
            Correo = Input.Correo.Trim(),
            Matricula = Input.Matricula.Trim(),
            Carrera = Input.Carrera.Trim()
        };

        _context.Estudiantes.Add(estudiante);

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "¡Estudiante registrado correctamente!";

        return RedirectToPage("Index");
    }
}
