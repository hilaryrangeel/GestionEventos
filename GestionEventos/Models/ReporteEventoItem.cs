namespace GestionEventosUniversidad.Models;

public class ReporteEventoItem
{
    public int EventoID { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; }
    public string Lugar { get; set; } = string.Empty;
    public int Registrados { get; set; }
    public int Cancelados { get; set; }
    public int Total => Registrados + Cancelados;
    public bool Finalizado => FechaHora < DateTime.Now;
}
