using System.Diagnostics;
using GestionEventosUniversidad.Extensions;
using GestionEventosUniversidad.Models;
using GestionEventosUniversidad.Services;
using GestionEventosUniversidad.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GestionEventosUniversidad.Controllers;

public sealed class HomeController : Controller
{
    private readonly IEventoService _eventoService;
    private readonly IProyectoService _proyectoService;

    public HomeController(IEventoService eventoService, IProyectoService proyectoService)
    {
        _eventoService = eventoService;
        _proyectoService = proyectoService;
    }

    /// <summary>Portada: próximos eventos y proyectos recientes.</summary>
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var modelo = new HomeViewModel
        {
            Eventos = await _eventoService.ProximosAsync(User.ObtenerAlumnoId(), 3, cancellationToken),
            Proyectos = await _proyectoService.ListarAsync(null, 3, cancellationToken),
            Resumen = await _eventoService.ResumenAsync(cancellationToken)
        };

        return View(modelo);
    }

    public IActionResult Privacy() => View();

    /// <summary>Pantalla de recurso no disponible (evento o proyecto inexistente o retirado).</summary>
    public IActionResult NoDisponible() => View();

    public IActionResult AccessDenied() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
