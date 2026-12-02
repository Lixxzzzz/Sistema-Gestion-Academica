using GestionAcademica.Data;
using GestionAcademica.Models;
using Microsoft.EntityFrameworkCore;

Console.OutputEncoding = System.Text.Encoding.UTF8;

using var db = new AcademicaContext();

// Crea la base de datos y las tablas (Personas, Asignaturas, Inscripciones) si no existen.
db.Database.EnsureCreated();

while (true)
{
    MostrarMenu();
    var opcion = Console.ReadLine()?.Trim();
    Console.WriteLine();

    try
    {
        switch (opcion)
        {
            case "1": RegistrarEstudiante(); break;
            case "2": RegistrarProfesor(); break;
            case "3": RegistrarAsignatura(); break;
            case "4": InscribirEstudiante(); break;
            case "5": ConsultarAsignaturasDeEstudiante(); break;
            case "6": MostrarProfesores(); break;
            case "7": ConsultarEstudiantesDeAsignatura(); break;
            case "8": MostrarInscripcionesCompletas(); break;
            case "0": Console.WriteLine("Hasta luego."); return;
            default: Console.WriteLine("Opción no válida."); break;
        }
    }
    catch (DbUpdateException ex)
    {
        // Por ejemplo: correo o matrícula duplicados, o inscripción repetida.
        Console.WriteLine($"No se pudo guardar: {ex.InnerException?.Message ?? ex.Message}");
        db.ChangeTracker.Clear();
    }

    Console.WriteLine("\nPresione ENTER para continuar...");
    Console.ReadLine();
}

// =====================================================================
//  OPERACIONES
// =====================================================================

void MostrarMenu()
{
    Console.Clear();
    Console.WriteLine("=====================================");
    Console.WriteLine("   SISTEMA DE GESTIÓN ACADÉMICA");
    Console.WriteLine("=====================================");
    Console.WriteLine("1. Registrar estudiante");
    Console.WriteLine("2. Registrar profesor");
    Console.WriteLine("3. Registrar asignatura");
    Console.WriteLine("4. Inscribir estudiante en asignatura");
    Console.WriteLine("5. Consultar asignaturas de un estudiante");
    Console.WriteLine("6. Mostrar profesores registrados");
    Console.WriteLine("7. Consultar estudiantes inscritos en una asignatura");
    Console.WriteLine("8. Ver todas las inscripciones (datos relacionados)");
    Console.WriteLine("0. Salir");
    Console.Write("\nSeleccione una opción: ");
}

// 1. Registrar estudiantes
void RegistrarEstudiante()
{
    Console.WriteLine("--- Registrar estudiante ---");
    var estudiante = new Estudiante
    {
        Nombre = Leer("Nombre"),
        Apellido = Leer("Apellido"),
        Correo = Leer("Correo"),
        Matricula = Leer("Matrícula"),
        Carrera = Leer("Carrera")
    };

    db.Estudiantes.Add(estudiante);
    db.SaveChanges();
    Console.WriteLine($"Estudiante registrado con Id {estudiante.Id}.");
}

// 2. Registrar profesores
void RegistrarProfesor()
{
    Console.WriteLine("--- Registrar profesor ---");
    var profesor = new Profesor
    {
        Nombre = Leer("Nombre"),
        Apellido = Leer("Apellido"),
        Correo = Leer("Correo"),
        Especialidad = Leer("Especialidad"),
        Salario = LeerDecimal("Salario")
    };

    db.Profesores.Add(profesor);
    db.SaveChanges();
    Console.WriteLine($"Profesor registrado con Id {profesor.Id}.");
}

// 3. Registrar asignaturas
void RegistrarAsignatura()
{
    Console.WriteLine("--- Registrar asignatura ---");
    var asignatura = new Asignatura
    {
        Nombre = Leer("Nombre"),
        Creditos = LeerEntero("Créditos")
    };

    db.Asignaturas.Add(asignatura);
    db.SaveChanges();
    Console.WriteLine($"Asignatura registrada con Id {asignatura.Id}.");
}

