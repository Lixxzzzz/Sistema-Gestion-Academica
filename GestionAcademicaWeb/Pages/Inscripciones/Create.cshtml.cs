
using GestionAcademica.Data;
using GestionAcademica.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GestionAcademicaWeb.Pages.Inscripciones;

public class CreateModel : PageModel
{
    private readonly AcademicaContext _context;

    public CreateModel(AcademicaContext context)
    {
        _context = context;
    }

    [BindProperty]
    public InscripcionInput Input { get; set; } = new();

    public List<SelectListItem> Estudiantes { get; set; } = new();
    public List<SelectListItem> Asignaturas { get; set; } = new();

    public class InscripcionInput
    {
        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un estudiante.")]
        public int EstudianteId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona una asignatura.")]
        public int AsignaturaId { get; set; }
    }

    public async Task OnGetAsync()
    {
        await CargarListasAsync();
    }

    private async Task CargarListasAsync()
    {
        Estudiantes = await _context.Estudiantes
            .AsNoTracking()
            .OrderBy(e => e.Nombre)
            .Select(e => new SelectListItem
            {
                Value = e.Id.ToString(),
                Text = e.Nombre + " " + e.Apellido
            })
            .ToListAsync();

        Asignaturas = await _context.Asignaturas
            .AsNoTracking()
            .OrderBy(a => a.Nombre)
            .Select(a => new SelectListItem
            {
                Value = a.Id.ToString(),
                Text = a.Nombre
            })
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await CargarListasAsync();
            return Page();
        }

        bool estudianteExiste = await _context.Estudiantes
            .AnyAsync(e => e.Id == Input.EstudianteId);

        bool asignaturaExiste = await _context.Asignaturas
            .AnyAsync(a => a.Id == Input.AsignaturaId);

        if (!estudianteExiste || !asignaturaExiste)
        {
            ModelState.AddModelError(string.Empty,
                "El estudiante o la asignatura seleccionada no existe.");

            await CargarListasAsync();
            return Page();
        }

        bool inscripcionExiste = await _context.Inscripciones
            .AnyAsync(i =>
                i.EstudianteId == Input.EstudianteId &&
                i.AsignaturaId == Input.AsignaturaId);

        if (inscripcionExiste)
        {
            ModelState.AddModelError(string.Empty,
                "Este estudiante ya está inscrito en esa asignatura.");

            await CargarListasAsync();
            return Page();
        }

      var inscripcion = new Inscripcion
{
    EstudianteId = Input.EstudianteId,
    AsignaturaId = Input.AsignaturaId,
    FechaInscripcion = DateTime.UtcNow
};

        _context.Inscripciones.Add(inscripcion);

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "¡Inscripción registrada correctamente!";

        return RedirectToPage("Index");
    }
}
