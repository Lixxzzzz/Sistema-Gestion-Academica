# Sistema de Gestión Académica (C# + PostgreSQL + Entity Framework Core)

Práctica de Lenguaje de Programación III – UFHEC.

## Contenido

| Carpeta | Qué contiene |
|---|---|
| `GestionAcademica/` | Código fuente (proyecto de consola .NET 8) |
| `BaseDeDatos/` | Scripts SQL: creación de la base, tablas, claves y datos de ejemplo |
| `Diagramas/` | Diagrama de clases, diagrama entidad-relación y evidencias de las tablas |
| `Documentacion/` | Documento explicativo (Word) |

## Requisitos

- .NET SDK 8 o superior
- PostgreSQL (probado el script con la versión 16)

## Cómo ejecutar

1. Edite `GestionAcademica/appsettings.json` con su usuario y contraseña de PostgreSQL.
2. (Opcional) Ejecute `BaseDeDatos/01_crear_base_de_datos.sql` conectado a la base `postgres`.
   Si no lo hace, Entity Framework Core crea las tablas al iniciar (`EnsureCreated`),
   siempre que la base `gestion_academica` exista.
3. (Opcional) Ejecute `BaseDeDatos/02_esquema_y_datos.sql` en `gestion_academica` para cargar datos de ejemplo.
4. En la carpeta `GestionAcademica`:

```
dotnet restore
dotnet run
```

## Estructura del modelo

- `Persona` (abstracta): Id, Nombre, Apellido, Correo
  - `Estudiante`: Matricula, Carrera
  - `Profesor`: Especialidad, Salario
- `Asignatura`: Id, Nombre, Creditos
- `Inscripcion`: Id, EstudianteId, AsignaturaId, FechaInscripcion

Estudiante y Profesor se guardan en la tabla `Personas` (estrategia TPH, discriminador `TipoPersona`).
