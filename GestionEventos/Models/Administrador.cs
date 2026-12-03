namespace GestionEventosUniversidad.Models;

/// <summary>Tabla Administrador: publica y administra los eventos.</summary>
public class Administrador
{
    public int AdministradorID { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CorreoElectronico { get; set; } = string.Empty;
    public string ContrasenaHash { get; set; } = string.Empty;
}
