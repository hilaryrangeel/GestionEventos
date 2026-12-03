using GestionEventosUniversidad.Models;
using Microsoft.Data.SqlClient;

namespace GestionEventosUniversidad.Data;

/// <summary>
/// Traduce los códigos que lanzan los procedimientos (THROW 5xxxx) a excepciones del dominio
/// con mensajes en español.
/// </summary>
internal static class ErroresBaseDatos
{
    private static readonly Dictionary<int, string> Mensajes = new()
    {
        [50001] = "Ya existe una cuenta con ese correo electrónico.",
        [50010] = "Tu cuenta no tiene permiso para realizar esta acción sobre eventos.",
        [50011] = "La fecha y hora del evento debe ser posterior al momento actual.",
        [50012] = "El evento no existe o ya fue retirado.",
        [50020] = "Tu cuenta no está activa; no puedes publicar proyectos.",
        [50021] = "El proyecto no existe o no te pertenece.",
        [50040] = "Tu cuenta ya no está activa. Inicia sesión nuevamente o contacta al administrador.",
        [50041] = "Este evento ya no está disponible para registrarse.",
        [50042] = "Ya registraste tu interés en este evento.",
        [50043] = "No tienes un registro activo en este evento.",
        [2601] = "Ese registro ya existe.",
        [2627] = "Ese registro ya existe."
    };

    public static async Task<T> TraducirAsync<T>(Func<Task<T>> accion)
    {
        try
        {
            return await accion();
        }
        catch (SqlException exception) when (Mensajes.ContainsKey(exception.Number))
        {
            throw new ReglaNegocioException(Mensajes[exception.Number]);
        }
    }

    public static async Task TraducirSinResultadoAsync(Func<Task> accion)
    {
        try
        {
            await accion();
        }
        catch (SqlException exception) when (Mensajes.ContainsKey(exception.Number))
        {
            throw new ReglaNegocioException(Mensajes[exception.Number]);
        }
    }
}
