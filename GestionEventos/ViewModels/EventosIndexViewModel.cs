using GestionEventosUniversidad.Models;

namespace GestionEventosUniversidad.ViewModels;

public class EventosIndexViewModel
{
    public IReadOnlyList<Evento> Eventos { get; set; } = Array.Empty<Evento>();
    public string? Categoria { get; set; }
    public string? Buscar { get; set; }
}
