
using GestionAcademica.Data;
using GestionAcademica.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GestionAcademicaWeb.Pages.Profesores;

public class CreateModel : PageModel
{
    private readonly AcademicaContext _context;

    public CreateModel(AcademicaContext context)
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

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        bool correoExiste = await _context.Personas
            .AnyAsync(p => p.Correo == Input.Correo.Trim());

        if (correoExiste)
        {
            ModelState.AddModelError("Input.Correo",
                "Ya existe una persona registrada con ese correo.");

            return Page();
        }

        var profesor = new Profesor
        {
            Nombre = Input.Nombre.Trim(),
            Apellido = Input.Apellido.Trim(),
            Correo = Input.Correo.Trim(),
            Especialidad = Input.Especialidad.Trim(),
            Salario = Input.Salario
        };

        _context.Profesores.Add(profesor);

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "¡Profesor registrado correctamente!";

        return RedirectToPage("Index");
    }
}

