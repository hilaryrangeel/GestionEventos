using System.Security.Claims;

namespace GestionEventosUniversidad.Extensions;

public static class ClaimsPrincipalExtensions
{
    public const string RolAlumno = "Alumno";
    public const string RolAdministrador = "Administrador";

    /// <summary>Id de la cuenta (Usuario o Administrador) tomado SIEMPRE de los claims de la cookie, nunca del formulario.</summary>
    public static int? ObtenerCuentaId(this ClaimsPrincipal user)
    {
        var valor = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(valor, out var id) ? id : null;
    }

    /// <summary>Id de Usuario solo si la sesión es de un Alumno (los ids de Usuario y Administrador son tablas distintas).</summary>
    public static int? ObtenerAlumnoId(this ClaimsPrincipal user) =>
        user.IsInRole(RolAlumno) ? user.ObtenerCuentaId() : null;
}
