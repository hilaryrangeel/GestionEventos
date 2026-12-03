using GestionEventosUniversidad.Models;

namespace GestionEventosUniversidad.ViewModels;

public class DiaCalendario
{
    public DateTime Fecha { get; set; }
    public bool EsMesActual { get; set; }
    public bool EsHoy { get; set; }
    public List<Evento> Eventos { get; set; } = new();
}

public class CalendarioViewModel
{
    /// <summary>Primer día del mes que se muestra.</summary>
    public DateTime Primero { get; set; }

    /// <summary>Semanas (de lunes a domingo) que cubren el mes, incluyendo días de meses vecinos.</summary>
    public List<List<DiaCalendario>> Semanas { get; set; } = new();

    public DateTime Anterior => Primero.AddMonths(-1);
    public DateTime Siguiente => Primero.AddMonths(1);
    public int EventosDelMes { get; set; }
}
