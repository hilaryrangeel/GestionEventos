using GestionEventosUniversidad.Models;

namespace GestionEventosUniversidad.ViewModels;

public class HomeViewModel
{
    public IReadOnlyList<Evento> Eventos { get; set; } = Array.Empty<Evento>();
    public IReadOnlyList<Proyecto> Proyectos { get; set; } = Array.Empty<Proyecto>();
    public ResumenPortada Resumen { get; set; } = new();
}
