using Dapper;
using DapperQueryBuilder;
using InterpolatedSql.Dapper.SqlBuilders;
using Npgsql;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Filters;

namespace Persada.Pmo.ManagedService.Core.Repositories;

public sealed partial class Repository
{
    public async Task<int> AddSiteAsync(Site site)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            INSERT INTO pmo_ms.site (
                id,
                name,
                site_category,
                site_type,
                status,
                tlp_id,
                tlp_name,
                daop_kai,
                address,
                exact_coordinate,
                cluster_id
            )
            VALUES (
                {site.Id},
                {site.Name},
                {site.SiteCategory},
                {site.SiteType},
                {site.Status},
                {site.TlpId},
                {site.TlpName},
                {site.DaopKai},
                {site.Address},
                {site.ExactCoordinate},
                {site.ClusterId}
            )
            """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> AddBulkSitesAsync(IEnumerable<Site> sites)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            int affectedRows = 0;

            foreach (Site site in sites)
            {
                SqlBuilder sql = connection.SqlBuilder($"""
                    INSERT INTO pmo_ms.site (
                        id,
                        name,
                        site_category,
                        site_type,
                        status,
                        tlp_id,
                        tlp_name,
                        daop_kai,
                        address,
                        exact_coordinate,
                        cluster_id
                    )
                    VALUES (
                        {site.Id},
                        {site.Name},
                        {site.SiteCategory},
                        {site.SiteType},
                        {site.Status},
                        {site.TlpId},
                        {site.TlpName},
                        {site.DaopKai},
                        {site.Address},
                        {site.ExactCoordinate},
                        {site.ClusterId}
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

    public async Task<bool> IsSiteExistAsync(string siteId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT 1 FROM pmo_ms.site
            WHERE id = {siteId}
            LIMIT 1
        """);

        int? result = await sql.QueryFirstOrDefaultAsync<int?>();

        return result.HasValue;
    }

    public async Task<bool> IsSiteTeamExistAsync(string siteId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT 1 FROM pmo_ms.site_team
            WHERE site_id = {siteId}
            LIMIT 1
        """);

        int? result = await sql.QueryFirstOrDefaultAsync<int?>();

        return result.HasValue;
    }

