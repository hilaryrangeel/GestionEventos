using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace GestionEventosUniversidad.Data;

/// <summary>Fábrica de conexiones a SQL Server. La cadena vive en appsettings / User Secrets.</summary>
public interface IDatabaseHelper
{
    SqlConnection CreateConnection();
}

public sealed class DatabaseHelper : IDatabaseHelper
{
    private readonly string _connectionString;

    public DatabaseHelper(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'DefaultConnection'.");
    }

    public SqlConnection CreateConnection() => new(_connectionString);
}

/// <summary>Construye comandos de Dapper que siempre ejecutan procedimientos almacenados.</summary>
internal static class Sp
{
    public static CommandDefinition Comando(string procedimiento, object? parametros, CancellationToken cancellationToken = default) =>
        new(procedimiento, parametros, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
}
