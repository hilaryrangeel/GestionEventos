using Dapper;
using GestionEventosUniversidad.Models;
using Microsoft.AspNetCore.Identity;

namespace GestionEventosUniversidad.Data;

/// <summary>
/// Crea al arrancar el administrador inicial (el hash solo puede generarlo la app) y,
/// si no hay eventos, tres eventos de ejemplo. Usa procedimientos; es idempotente.
/// </summary>
public sealed class DbSeeder
{
    private readonly IDatabaseHelper _db;
    private readonly IPasswordHasher<Usuario> _hasher;
    private readonly IConfiguration _configuration;

    public DbSeeder(IDatabaseHelper db, IPasswordHasher<Usuario> hasher, IConfiguration configuration)
    {
        _db = db;
        _hasher = hasher;
        _configuration = configuration;
    }

    public async Task EjecutarAsync()
    {
        var nombre = _configuration["AdminInicial:Nombre"] ?? "Administrador";
        var correo = _configuration["AdminInicial:Correo"];
        var password = _configuration["AdminInicial:Password"];

        if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        correo = correo.Trim().ToLowerInvariant();
        var hash = _hasher.HashPassword(new Usuario { NombreCompleto = nombre, CorreoElectronico = correo }, password);

        using var connection = _db.CreateConnection();

        var administradorId = await connection.QuerySingleOrDefaultAsync<int?>(
            Sp.Comando("dbo.Administrador_Sembrar", new { Nombre = nombre, CorreoElectronico = correo, ContrasenaHash = hash }));

        if (administradorId is not null)
        {
            await connection.ExecuteAsync(
                Sp.Comando("dbo.Evento_SembrarEjemplos", new { AdministradorID = administradorId.Value }));
        }
    }
}
