using Dapper;
using DapperQueryBuilder;
using InterpolatedSql.Dapper.SqlBuilders;
using Npgsql;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Filters;

namespace Persada.Pmo.ManagedService.Core.Repositories;

public sealed partial class Repository
{
    private static string ClusterColumns => $"""
        {Column("id",       alias: nameof(Cluster.Id))},
        {Column("name",     alias: nameof(Cluster.Name))},
        {Column("region",   alias: nameof(Cluster.Region))}
        """;

    public async Task<int> AddClusterAsync(Cluster cluster)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            INSERT INTO {Table("cluster"):raw} (
                {Column("id"):raw},
                {Column("name"):raw},
                {Column("region"):raw}
            )
            VALUES (
                {cluster.Id},
                {cluster.Name},
                {cluster.Region}
            )
            """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> AddBulkClustersAsync(IEnumerable<Cluster> clusters)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            int affectedRows = 0;

            foreach (Cluster cluster in clusters)
            {
                SqlBuilder sql = connection.SqlBuilder($"""
                    INSERT INTO {Table("cluster"):raw} (
                        {Column("id"):raw},
                        {Column("name"):raw},
                        {Column("region"):raw}
                    )
                    VALUES (
                        {cluster.Id},
                        {cluster.Name},
                        {cluster.Region}
                    )
                    """);

                affectedRows += await sql.ExecuteAsync(transaction);
            }

            await transaction.CommitAsync();
            return affectedRows;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<IReadOnlyList<Cluster>> GetAllClusterAsync()
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder dataSql = connection.SqlBuilder($"""
            SELECT
                {ClusterColumns:raw}
            FROM {Table("cluster"):raw}
            ORDER BY {Column("id")}
        """);

        IEnumerable<Cluster> result = await dataSql.QueryAsync<Cluster>();

        return result.ToList();
    }

    public async Task<PagedResult<Cluster>> GetClusterAsync(
        ClusterFilter filter,
        int offset,
        int limit)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        FormattableString whereClauses = ApplyFilter(filter);

        SqlBuilder dataSql = connection.SqlBuilder($"""
            SELECT
                {ClusterColumns:raw}
            FROM {Table("cluster"):raw}
            WHERE {whereClauses}
            ORDER BY {Column("id")}
            LIMIT {limit} OFFSET {offset}
        """);

        SqlBuilder countSql = connection.SqlBuilder($"""
            SELECT COUNT(*)
            FROM {Table("cluster"):raw}
        """);

        IEnumerable<Cluster> result = await dataSql.QueryAsync<Cluster>();
        int totalCount = await countSql.ExecuteScalarAsync<int>();

        return new PagedResult<Cluster>
        {
            Items = result.ToList(),
            TotalCount = totalCount
        };

        static FormattableString ApplyFilter(ClusterFilter filter)
        {
            List<FormattableString> conditions = new List<FormattableString>();

            if (filter.Id is not null)
            {
                string wildcard = $"%{filter.Id}%";

                conditions.Add($"""
                    {Column("id"):raw} ILIKE {wildcard}
                """);
            }

            if (filter.Name is not null)
            {
                string wildcard = $"%{filter.Name}%";

                conditions.Add($"""
                    {Column("name"):raw} ILIKE {wildcard}
                """);
            }

            if (filter.Region is not null)
            {
                string wildcard = $"%{filter.Region}%";

                conditions.Add($"""
                    {Column("region"):raw} ILIKE {wildcard}
                """);
            }

            if (conditions.Count == 0)
                return $"1=1";

            return conditions.AsWhereClauses("AND");
        }
    }
}