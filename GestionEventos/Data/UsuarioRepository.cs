using Dapper;
using GestionEventosUniversidad.Models;

namespace GestionEventosUniversidad.Data;

public interface IUsuarioRepository
{
    Task<int> RegistrarAsync(string nombreCompleto, string correo, string passwordHash, string? carreraDepartamento, CancellationToken cancellationToken = default);
    Task<CuentaAcceso?> ObtenerParaAccesoAsync(string correo, CancellationToken cancellationToken = default);
    Task ActualizarHashAsync(int cuentaId, string rol, string nuevoHash, CancellationToken cancellationToken = default);
    Task<Usuario?> ObtenerPorIdAsync(int usuarioId, CancellationToken cancellationToken = default);
    Task<int> RegistrarAdministradorAsync(string nombre, string correo, string passwordHash, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Administrador>> ListarAdministradoresAsync(CancellationToken cancellationToken = default);
}

/// <summary>Solo habla con procedimientos almacenados; no contiene SQL suelto.</summary>
public sealed class UsuarioRepository : IUsuarioRepository
{
    private readonly IDatabaseHelper _db;

    public UsuarioRepository(IDatabaseHelper db) => _db = db;

    public async Task<int> RegistrarAsync(string nombreCompleto, string correo, string passwordHash, string? carreraDepartamento, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Usuario_Registrar", new
        {
            NombreCompleto = nombreCompleto,
            CorreoElectronico = correo,
            ContrasenaHash = passwordHash,
            CarreraDepartamento = carreraDepartamento
        }, cancellationToken);

        return await ErroresBaseDatos.TraducirAsync(() => connection.QuerySingleAsync<int>(comando));
    }

    public async Task<CuentaAcceso?> ObtenerParaAccesoAsync(string correo, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Cuenta_ConsultarParaAcceso", new { CorreoElectronico = correo }, cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<CuentaAcceso>(comando);
    }

    public async Task ActualizarHashAsync(int cuentaId, string rol, string nuevoHash, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Cuenta_ActualizarHash", new { Id = cuentaId, Rol = rol, ContrasenaHash = nuevoHash }, cancellationToken);
        await connection.ExecuteAsync(comando);
    }

    public async Task<Usuario?> ObtenerPorIdAsync(int usuarioId, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Usuario_ConsultarPorId", new { UsuarioID = usuarioId }, cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<Usuario>(comando);
    }

    public async Task<int> RegistrarAdministradorAsync(string nombre, string correo, string passwordHash, CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Administrador_Registrar", new
        {
            Nombre = nombre,
            CorreoElectronico = correo,
            ContrasenaHash = passwordHash
        }, cancellationToken);

        return await ErroresBaseDatos.TraducirAsync(() => connection.QuerySingleAsync<int>(comando));
    }

    public async Task<IReadOnlyList<Administrador>> ListarAdministradoresAsync(CancellationToken cancellationToken = default)
    {
        using var connection = _db.CreateConnection();
        var comando = Sp.Comando("dbo.Administrador_ConsultarTodos", null, cancellationToken);
        var filas = await connection.QueryAsync<Administrador>(comando);
        return filas.ToList();
    }
}