    public async Task<int> AddSiteTeamAsync(SiteTeam siteTeam)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            INSERT INTO pmo_ms.site_team (
                site_manager,
                ops_leader,
                spv,
                fm_1,
                fm_2,
                site_id
            )
            VALUES (
                {siteTeam.GetManagerId()},
                {siteTeam.GetOpsLeaderId()},
                {siteTeam.GetSpvId()},
                {siteTeam.GetFm1Id()},
                {siteTeam.GetFm2Id()},
                {siteTeam.SiteId}
            )
            """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> UpdateSiteAsync(Site site)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.site
            SET
                status = {site.Status},
                cluster_id = {site.ClusterId}
            WHERE id = {site.Id}
        """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> UpdateSiteTeamAsync(SiteTeam siteTeam)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.site_team
            SET
                site_manager = {siteTeam.GetManagerId()},
                ops_leader = {siteTeam.GetOpsLeaderId()},
                spv = {siteTeam.GetSpvId()},
                fm_1 = {siteTeam.GetFm1Id()},
                fm_2 = {siteTeam.GetFm2Id()}
            WHERE site_id = {siteTeam.SiteId}
        """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> AddBulkSiteInfoAsync(IEnumerable<SiteTeam> siteTeams)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            int affectedRows = 0;

            foreach (SiteTeam siteTeam in siteTeams)
            {
                SqlBuilder sql = connection.SqlBuilder($"""
                    INSERT INTO pmo_ms.site_team (
                        site_manager,
                        ops_leader,
                        spv,
                        fm_1,
                        fm_2,
                        site_id
                    )
                    VALUES (
                        {siteTeam.SiteManager},
                        {siteTeam.OpsLeader},
                        {siteTeam.Spv},
                        {siteTeam.Fm1},
                        {siteTeam.Fm2},
                        {siteTeam.SiteId}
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

    public async Task<IReadOnlyList<SiteSnippetDto>> GetSiteSnippetsAsync()
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                id              AS {nameof(SiteSnippetDto.SiteId):raw},
                name            AS {nameof(SiteSnippetDto.SiteName):raw},
                site_category   AS {nameof(SiteSnippetDto.SiteCategory):raw}
            FROM pmo_ms.site
            ORDER BY id
            """);

        IEnumerable<SiteSnippetDto> result = await sql.QueryAsync<SiteSnippetDto>();

        return result.ToList();
    }

    private static string SiteDetailColumns => $"""
        s.id                AS {nameof(SiteDetailDto.SiteId)},
        s.name              AS {nameof(SiteDetailDto.SiteName)},
        s.site_category     AS {nameof(SiteDetailDto.SiteCategory)},
        s.site_type         AS {nameof(SiteDetailDto.SiteType)},
        s.status            AS {nameof(SiteDetailDto.SiteStatus)},
        s.tlp_id            AS {nameof(SiteDetailDto.TlpId)},
        s.tlp_name          AS {nameof(SiteDetailDto.TlpName)},
        s.daop_kai          AS {nameof(SiteDetailDto.DaopKai)},
        s.address           AS {nameof(SiteDetailDto.Address)},
        ST_Y(s.exact_coordinate::geometry) AS {nameof(SiteDetailDto.Latitude)},
        ST_X(s.exact_coordinate::geometry) AS {nameof(SiteDetailDto.Longitude)},
        s.cluster_id        AS {nameof(SiteDetailDto.ClusterId)},
        c.name              AS {nameof(SiteDetailDto.ClusterName)},
        c.region            AS {nameof(SiteDetailDto.Region)},
        sm.id               AS {nameof(SiteDetailDto.SiteManagerId)},
        sm.full_name        AS {nameof(SiteDetailDto.SiteManagerName)},
        ol.id               AS {nameof(SiteDetailDto.OpsLeaderId)},
        ol.full_name        AS {nameof(SiteDetailDto.OpsLeaderName)},
        spv.id              AS {nameof(SiteDetailDto.SpvId)},
        spv.full_name       AS {nameof(SiteDetailDto.SpvName)},
        fm1.id              AS {nameof(SiteDetailDto.Fm1Id)},
        fm1.full_name       AS {nameof(SiteDetailDto.Fm1Name)},
        fm2.id              AS {nameof(SiteDetailDto.Fm2Id)},
        fm2.full_name       AS {nameof(SiteDetailDto.Fm2Name)}
        """;

    public async Task<SiteDetailDto?> GetSiteDetailAsync(SiteFilter filter)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {SiteDetailColumns:raw}
            FROM pmo_ms.site s
            JOIN pmo_ms.cluster c
                ON c.id = s.cluster_id
            LEFT JOIN pmo_ms.site_team st
                ON st.site_id = s.id
            LEFT JOIN pmo_ms.user_account sm
                ON sm.id = st.site_manager
            LEFT JOIN pmo_ms.user_account ol
                ON ol.id = st.ops_leader
            LEFT JOIN pmo_ms.user_account spv
                ON spv.id = st.spv
            LEFT JOIN pmo_ms.user_account fm1
                ON fm1.id = st.fm_1
            LEFT JOIN pmo_ms.user_account fm2
                ON fm2.id = st.fm_2
            WHERE
                ({filter.SiteId}::text IS NULL OR s.id = {filter.SiteId})
            AND ({filter.SiteName}::text IS NULL OR s.name = {filter.SiteName})
            AND ({filter.SiteCategory}::text IS NULL OR s.site_category = {filter.SiteCategory})
            AND ({filter.SiteType}::text IS NULL OR s.site_type = {filter.SiteType})
            AND ({filter.SiteStatus}::text IS NULL OR s.status = {filter.SiteStatus})
            AND ({filter.ClusterId}::text IS NULL OR s.cluster_id = {filter.ClusterId})
            """);

