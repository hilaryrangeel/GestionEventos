using GestionEventosUniversidad.Models;

namespace GestionEventosUniversidad.ViewModels;

public class ProyectosIndexViewModel
{
    public IReadOnlyList<Proyecto> Proyectos { get; set; } = Array.Empty<Proyecto>();
    public string? Buscar { get; set; }
}
