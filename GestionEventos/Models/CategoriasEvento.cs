namespace GestionEventosUniversidad.Models;

/// <summary>Categorías que menciona el reto: académicos, tecnológicos, culturales y científicos.</summary>
public static class CategoriasEvento
{
    public static readonly IReadOnlyList<string> Todas = new[]
    {
        "Académico", "Tecnológico", "Cultural", "Científico", "Deportivo", "Otro"
    };
}