        return await sql.QueryFirstOrDefaultAsync<SiteDetailDto>();
    }

    // // TODO: delete obsolete
    // [Obsolete]
    public async Task<IReadOnlyList<SiteDetailDto>> GetAllSiteDetailsAsync()
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        string baseJoinSql = $"""
            FROM pmo_ms.site s
            JOIN pmo_ms.cluster c
                ON c.id = s.cluster_id
            LEFT JOIN pmo_ms.site_team st
                ON st.site_id = s.id
            LEFT JOIN pmo_ms.user_account sm
                ON sm.id = st.site_manager
            LEFT JOIN pmo_ms.user_account ol
                ON ol.id = st.ops_leader
            LEFT JOIN pmo_ms.user_account spv
                ON spv.id = st.spv
            LEFT JOIN pmo_ms.user_account fm1
                ON fm1.id = st.fm_1
            LEFT JOIN pmo_ms.user_account fm2
                ON fm2.id = st.fm_2
        """;

        SqlBuilder dataSql = connection.SqlBuilder($"""
            SELECT {SiteDetailColumns:raw}
                {baseJoinSql:raw}
            ORDER BY s.name
            """);

        IEnumerable<SiteDetailDto> result = await dataSql.QueryAsync<SiteDetailDto>();

        return result.ToList();
    }

    public async Task<PagedResult<SiteDetailDto>> GetSiteDetailsAsync(
        SiteFilter filter,
        int offset,
        int limit)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        string baseJoinSql = $"""
            FROM pmo_ms.site s
            JOIN pmo_ms.cluster c
                ON c.id = s.cluster_id
            LEFT JOIN pmo_ms.site_team st
                ON st.site_id = s.id
            LEFT JOIN pmo_ms.user_account sm
                ON sm.id = st.site_manager
            LEFT JOIN pmo_ms.user_account ol
                ON ol.id = st.ops_leader
            LEFT JOIN pmo_ms.user_account spv
                ON spv.id = st.spv
            LEFT JOIN pmo_ms.user_account fm1
                ON fm1.id = st.fm_1
            LEFT JOIN pmo_ms.user_account fm2
                ON fm2.id = st.fm_2
        """;

        FormattableString whereClauses = ApplyFilter(filter);

        SqlBuilder dataSql = connection.SqlBuilder($"""
            SELECT {SiteDetailColumns:raw}
                {baseJoinSql:raw}
            WHERE {whereClauses}
            ORDER BY s.name
            LIMIT {limit}
            OFFSET {offset}
            """);

        SqlBuilder countSql = connection.SqlBuilder($"""
            SELECT COUNT(*)
                {baseJoinSql:raw}
            WHERE {whereClauses}
            """);

        IEnumerable<SiteDetailDto> result = await dataSql.QueryAsync<SiteDetailDto>();
        int totalCount = await countSql.ExecuteScalarAsync<int>();

        return new PagedResult<SiteDetailDto>
        {
            Items = result.ToList(),
            TotalCount = totalCount
        };

        static FormattableString ApplyFilter(SiteFilter filter)
        {
            List<FormattableString> conditions = new();

            if (!string.IsNullOrWhiteSpace(filter.SiteId))
            {
                conditions.Add($"""
                    COALESCE(s.id, '') ILIKE '%' || {filter.SiteId} || '%'
                """);
            }

            if (!string.IsNullOrWhiteSpace(filter.SiteName))
            {
                conditions.Add($"""
                    COALESCE(s.name, '') ILIKE '%' || {filter.SiteName} || '%'
                """);
            }

            if (!string.IsNullOrWhiteSpace(filter.SiteCategory))
            {
                conditions.Add($"""
                    s.site_category = {filter.SiteCategory}
                """);
            }

            if (!string.IsNullOrWhiteSpace(filter.SiteType))
            {
                conditions.Add($"""
                    s.site_type = {filter.SiteType}
                """);
            }

            if (!string.IsNullOrWhiteSpace(filter.SiteStatus))
            {
                conditions.Add($"""
                    s.status = {filter.SiteStatus}
                """);
            }

            if (!string.IsNullOrWhiteSpace(filter.ClusterId))
            {
                conditions.Add($"""
                    s.cluster_id = {filter.ClusterId}
                """);
            }

            if (conditions.Count == 0)
                return $"1=1";

            FormattableString result = conditions[0];

            for (int i = 1; i < conditions.Count; i++)
                result = $"{result} AND {conditions[i]}";

            return result;
        }
    }

    public async Task<IReadOnlyList<SiteMemberDto>> GetSiteMembersAsync(SiteMemberFilter filter)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                id              AS {nameof(SiteMemberDto.Id):raw},
                role            AS {nameof(SiteMemberDto.Role):raw},
                full_name       AS {nameof(SiteMemberDto.FullName):raw},
                phone_number    AS {nameof(SiteMemberDto.PhoneNumber):raw}
            FROM pmo_ms.user_account
            WHERE 1=1
            """);

        if (filter.Role != null && filter.Role.Length > 0)
            sql.Append($"""AND role = ANY({filter.Role})""");

        sql.Append($"""ORDER BY created_at DESC""");

        IEnumerable<SiteMemberDto> result = await sql.QueryAsync<SiteMemberDto>();

        return result.ToList();
    }
}