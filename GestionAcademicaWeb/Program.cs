
using GestionAcademica.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var connectionString = builder.Configuration.GetConnectionString("Academica")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión 'Academica'.");

Console.WriteLine("¿La conexión contiene contraseña?: " +
    (connectionString.Contains("Password=") ||
     connectionString.Contains("Pwd=")));
     
builder.Services.AddDbContext<AcademicaContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