// 4. Inscribir estudiantes en asignaturas
void InscribirEstudiante()
{
    Console.WriteLine("--- Inscribir estudiante en asignatura ---");

    ListarEstudiantes();
    var estudianteId = LeerEntero("Id del estudiante");
    var estudiante = db.Estudiantes.Find(estudianteId);
    if (estudiante is null)
    {
        Console.WriteLine("No existe un estudiante con ese Id.");
        return;
    }

    ListarAsignaturas();
    var asignaturaId = LeerEntero("Id de la asignatura");
    var asignatura = db.Asignaturas.Find(asignaturaId);
    if (asignatura is null)
    {
        Console.WriteLine("No existe una asignatura con ese Id.");
        return;
    }

    // LINQ: evitar inscripciones duplicadas
    bool yaInscrito = db.Inscripciones
        .Any(i => i.EstudianteId == estudianteId && i.AsignaturaId == asignaturaId);
    if (yaInscrito)
    {
        Console.WriteLine("El estudiante ya está inscrito en esa asignatura.");
        return;
    }

    db.Inscripciones.Add(new Inscripcion
    {
        EstudianteId = estudianteId,
        AsignaturaId = asignaturaId,
        FechaInscripcion = DateTime.UtcNow
    });
    db.SaveChanges();

    Console.WriteLine($"{estudiante.NombreCompleto} fue inscrito en {asignatura.Nombre}.");
}

// 5. Consultar las asignaturas de cada estudiante
void ConsultarAsignaturasDeEstudiante()
{
    Console.WriteLine("--- Asignaturas de un estudiante ---");
    ListarEstudiantes();
    var estudianteId = LeerEntero("Id del estudiante");

    var estudiante = db.Estudiantes
        .Include(e => e.Inscripciones)
            .ThenInclude(i => i.Asignatura)
        .FirstOrDefault(e => e.Id == estudianteId);

    if (estudiante is null)
    {
        Console.WriteLine("No existe un estudiante con ese Id.");
        return;
    }

    Console.WriteLine($"\n{estudiante.NombreCompleto} ({estudiante.Matricula}) - {estudiante.Carrera}");

    if (estudiante.Inscripciones.Count == 0)
    {
        Console.WriteLine("  No está inscrito en ninguna asignatura.");
        return;
    }

    foreach (var insc in estudiante.Inscripciones.OrderBy(i => i.Asignatura.Nombre))
    {
        Console.WriteLine($"  - {insc.Asignatura.Nombre} ({insc.Asignatura.Creditos} créditos) " +
                          $"| Inscrito el {insc.FechaInscripcion.ToLocalTime():dd/MM/yyyy}");
    }

    var totalCreditos = estudiante.Inscripciones.Sum(i => i.Asignatura.Creditos);
    Console.WriteLine($"  Total de créditos: {totalCreditos}");
}

// 6. Mostrar los profesores registrados
void MostrarProfesores()
{
    Console.WriteLine("--- Profesores registrados ---");

    var profesores = db.Profesores
        .OrderBy(p => p.Apellido)
        .ThenBy(p => p.Nombre)
        .ToList();

    if (profesores.Count == 0)
    {
        Console.WriteLine("No hay profesores registrados.");
        return;
    }

    foreach (var p in profesores)
    {
        Console.WriteLine($"[{p.Id}] {p.NombreCompleto} | {p.Correo} | {p.Especialidad} | {p.Salario:N2}");
    }
}

