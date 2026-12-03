using GestionEventosUniversidad.Models;

namespace GestionEventosUniversidad.ViewModels;

public class OrganizadoresViewModel
{
    public IReadOnlyList<Administrador> Cuentas { get; set; } = Array.Empty<Administrador>();
    public OrganizadorViewModel Nuevo { get; set; } = new();
}
