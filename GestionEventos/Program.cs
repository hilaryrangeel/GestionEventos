using GestionEventosUniversidad.Data;
using GestionEventosUniversidad.Models;
using GestionEventosUniversidad.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// MVC + token antiforgery exigido en TODA acción que modifica datos (POST).
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// Sesión por cookie firmada: 8 horas con renovación deslizante.
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Home/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.Name = "ComunidadUniversitaria.Sesion";
    });
builder.Services.AddAuthorization();

// Composición de capas: Controlador -> Servicio -> Repositorio -> procedimientos.
builder.Services.AddSingleton<IDatabaseHelper, DatabaseHelper>();
builder.Services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IEventoRepository, EventoRepository>();
builder.Services.AddScoped<IProyectoRepository, ProyectoRepository>();

builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IEventoService, EventoService>();
builder.Services.AddScoped<IProyectoService, ProyectoService>();

builder.Services.AddScoped<DbSeeder>();

var app = builder.Build();

// Datos iniciales (administrador y eventos de ejemplo). Si la base aún no existe, la app arranca igual.
using (var scope = app.Services.CreateScope())
{
    try
    {
        await scope.ServiceProvider.GetRequiredService<DbSeeder>().EjecutarAsync();
    }
    catch (Exception exception)
    {
        app.Logger.LogWarning(exception,
            "No se pudieron sembrar los datos iniciales. ¿Ejecutaste 01_BaseDeDatos.sql y configuraste la cadena de conexión?");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
