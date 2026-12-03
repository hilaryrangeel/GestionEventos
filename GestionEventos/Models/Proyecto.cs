namespace GestionEventosUniversidad.Models;

/// <summary>Tabla Proyecto; NombreEstudiante viene del JOIN con Usuario.</summary>
public class Proyecto
{
    public int ProyectoID { get; set; }
    public int UsuarioID { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string CarreraDepartamento { get; set; } = string.Empty;
    public DateTime FechaPublicacion { get; set; }
    public bool Activo { get; set; }

    public string NombreEstudiante { get; set; } = string.Empty;
}
