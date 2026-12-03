namespace GestionEventosUniversidad.Models;

/// <summary>Tabla Evento, más datos calculados por el procedimiento (conteo y estado del usuario actual).</summary>
public class Evento
{
    public int EventoID { get; set; }
    public int AdministradorID { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; }
    public string Lugar { get; set; } = string.Empty;
    public string Organizador { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public DateTime FechaPublicacion { get; set; }
    public bool Activo { get; set; }

    // Calculados en el SP.
    public int CantidadRegistrados { get; set; }
    public bool UsuarioRegistrado { get; set; }

    public bool Finalizado => FechaHora < DateTime.Now;
}
