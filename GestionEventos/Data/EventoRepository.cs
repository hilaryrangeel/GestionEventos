using Dapper;
using GestionEventosUniversidad.Models;

namespace GestionEventosUniversidad.Data;

public interface IEventoRepository
{
    Task<int> CrearAsync(int administradorId, string nombre, string descripcion, DateTime fechaHora, string lugar, string organizador, string categoria, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Evento>> ListarAsync(int? usuarioId, string? categoria, string? buscar, bool soloProximos, int? cantidad, CancellationToken cancellationToken = default);
    Task<Evento?> ObtenerPorIdAsync(int eventoId, int? usuarioId, CancellationToken cancellationToken = default);
    Task ActualizarAsync(int administradorId, int eventoId, string nombre, string descripcion, DateTime fechaHora, string lugar, string organizador, string categoria, CancellationToken cancellationToken = default);
    Task RetirarAsync(int administradorId, int eventoId, CancellationToken cancellationToken = default);

    Task RegistrarInteresAsync(int usuarioId, int eventoId, CancellationToken cancellationToken = default);
    Task CancelarRegistroAsync(int usuarioId, int eventoId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RegistroEvento>> ListarRegistrosUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ReporteEventoItem>> ReporteAsync(CancellationToken cancellationToken = default);
    Task<ResumenPortada> ResumenPortadaAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Evento>> ListarPorRangoAsync(DateTime desde, DateTime hasta, int? usuarioId, CancellationToken cancellationToken = default);
}

public sealed class EventoRepository : IEventoRepository
{
    private readonly IDatabaseHelper _db;

    public EventoRepository(IDatabaseHelper db) => _db = db;

    public async Task<int> CrearAsync(int administradorId, string nombre, string descripcion, DateTime fechaHora, string lugar, string organizador, string categoria, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Evento_Crear", new
        {
            AdministradorID = administradorId,
            Nombre = nombre,
            Descripcion = descripcion,
            FechaHora = fechaHora,
            Lugar = lugar,
            Organizador = organizador,
            Categoria = categoria
        }, cancellationToken);

        return await ErroresBaseDatos.TraducirAsync(() => connection.QuerySingleAsync<int>(comando));
    }

    public async Task<IReadOnlyList<Evento>> ListarAsync(int? usuarioId, string? categoria, string? buscar, bool soloProximos, int? cantidad, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Evento_ConsultarTodos", new
        {
            UsuarioID = usuarioId,
            Categoria = categoria,
            Buscar = buscar,
            SoloProximos = soloProximos,
            Cantidad = cantidad
        }, cancellationToken);

        var eventos = await connection.QueryAsync<Evento>(comando);
        return eventos.ToList();
    }

    public async Task<Evento?> ObtenerPorIdAsync(int eventoId, int? usuarioId, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Evento_ConsultarPorId", new { EventoID = eventoId, UsuarioID = usuarioId }, cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<Evento>(comando);
    }

    public async Task ActualizarAsync(int administradorId, int eventoId, string nombre, string descripcion, DateTime fechaHora, string lugar, string organizador, string categoria, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Evento_Actualizar", new
        {
            EventoID = eventoId,
            AdministradorID = administradorId,
            Nombre = nombre,
            Descripcion = descripcion,
            FechaHora = fechaHora,
            Lugar = lugar,
            Organizador = organizador,
            Categoria = categoria
        }, cancellationToken);

        await ErroresBaseDatos.TraducirSinResultadoAsync(() => connection.ExecuteAsync(comando));
    }

    public async Task RetirarAsync(int administradorId, int eventoId, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Evento_Retirar", new { EventoID = eventoId, AdministradorID = administradorId }, cancellationToken);
        await ErroresBaseDatos.TraducirSinResultadoAsync(() => connection.ExecuteAsync(comando));
    }

    public async Task RegistrarInteresAsync(int usuarioId, int eventoId, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.RegistroEvento_Registrar", new { UsuarioID = usuarioId, EventoID = eventoId }, cancellationToken);
        await ErroresBaseDatos.TraducirSinResultadoAsync(() => connection.ExecuteAsync(comando));
    }

    public async Task CancelarRegistroAsync(int usuarioId, int eventoId, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.RegistroEvento_Cancelar", new { UsuarioID = usuarioId, EventoID = eventoId }, cancellationToken);
        await ErroresBaseDatos.TraducirSinResultadoAsync(() => connection.ExecuteAsync(comando));
    }

    public async Task<IReadOnlyList<RegistroEvento>> ListarRegistrosUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.RegistroEvento_ConsultarPorUsuario", new { UsuarioID = usuarioId }, cancellationToken);
        var registros = await connection.QueryAsync<RegistroEvento>(comando);
        return registros.ToList();
    }

    public async Task<IReadOnlyList<ReporteEventoItem>> ReporteAsync(CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Evento_ReporteRegistros", null, cancellationToken);
        var filas = await connection.QueryAsync<ReporteEventoItem>(comando);
        return filas.ToList();
    }

    public async Task<ResumenPortada> ResumenPortadaAsync(CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Portada_Resumen", null, cancellationToken);
        return await connection.QuerySingleAsync<ResumenPortada>(comando);
    }

    public async Task<IReadOnlyList<Evento>> ListarPorRangoAsync(DateTime desde, DateTime hasta, int? usuarioId, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Evento_ConsultarPorRango", new { Desde = desde, Hasta = hasta, UsuarioID = usuarioId }, cancellationToken);
        var eventos = await connection.QueryAsync<Evento>(comando);
        return eventos.ToList();
    }
}
