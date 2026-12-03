namespace GestionEventosUniversidad.Models;

/// <summary>Tabla Usuario (rol Alumno).</summary>
public class Usuario
{
    public int UsuarioID { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string CorreoElectronico { get; set; } = string.Empty;
    public string ContrasenaHash { get; set; } = string.Empty;
    public string? CarreraDepartamento { get; set; }
    public DateTime FechaRegistro { get; set; }
    public bool Activo { get; set; }
}
