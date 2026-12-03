using GestionEventosUniversidad.Extensions;
using GestionEventosUniversidad.Models;
using GestionEventosUniversidad.Services;
using GestionEventosUniversidad.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionEventosUniversidad.Controllers;

/// <summary>Alta de cuentas de maestros/organizadores (pueden publicar eventos). Solo administradores.</summary>
[Authorize(Roles = ClaimsPrincipalExtensions.RolAdministrador)]
public sealed class AdministracionController : Controller
{
    private readonly IUsuarioService _usuarioService;

    public AdministracionController(IUsuarioService usuarioService) => _usuarioService = usuarioService;

    [HttpGet]
    public async Task<IActionResult> Organizadores(CancellationToken cancellationToken) =>
        View(await CrearModeloAsync(new OrganizadorViewModel(), cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Organizadores(OrganizadorViewModel nuevo, CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _usuarioService.RegistrarOrganizadorAsync(nuevo, cancellationToken);
                TempData["SuccessMessage"] = $"Se creó la cuenta de {nuevo.Nombre.Trim()}. Ya puede publicar eventos.";
                return RedirectToAction(nameof(Organizadores));
            }
            catch (ReglaNegocioException exception)
            {
                ModelState.AddModelError("Nuevo.CorreoElectronico", exception.Message);
            }
        }

        return View(await CrearModeloAsync(nuevo, cancellationToken));
    }

    private async Task<OrganizadoresViewModel> CrearModeloAsync(OrganizadorViewModel nuevo, CancellationToken cancellationToken) =>
        new()
        {
            Cuentas = await _usuarioService.ListarOrganizadoresAsync(cancellationToken),
            Nuevo = nuevo
        };
}
