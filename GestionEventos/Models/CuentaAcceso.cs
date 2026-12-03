namespace GestionEventosUniversidad.Models;

/// <summary>Resultado de buscar una cuenta por correo (Alumno o Administrador) para validar el acceso.</summary>
public class CuentaAcceso
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Hash { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public string? Carrera { get; set; }
}
