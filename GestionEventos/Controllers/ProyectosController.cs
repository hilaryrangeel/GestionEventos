using GestionEventosUniversidad.Extensions;
using GestionEventosUniversidad.Models;
using GestionEventosUniversidad.Services;
using GestionEventosUniversidad.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionEventosUniversidad.Controllers;

/// <summary>Catálogo de proyectos académicos: consulta pública; publica y edita el Alumno dueño.</summary>
public sealed class ProyectosController : Controller
{
    private readonly IProyectoService _proyectoService;
    private readonly IUsuarioService _usuarioService;

    public ProyectosController(IProyectoService proyectoService, IUsuarioService usuarioService)
    {
        _proyectoService = proyectoService;
        _usuarioService = usuarioService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? buscar, CancellationToken cancellationToken)
    {
        var modelo = new ProyectosIndexViewModel
        {
            Buscar = buscar,
            Proyectos = await _proyectoService.ListarAsync(buscar, null, cancellationToken)
        };

        return View(modelo);
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id, CancellationToken cancellationToken)
    {
        var proyecto = await _proyectoService.ObtenerAsync(id, cancellationToken);
        if (proyecto is null)
        {
            return RedirectToAction("NoDisponible", "Home");
        }

        return View(proyecto);
    }

    [HttpGet]
    [Authorize(Roles = ClaimsPrincipalExtensions.RolAlumno)]
    public async Task<IActionResult> Crear(CancellationToken cancellationToken)
    {
        var usuarioId = User.ObtenerAlumnoId();
        if (usuarioId is null)
        {
            return Challenge();
        }

        // La carrera guardada en el perfil se sugiere; el responsable y la fecha los fija el servidor.
        var modelo = new ProyectoFormViewModel
        {
            CarreraDepartamento = await _usuarioService.ObtenerCarreraAsync(usuarioId.Value, cancellationToken) ?? string.Empty,
            NombreEstudiante = User.Identity?.Name,
            FechaPublicacion = DateTime.Now
        };

        return View(modelo);
    }

    [HttpPost]
    [Authorize(Roles = ClaimsPrincipalExtensions.RolAlumno)]
    public async Task<IActionResult> Crear(ProyectoFormViewModel modelo, CancellationToken cancellationToken)
    {
        var usuarioId = User.ObtenerAlumnoId();
        if (usuarioId is null)
        {
            return Challenge();
        }

        modelo.NombreEstudiante = User.Identity?.Name;
        modelo.FechaPublicacion = DateTime.Now;

        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        try
        {
            var id = await _proyectoService.PublicarAsync(usuarioId.Value, modelo, cancellationToken);
            TempData["SuccessMessage"] = "Tu proyecto se publicó correctamente.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        catch (ReglaNegocioException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(modelo);
        }
    }

    [HttpGet]
    [Authorize(Roles = ClaimsPrincipalExtensions.RolAlumno)]
    public async Task<IActionResult> Editar(int id, CancellationToken cancellationToken)
    {
        var usuarioId = User.ObtenerAlumnoId();
        if (usuarioId is null)
        {
            return Challenge();
        }

        var proyecto = await _proyectoService.ObtenerParaEditarAsync(usuarioId.Value, id, cancellationToken);
        if (proyecto is null)
        {
            return RedirectToAction("NoDisponible", "Home");
        }

        return View(new ProyectoFormViewModel
        {
            ProyectoID = proyecto.ProyectoID,
            Nombre = proyecto.Nombre,
            Descripcion = proyecto.Descripcion,
            CarreraDepartamento = proyecto.CarreraDepartamento,
            NombreEstudiante = proyecto.NombreEstudiante,
            FechaPublicacion = proyecto.FechaPublicacion
        });
    }

    [HttpPost]
    [Authorize(Roles = ClaimsPrincipalExtensions.RolAlumno)]
    public async Task<IActionResult> Editar(int id, ProyectoFormViewModel modelo, CancellationToken cancellationToken)
    {
        var usuarioId = User.ObtenerAlumnoId();
        if (usuarioId is null)
        {
            return Challenge();
        }

        modelo.ProyectoID = id;
        modelo.NombreEstudiante = User.Identity?.Name;

        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        try
        {
            await _proyectoService.ActualizarAsync(usuarioId.Value, id, modelo, cancellationToken);
            TempData["SuccessMessage"] = "Los cambios de tu proyecto se guardaron.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        catch (ReglaNegocioException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(modelo);
        }
    }

    [HttpPost]
    [Authorize(Roles = ClaimsPrincipalExtensions.RolAlumno + "," + ClaimsPrincipalExtensions.RolAdministrador)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancellationToken)
    {
        var cuentaId = User.ObtenerCuentaId();
        if (cuentaId is null)
        {
            return Challenge();
        }

        try
        {
            await _proyectoService.RetirarAsync(cuentaId.Value, User.IsInRole(ClaimsPrincipalExtensions.RolAdministrador), id, cancellationToken);
            TempData["SuccessMessage"] = "El proyecto se retiró del catálogo.";
        }
        catch (ReglaNegocioException exception)
        {
            TempData["WarningMessage"] = exception.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
