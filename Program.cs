using Microsoft.EntityFrameworkCore;
using proyecto_renta;
using proyecto_renta.Components;
using proyecto_renta.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<UsuarioActualService>();

builder.Services.AddDbContextFactory<UniRentDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Añadir servicios al contenedor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configurar la canalización de solicitudes HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();