// 7. Consultar los estudiantes inscritos en una asignatura
void ConsultarEstudiantesDeAsignatura()
{
    Console.WriteLine("--- Estudiantes inscritos en una asignatura ---");
    ListarAsignaturas();
    var asignaturaId = LeerEntero("Id de la asignatura");

    var asignatura = db.Asignaturas
        .Include(a => a.Inscripciones)
            .ThenInclude(i => i.Estudiante)
        .FirstOrDefault(a => a.Id == asignaturaId);

    if (asignatura is null)
    {
        Console.WriteLine("No existe una asignatura con ese Id.");
        return;
    }

    Console.WriteLine($"\n{asignatura.Nombre} ({asignatura.Creditos} créditos)");

    if (asignatura.Inscripciones.Count == 0)
    {
        Console.WriteLine("  No hay estudiantes inscritos.");
        return;
    }

    foreach (var insc in asignatura.Inscripciones.OrderBy(i => i.Estudiante.Apellido))
    {
        Console.WriteLine($"  - {insc.Estudiante.NombreCompleto} ({insc.Estudiante.Matricula}) - {insc.Estudiante.Carrera}");
    }
    Console.WriteLine($"  Total de estudiantes: {asignatura.Inscripciones.Count}");
}

// 8. Datos relacionados entre las tres tablas (JOIN con LINQ)
void MostrarInscripcionesCompletas()
{
    Console.WriteLine("--- Todas las inscripciones ---");

    var inscripciones = db.Inscripciones
        .Include(i => i.Estudiante)
        .Include(i => i.Asignatura)
        .OrderBy(i => i.Estudiante.Apellido)
        .ThenBy(i => i.Asignatura.Nombre)
        .ToList();

    if (inscripciones.Count == 0)
    {
        Console.WriteLine("No hay inscripciones registradas.");
        return;
    }

    Console.WriteLine($"{"Estudiante",-28}{"Asignatura",-30}{"Fecha",-12}");
    Console.WriteLine(new string('-', 70));
    foreach (var i in inscripciones)
    {
        Console.WriteLine($"{i.Estudiante.NombreCompleto,-28}{i.Asignatura.Nombre,-30}{i.FechaInscripcion.ToLocalTime():dd/MM/yyyy}");
    }

    // LINQ con agrupación: cantidad de estudiantes por asignatura
    Console.WriteLine("\nResumen por asignatura:");
    var resumen = inscripciones
        .GroupBy(i => i.Asignatura.Nombre)
        .Select(g => new { Asignatura = g.Key, Total = g.Count() })
        .OrderByDescending(x => x.Total);

    foreach (var r in resumen)
        Console.WriteLine($"  {r.Asignatura}: {r.Total} estudiante(s)");
}

// =====================================================================
//  AUXILIARES
// =====================================================================

void ListarEstudiantes()
{
    Console.WriteLine("Estudiantes:");
    foreach (var e in db.Estudiantes.OrderBy(e => e.Id))
        Console.WriteLine($"  [{e.Id}] {e.NombreCompleto} ({e.Matricula})");
}

void ListarAsignaturas()
{
    Console.WriteLine("Asignaturas:");
    foreach (var a in db.Asignaturas.OrderBy(a => a.Id))
        Console.WriteLine($"  [{a.Id}] {a.Nombre} ({a.Creditos} créditos)");
}

string Leer(string campo)
{
    while (true)
    {
        Console.Write($"{campo}: ");
        var valor = Console.ReadLine()?.Trim();
        if (!string.IsNullOrWhiteSpace(valor)) return valor;
        Console.WriteLine("  El campo no puede estar vacío.");
    }
}

int LeerEntero(string campo)
{
    while (true)
    {
        Console.Write($"{campo}: ");
        if (int.TryParse(Console.ReadLine(), out var n) && n > 0) return n;
        Console.WriteLine("  Ingrese un número entero mayor que cero.");
    }
}

decimal LeerDecimal(string campo)
{
    while (true)
    {
        Console.Write($"{campo}: ");
        var texto = Console.ReadLine()?.Replace(',', '.');
        if (decimal.TryParse(texto, System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture, out var d) && d >= 0)
            return d;
        Console.WriteLine("  Ingrese un monto válido.");
    }
}
