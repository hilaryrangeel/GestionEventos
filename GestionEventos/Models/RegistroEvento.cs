namespace GestionEventosUniversidad.Models;

/// <summary>
/// Tabla RegistroEvento (interés del usuario en un evento). Estado: "Registrado" o "Cancelado".
/// Las propiedades de evento vienen del JOIN para pintar "Mis registros".
/// </summary>
public class RegistroEvento
{
    public const string Registrado = "Registrado";
    public const string Cancelado = "Cancelado";

    public int RegistroEventoID { get; set; }
    public int UsuarioID { get; set; }
    public int EventoID { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string Estado { get; set; } = Registrado;

    public string NombreEvento { get; set; } = string.Empty;
    public DateTime FechaHoraEvento { get; set; }
    public string Lugar { get; set; } = string.Empty;
    public string Organizador { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public bool EventoActivo { get; set; }
}
