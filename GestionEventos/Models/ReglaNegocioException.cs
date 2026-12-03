namespace GestionEventosUniversidad.Models;

/// <summary>
/// Excepción tipada del dominio: el mensaje ya está en español y es seguro mostrarlo al usuario.
/// Nunca se muestra un error SQL crudo.
/// </summary>
public sealed class ReglaNegocioException : Exception
{
    public ReglaNegocioException(string mensaje) : base(mensaje) { }
}
