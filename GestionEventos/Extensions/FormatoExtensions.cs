using System.Globalization;

namespace GestionEventosUniversidad.Extensions;

/// <summary>Formatos de fecha en español de México para las vistas.</summary>
public static class FormatoExtensions
{
    private static readonly CultureInfo Es = new("es-MX");

    public static string FechaLarga(this DateTime fecha) => fecha.ToString("dddd, d 'de' MMMM 'de' yyyy", Es);

    public static string FechaCorta(this DateTime fecha) => fecha.ToString("dd/MM/yyyy", Es);

    public static string Hora(this DateTime fecha) => fecha.ToString("HH:mm", Es) + " h";

    public static string MesAnio(this DateTime fecha)
    {
        var texto = fecha.ToString("MMMM 'de' yyyy", Es);
        return char.ToUpper(texto[0], Es) + texto[1..];
    }

    public static string Dia(this DateTime fecha) => fecha.ToString("dd", Es);

    public static string MesCorto(this DateTime fecha) => fecha.ToString("MMM", Es).TrimEnd('.');
}
