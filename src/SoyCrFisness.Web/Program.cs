using SoyCrFisness.Repositories;
using SoyCrFisness.Web.Components;
using SoyCrFisness.Web.Controllers;
using SoyCrFisness.Web.Itils;
using SoyCrFisness.Web.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

string carpetaDatos = Path.Combine(
    builder.Environment.ContentRootPath, "Data");

Directory.CreateDirectory(carpetaDatos);

SeedDataGenerator.InicializarDatosSiNoExisten(carpetaDatos);
builder.Services.AddScoped<IRepository<Usuario>>(
    sp => new JsonRepository<Usuario>(
        Path.Combine(carpetaDatos, "usuarios.json")));
builder.Services.AddScoped<GimnasioController>();
builder.Services.AddScoped<AuthController>();
builder.Services.AddScoped<SoyCrFisness.Web.Services.SesionUsuario>();

builder.Services.AddScoped<IRepository<Entrenador>>(
    sp => new JsonRepository<Entrenador>(
        Path.Combine(carpetaDatos, "entrenadores.json")));

builder.Services.AddScoped<IRepository<Rutina>>(
    sp => new JsonRepository<Rutina>(
        Path.Combine(carpetaDatos, "rutinas.json")));

builder.Services.AddScoped<IRepository<Asistencia>>(
    sp => new JsonRepository<Asistencia>(
        Path.Combine(carpetaDatos, "asistencias.json")));

builder.Services.AddScoped<IRepository<Insignia>>(
    sp => new JsonRepository<Insignia>(
        Path.Combine(carpetaDatos, "insignias.json")));

// Repositorio de notificaciones
builder.Services.AddScoped<IRepository<Notificacion>>(
    sp => new JsonRepository<Notificacion>(
        Path.Combine(carpetaDatos, "notificaciones.json")));

// Repositorio de mediciones
builder.Services.AddScoped<IRepository<Medicion>>(
    sp => new JsonRepository<Medicion>(
        Path.Combine(carpetaDatos, "mediciones.json")));

// Repositorio de facturas
builder.Services.AddScoped<IRepository<Factura>>(
    sp => new JsonRepository<Factura>(
        Path.Combine(carpetaDatos, "facturas.json")));




var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
