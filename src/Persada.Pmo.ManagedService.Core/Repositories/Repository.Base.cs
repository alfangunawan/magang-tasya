using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Persada.Pmo.ManagedService.Core.Repositories;

public sealed partial class Repository
{
    private readonly ILogger<Repository> _logger;
    private readonly NpgsqlDataSource _dataSource;

    public const string Schema = "pmo_ms";

    public Repository( ILogger<Repository> logger,
        NpgsqlDataSource dataSource)
    {
        _logger = logger;
        _dataSource = dataSource;
    }

    public static string Table(string table, string? alias = null)
    {
        return alias is null
            ? $"{Schema}.{table}"
            : $"{Schema}.{table} {alias}";
    }

    public static string Column(string column, string? alias = null)
    {
        return alias is null
            ? $"{column}"
            : $"{column} AS {alias}";
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

            const string sql = "SELECT 1";
            await connection.ExecuteScalarAsync<int>(sql);

            return true;
        }
        catch
        {
            return false;
        }
    }
}