using Dapper;
using GestionEventosUniversidad.Models;

namespace GestionEventosUniversidad.Data;

public interface IProyectoRepository
{
    Task<int> PublicarAsync(int usuarioId, string nombre, string descripcion, string carreraDepartamento, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Proyecto>> ListarAsync(string? buscar, int? cantidad, CancellationToken cancellationToken = default);
    Task<Proyecto?> ObtenerPorIdAsync(int proyectoId, CancellationToken cancellationToken = default);
    Task ActualizarAsync(int usuarioId, int proyectoId, string nombre, string descripcion, string carreraDepartamento, CancellationToken cancellationToken = default);
    Task RetirarAsync(int cuentaId, bool esAdministrador, int proyectoId, CancellationToken cancellationToken = default);
}

public sealed class ProyectoRepository : IProyectoRepository
{
    private readonly IDatabaseHelper _db;

    public ProyectoRepository(IDatabaseHelper db) => _db = db;

    public async Task<int> PublicarAsync(int usuarioId, string nombre, string descripcion, string carreraDepartamento, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Proyecto_Publicar", new
        {
            UsuarioID = usuarioId,
            Nombre = nombre,
            Descripcion = descripcion,
            CarreraDepartamento = carreraDepartamento
        }, cancellationToken);

        return await ErroresBaseDatos.TraducirAsync(() => connection.QuerySingleAsync<int>(comando));
    }

    public async Task<IReadOnlyList<Proyecto>> ListarAsync(string? buscar, int? cantidad, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Proyecto_ConsultarTodos", new { Buscar = buscar, Cantidad = cantidad }, cancellationToken);
        var proyectos = await connection.QueryAsync<Proyecto>(comando);
        return proyectos.ToList();
    }

    public async Task<Proyecto?> ObtenerPorIdAsync(int proyectoId, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Proyecto_ConsultarPorId", new { ProyectoID = proyectoId }, cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<Proyecto>(comando);
    }

    public async Task ActualizarAsync(int usuarioId, int proyectoId, string nombre, string descripcion, string carreraDepartamento, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Proyecto_Actualizar", new
        {
            ProyectoID = proyectoId,
            UsuarioID = usuarioId,
            Nombre = nombre,
            Descripcion = descripcion,
            CarreraDepartamento = carreraDepartamento
        }, cancellationToken);

        await ErroresBaseDatos.TraducirSinResultadoAsync(() => connection.ExecuteAsync(comando));
    }

    public async Task RetirarAsync(int cuentaId, bool esAdministrador, int proyectoId, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Proyecto_Retirar", new
        {
            ProyectoID = proyectoId,
            UsuarioID = cuentaId,
            EsAdministrador = esAdministrador
        }, cancellationToken);

        await ErroresBaseDatos.TraducirSinResultadoAsync(() => connection.ExecuteAsync(comando));
    }
}
