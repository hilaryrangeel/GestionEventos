using GestionEventosUniversidad.Extensions;
using GestionEventosUniversidad.Models;
using GestionEventosUniversidad.Services;
using GestionEventosUniversidad.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionEventosUniversidad.Controllers;

/// <summary>
/// Consulta pública de eventos; el Alumno registra su interés y consulta sus registros;
/// el Administrador publica, edita y retira eventos y consulta el reporte.
/// </summary>
public sealed class EventosController : Controller
{
    private readonly IEventoService _eventoService;

    public EventosController(IEventoService eventoService) => _eventoService = eventoService;

    // ---------- Consulta pública ----------

    [HttpGet]
    public async Task<IActionResult> Index(string? categoria, string? buscar, CancellationToken cancellationToken)
    {
        var modelo = new EventosIndexViewModel
        {
            Categoria = categoria,
            Buscar = buscar,
            Eventos = await _eventoService.ListarAsync(User.ObtenerAlumnoId(), categoria, buscar, cancellationToken)
        };

        return View(modelo);
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id, CancellationToken cancellationToken)
    {
        var evento = await _eventoService.ObtenerAsync(id, User.ObtenerAlumnoId(), cancellationToken);
        if (evento is null)
        {
            return RedirectToAction("NoDisponible", "Home");
        }

        return View(evento);
    }

    /// <summary>Calendario mensual de eventos; marca aquellos en los que el alumno registró interés.</summary>
    [HttpGet]
    public async Task<IActionResult> Calendario(int? anio, int? mes, CancellationToken cancellationToken) =>
        View(await _eventoService.ObtenerCalendarioAsync(anio, mes, User.ObtenerAlumnoId(), cancellationToken));

    // ---------- Alumno: interés y registros ----------

    [HttpGet]
    [Authorize(Roles = ClaimsPrincipalExtensions.RolAlumno)]
    public async Task<IActionResult> MisRegistros(CancellationToken cancellationToken)
    {
        var usuarioId = User.ObtenerAlumnoId();
        if (usuarioId is null)
        {
            return Challenge();
        }

        return View(await _eventoService.MisRegistrosAsync(usuarioId.Value, cancellationToken));
    }

    [HttpPost]
    [Authorize(Roles = ClaimsPrincipalExtensions.RolAlumno)]
    public async Task<IActionResult> RegistrarInteres(int id, CancellationToken cancellationToken)
    {
        var usuarioId = User.ObtenerAlumnoId();
        if (usuarioId is null)
        {
            return Challenge();
        }

        try
        {
            await _eventoService.RegistrarInteresAsync(usuarioId.Value, id, cancellationToken);
            TempData["SuccessMessage"] = "Registramos tu interés en este evento.";
        }
        catch (ReglaNegocioException exception)
        {
            TempData["WarningMessage"] = exception.Message;
        }

        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    [Authorize(Roles = ClaimsPrincipalExtensions.RolAlumno)]
    public async Task<IActionResult> Cancelar(int id, string? volverA, CancellationToken cancellationToken)
    {
        var usuarioId = User.ObtenerAlumnoId();
        if (usuarioId is null)
        {
            return Challenge();
        }

        try
        {
            await _eventoService.CancelarRegistroAsync(usuarioId.Value, id, cancellationToken);
            TempData["SuccessMessage"] = "Cancelaste tu registro en el evento.";
        }
        catch (ReglaNegocioException exception)
        {
            TempData["WarningMessage"] = exception.Message;
        }

        return volverA == "mis"
            ? RedirectToAction(nameof(MisRegistros))
            : RedirectToAction(nameof(Detalle), new { id });
    }

    // ---------- Administrador: ciclo de vida del evento ----------

    [HttpGet]
    [Authorize(Roles = ClaimsPrincipalExtensions.RolAdministrador)]
    public IActionResult Crear() => View(new EventoFormViewModel { Organizador = User.Identity?.Name ?? string.Empty });

    [HttpPost]
    [Authorize(Roles = ClaimsPrincipalExtensions.RolAdministrador)]
    public async Task<IActionResult> Crear(EventoFormViewModel modelo, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var administradorId = User.ObtenerCuentaId();
        if (administradorId is null)
        {
            return Challenge();
        }

        try
        {
            var id = await _eventoService.PublicarAsync(administradorId.Value, modelo, cancellationToken);
            TempData["SuccessMessage"] = "El evento se publicó correctamente.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        catch (ReglaNegocioException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(modelo);
        }
    }

    [HttpGet]
    [Authorize(Roles = ClaimsPrincipalExtensions.RolAdministrador)]
    public async Task<IActionResult> Editar(int id, CancellationToken cancellationToken)
    {
        var evento = await _eventoService.ObtenerAsync(id, null, cancellationToken);
        if (evento is null)
        {
            return RedirectToAction("NoDisponible", "Home");
        }

        return View(new EventoFormViewModel
        {
            EventoID = evento.EventoID,
            Nombre = evento.Nombre,
            Descripcion = evento.Descripcion,
            FechaHora = evento.FechaHora,
            Lugar = evento.Lugar,
            Organizador = evento.Organizador,
            Categoria = evento.Categoria
        });
    }

    [HttpPost]
    [Authorize(Roles = ClaimsPrincipalExtensions.RolAdministrador)]
    public async Task<IActionResult> Editar(int id, EventoFormViewModel modelo, CancellationToken cancellationToken)
    {
        modelo.EventoID = id;

        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var administradorId = User.ObtenerCuentaId();
        if (administradorId is null)
        {
            return Challenge();
        }

        try
        {
            await _eventoService.ActualizarAsync(administradorId.Value, id, modelo, cancellationToken);
            TempData["SuccessMessage"] = "Los cambios del evento se guardaron.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        catch (ReglaNegocioException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(modelo);
        }
    }

    [HttpPost]
    [Authorize(Roles = ClaimsPrincipalExtensions.RolAdministrador)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancellationToken)
    {
        var administradorId = User.ObtenerCuentaId();
        if (administradorId is null)
        {
            return Challenge();
        }

        try
        {
            await _eventoService.RetirarAsync(administradorId.Value, id, cancellationToken);
            TempData["SuccessMessage"] = "El evento se retiró. Los registros de los alumnos se conservan como historial.";
        }
        catch (ReglaNegocioException exception)
        {
            TempData["WarningMessage"] = exception.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = ClaimsPrincipalExtensions.RolAdministrador)]
    public async Task<IActionResult> Reporte(CancellationToken cancellationToken) =>
        View(await _eventoService.ReporteAsync(cancellationToken));
}
