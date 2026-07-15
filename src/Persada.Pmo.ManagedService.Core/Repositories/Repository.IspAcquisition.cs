using Dapper;
using DapperQueryBuilder;
using InterpolatedSql.Dapper.SqlBuilders;
using Microsoft.Extensions.Logging;
using Npgsql;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Filters;

namespace Persada.Pmo.ManagedService.Core.Repositories;

public sealed partial class Repository
{
    public async Task<int> AddIspAcquisitionAsync(IspAcquisition ispAcquisition)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            INSERT INTO {Table("isp_acquisition"):raw} (
                {Column("isp_name"):raw},
                {Column("contact_name"):raw},
                {Column("contact_phone"):raw},
                {Column("contact_email"):raw},
                {Column("contact_address"):raw},
                {Column("is_active"):raw}
            )
            VALUES (
                {ispAcquisition.IspName},
                {ispAcquisition.ContactName},
                {ispAcquisition.ContactPhone},
                {ispAcquisition.ContactEmail},
                {ispAcquisition.ContactAddress},
                {ispAcquisition.IsActive}
            )
            """);

        return await sql.ExecuteAsync();
    }

    public async Task<IReadOnlyList<IspAcquisition>> GetIspAcquisitionsAsync()
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {Column("id", alias: nameof(IspAcquisition.Id)):raw},
                {Column("isp_name", alias: nameof(IspAcquisition.IspName)):raw},
                {Column("contact_name", alias: nameof(IspAcquisition.ContactName)):raw},
                {Column("contact_phone", alias: nameof(IspAcquisition.ContactPhone)):raw},
                {Column("contact_email", alias: nameof(IspAcquisition.ContactEmail)):raw},
                {Column("contact_address", alias: nameof(IspAcquisition.ContactAddress)):raw},
                {Column("is_active", alias: nameof(IspAcquisition.IsActive)):raw}
            FROM {Table("isp_acquisition"):raw}
            """);

        IEnumerable<IspAcquisition> result = await sql.QueryAsync<IspAcquisition>();

        return result.ToList();
    }

    public async Task<PagedResult<IspAcquisition>> GetIspAcquisitionsAsync(
        IspAcquisitionFilter filter,
        int offset,
        int limit)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        string baseSql = $"""
            {Column("id", alias: nameof(IspAcquisition.Id)):raw},
            {Column("isp_name", alias: nameof(IspAcquisition.IspName)):raw},
            {Column("contact_name", alias: nameof(IspAcquisition.ContactName)):raw},
            {Column("contact_phone", alias: nameof(IspAcquisition.ContactPhone)):raw},
            {Column("contact_email", alias: nameof(IspAcquisition.ContactEmail)):raw},
            {Column("contact_address", alias: nameof(IspAcquisition.ContactAddress)):raw},
            {Column("is_active", alias: nameof(IspAcquisition.IsActive)):raw}
        """;

        FormattableString whereClauses = ApplyFilter(filter);

        SqlBuilder dataSql = connection.SqlBuilder($"""
            SELECT {baseSql:raw}
            FROM {Table("isp_acquisition"):raw}
            WHERE {whereClauses}
            ORDER BY {Column("contact_name")} ASC
            LIMIT {limit} OFFSET {offset}
        """);

        SqlBuilder countSql = connection.SqlBuilder($"""
            SELECT COUNT(*)
            FROM {Table("isp_acquisition"):raw}
            WHERE {whereClauses}
        """);

        IEnumerable<IspAcquisition> result = await dataSql.QueryAsync<IspAcquisition>();
        int totalCount = await countSql.ExecuteScalarAsync<int>();

        return new PagedResult<IspAcquisition>
        {
            Items = result.ToList(),
            TotalCount = totalCount
        };

        static FormattableString ApplyFilter(IspAcquisitionFilter filter)
        {
            List<FormattableString> conditions = new();

            if (!string.IsNullOrWhiteSpace(filter.IspName))
            {
                string wildcard = $"%{filter.IspName}%";

                conditions.Add($"""
                    {Column("isp_name"):raw} ILIKE {wildcard}
                """);
            }

            if (!string.IsNullOrWhiteSpace(filter.ContactName))
            {
                string wildcard = $"%{filter.ContactName}%";

                conditions.Add($"""
                    {Column("contact_name"):raw} ILIKE {wildcard}
                """);
            }

            if (conditions.Count == 0)
                return $"1=1";

            return conditions.AsWhereClauses("AND");
        }
    }

    public async Task<int> AddIspAcquisitionAreaAsync(IspAcquisitionArea ispAcquisitionArea)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            INSERT INTO {Table("isp_acquisition_area"):raw} (
                {Column("name"):raw},
                {Column("address"):raw},
                {Column("exact_coordinate"):raw},
                {Column("isp_acquisition_id"):raw}
            )
            VALUES (
                {ispAcquisitionArea.Name},
                {ispAcquisitionArea.Address},
                {ispAcquisitionArea.ExactCoordinate},
                {ispAcquisitionArea.IspAcquisitionId}
            )
            """);

        return await sql.ExecuteAsync();
    }

    public async Task<IReadOnlyList<IspAcquisitionArea>> GetIspAcquisitionAreasAsync(Guid ispId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {Column("id", alias: nameof(IspAcquisitionArea.Id)):raw},
                {Column("name", alias: nameof(IspAcquisitionArea.Name)):raw},
                {Column("address", alias: nameof(IspAcquisitionArea.Address)):raw},
                {Column("exact_coordinate", alias: nameof(IspAcquisitionArea.ExactCoordinate)):raw},
                {Column("isp_acquisition_id", alias: nameof(IspAcquisitionArea.IspAcquisitionId)):raw}
            FROM {Table("isp_acquisition_area"):raw}
            WHERE {Column("isp_acquisition_id"):raw} = {ispId}
            """);

        IEnumerable<IspAcquisitionArea> result = await sql.QueryAsync<IspAcquisitionArea>();

        return result.ToList();
    }

    public async Task<PagedResult<IspAcquisitionAreaDto>> GetIspAcquisitionAreasAsync(
        IspAcquisitionAreaFilter filter,
        int offset,
        int limit)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        FormattableString whereClause = ApplyFilter(filter);

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {Column("a.id"):raw},
                {Column("a.name"):raw},
                {Column("a.address"):raw},
                {Column("a.exact_coordinate"):raw},
                {Column("a.isp_acquisition_id"):raw},
                {Column("i.id"):raw},
                {Column("i.isp_name"):raw}
            FROM {Table("isp_acquisition_area", alias: "a"):raw}
            LEFT JOIN {Table("isp_acquisition", alias: "i"):raw}
                ON {Column("a.isp_acquisition_id"):raw} = {Column("i.id"):raw}
            WHERE {whereClause}
            ORDER BY {Column("a.name")} ASC
            LIMIT {limit} OFFSET {offset}
        """);

        SqlBuilder countSql = connection.SqlBuilder($"""
            SELECT COUNT(*)
            FROM {Table("isp_acquisition_area", alias: "a"):raw}
            LEFT JOIN {Table("isp_acquisition", alias: "i"):raw}
                ON {Column("a.isp_acquisition_id"):raw} = {Column("i.id"):raw}
            WHERE {whereClause}
        """);

        IEnumerable<IspAcquisitionAreaDto> result = await sql
            .QueryAsync<IspAcquisitionAreaDto, IspAcquisition, IspAcquisitionAreaDto>(
            (area, isp) =>
            {
                area.IspAcquisition = isp;
                return area;
            },
            splitOn: "id"
        );

        int totalCount = await countSql.ExecuteScalarAsync<int>();

        return new PagedResult<IspAcquisitionAreaDto>
        {
            Items = result.ToList(),
            TotalCount = totalCount
        };

        static FormattableString ApplyFilter(IspAcquisitionAreaFilter filter)
        {
            List<FormattableString> conditions = new();

            if (!string.IsNullOrWhiteSpace(filter.AreaName))
            {
                string wildcard = $"%{filter.AreaName}%";

                conditions.Add($"""
                    {Column("a.name"):raw} ILIKE {wildcard}
                """);
            }

            if (!string.IsNullOrWhiteSpace(filter.IspName))
            {
                string wildcard = $"{filter.IspName}";

                conditions.Add($"""
                    {Column("i.isp_name"):raw} LIKE {wildcard}
                """);
            }

            if (conditions.Count == 0)
                return $"1=1";

            return conditions.AsWhereClauses("AND");
        }
    }

    public async Task<DeviceAuditPreviewDto> AddIspAcquisitionDeviceAuditAsync(
        IspAcquisitionDeviceAudit deviceAudit)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // lock per task + device category
            SqlBuilder advisoryLock = connection.SqlBuilder($"""
                SELECT pg_advisory_xact_lock(
                    hashtext({deviceAudit.TaskId}::text || '_' || LOWER({deviceAudit.DeviceCategory}))
                )
            """);

            await advisoryLock.ExecuteAsync(transaction);

            SqlBuilder insertAudit = connection.SqlBuilder($"""
                INSERT INTO {Table("isp_acquisition_device_audit"):raw} (
                    {Column("task_id"):raw},
                    {Column("audit_area_id"):raw},
                    {Column("device_category"):raw},
                    {Column("device_name"):raw},
                    {Column("audit_details"):raw},
                    {Column("exact_coordinate"):raw},
                    {Column("created_by"):raw}
                )
                VALUES (
                    {deviceAudit.TaskId},
                    {deviceAudit.IspAcquisitionAreaId},
                    LOWER({deviceAudit.DeviceCategory}),
                    CASE
                        WHEN LOWER({deviceAudit.DeviceCategory}) IN ('pole','odc','odp')
                        THEN LOWER({deviceAudit.DeviceCategory}) || '_' ||
                            (
                                SELECT COUNT(*)
                                FROM {Table("isp_acquisition_device_audit"):raw}
                                WHERE {Column("task_id"):raw} = {deviceAudit.TaskId}
                                AND {Column("device_category"):raw} = LOWER({deviceAudit.DeviceCategory})
                            )
                        ELSE LOWER({deviceAudit.DeviceName})
                    END,
                    {deviceAudit.AuditDetails},
                    {deviceAudit.ExactCoordinate},
                    {deviceAudit.CreatedBy}
                )
                RETURNING
                    {Column("id",                   alias: nameof(DeviceAuditPreviewDto.Id)):raw},
                    {Column("device_category",      alias: nameof(DeviceAuditPreviewDto.DeviceCategory)):raw},
                    {Column("device_name",          alias: nameof(DeviceAuditPreviewDto.DeviceName)):raw},
                    {Column("ST_Y(exact_coordinate::geometry)", alias: nameof(DeviceAuditPreviewDto.Latitude)):raw},
                    {Column("ST_X(exact_coordinate::geometry)", alias: nameof(DeviceAuditPreviewDto.Longitude)):raw}
            """);

            DeviceAuditPreviewDto result = await insertAudit
                .QuerySingleAsync<DeviceAuditPreviewDto>(transaction);

            if (deviceAudit.DependencyIds.Length > 0)
            {
                foreach (Guid dependencyId in deviceAudit.DependencyIds)
                {
                    SqlBuilder insertDependency = connection.SqlBuilder($"""
                        INSERT INTO {Table("isp_acquisition_device_dependency"):raw} (
                            {Column("audit_id"):raw},
                            {Column("dependency_id"):raw}
                        )
                        VALUES (
                            {result.Id},
                            {dependencyId}
                        )
                    """);

                    await insertDependency.ExecuteAsync(transaction);
                }
            }

            await transaction.CommitAsync();
            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<int> EditIspAcquisitionDeviceAuditAsync(IspAcquisitionDeviceAudit deviceAudit)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            // update main audit
            SqlBuilder updateAudit = connection.SqlBuilder($"""
                UPDATE {Table("isp_acquisition_device_audit"):raw}
                SET
                    {Column("audit_details"):raw} = {deviceAudit.AuditDetails},
                    {Column("exact_coordinate"):raw} = {deviceAudit.ExactCoordinate}
                WHERE {Column("id"):raw} = {deviceAudit.Id}
                """);

            int rows = await updateAudit.ExecuteAsync(transaction);

            // delete existing dependencies
            SqlBuilder deleteDependencies = connection.SqlBuilder($"""
                DELETE FROM {Table("isp_acquisition_device_dependency"):raw}
                WHERE {Column("audit_id"):raw} = {deviceAudit.Id}
                """);

            await deleteDependencies.ExecuteAsync(transaction);

            // insert new dependencies
            if (deviceAudit.DependencyIds.Length > 0)
            {
                foreach (Guid dependencyId in deviceAudit.DependencyIds)
                {
                    SqlBuilder insertDependency = connection.SqlBuilder($"""
                        INSERT INTO {Table("isp_acquisition_device_dependency"):raw} (
                            {Column("audit_id"):raw},
                            {Column("dependency_id"):raw}
                        )
                        VALUES (
                            {deviceAudit.Id},
                            {dependencyId}
                        )
                        """);

                    await insertDependency.ExecuteAsync(transaction);
                }
            }

            await transaction.CommitAsync();
            return rows;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static string DeviceAuditDetailColumns => $"""
        {Column("a.id",                 alias: nameof(DeviceAuditDetailDto.Id))},
        {Column("a.task_id",            alias: nameof(DeviceAuditDetailDto.TaskId))},
        {Column("a.audit_area_id",      alias: nameof(DeviceAuditDetailDto.AuditAreaId))},
        {Column("isp.isp_name",         alias: nameof(DeviceAuditDetailDto.IspName))},
        {Column("aa.name",              alias: nameof(DeviceAuditDetailDto.AuditArea))},
        {Column("a.device_category",    alias: nameof(DeviceAuditDetailDto.DeviceCategory))},
        {Column("a.device_name",        alias: nameof(DeviceAuditDetailDto.DeviceName))},
        {Column("a.audit_details",      alias: nameof(DeviceAuditDetailDto.AuditDetails))},
        {Column("ST_Y(a.exact_coordinate::geometry)", alias: nameof(DeviceAuditDetailDto.Latitude))},
        {Column("ST_X(a.exact_coordinate::geometry)", alias: nameof(DeviceAuditDetailDto.Longitude))},
        {Column("a.created_at",         alias: nameof(DeviceAuditDetailDto.CreatedAt))},
        {Column("a.created_by",         alias: nameof(DeviceAuditDetailDto.CreatedBy))},
        {Column("ua.full_name",         alias: nameof(DeviceAuditDetailDto.CreatedByName))},
        {Column("ua.role",              alias: nameof(DeviceAuditDetailDto.CreatedByRole))}
        """;

    private static string DeviceAuditDependencyColumns => $"""
        {Column("d.audit_id",           alias: nameof(DeviceAuditDependencyRowDto.AuditId))},
        {Column("dep.id",               alias: nameof(DeviceAuditDetailDto.Id))},
        {Column("dep.task_id",          alias: nameof(DeviceAuditDetailDto.TaskId))},
        {Column("dep.audit_area_id",    alias: nameof(DeviceAuditDetailDto.AuditAreaId))},
        {Column("dep.device_category",  alias: nameof(DeviceAuditDetailDto.DeviceCategory))},
        {Column("dep.device_name",      alias: nameof(DeviceAuditDetailDto.DeviceName))},
        {Column("dep.audit_details",    alias: nameof(DeviceAuditDetailDto.AuditDetails))},
        {Column("ST_Y(dep.exact_coordinate::geometry)", alias: nameof(DeviceAuditDetailDto.Latitude))},
        {Column("ST_X(dep.exact_coordinate::geometry)", alias: nameof(DeviceAuditDetailDto.Longitude))},
        {Column("dep.created_at",       alias: nameof(DeviceAuditDetailDto.CreatedAt))},
        {Column("dep.created_by",       alias: nameof(DeviceAuditDetailDto.CreatedBy))},
        {Column("ua.full_name",         alias: nameof(DeviceAuditDetailDto.CreatedByName))},
        {Column("ua.role",              alias: nameof(DeviceAuditDetailDto.CreatedByRole))}
        """;

    public async Task<DeviceAuditDetailDto?> GetDeviceAuditByIdAsync(Guid deviceAuditId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder auditSql = connection.SqlBuilder($"""
            SELECT
                {DeviceAuditDetailColumns:raw}
            FROM {Table("isp_acquisition_device_audit", alias: "a"):raw}
            LEFT JOIN {Table("user_account", alias: "ua"):raw}
                ON {Column("a.created_by"):raw} = {Column("ua.id"):raw}
            LEFT JOIN {Table("isp_acquisition_area", alias: "aa"):raw}
                ON {Column("aa.id"):raw} = {Column("a.audit_area_id"):raw}
            LEFT JOIN {Table("isp_acquisition", alias: "isp"):raw}
                ON {Column("isp.id"):raw} = {Column("aa.isp_acquisition_id"):raw}
            WHERE {Column("a.id"):raw} = {deviceAuditId}
            LIMIT 1;
        """);

        DeviceAuditDetailDto? audit =
            await auditSql.QueryFirstOrDefaultAsync<DeviceAuditDetailDto>();

        if (audit is null)
            return null;

        SqlBuilder dependencySql = connection.SqlBuilder($"""
            SELECT
                {DeviceAuditDependencyColumns:raw}
            FROM {Table("isp_acquisition_device_dependency", alias: "d"):raw}
            JOIN {Table("isp_acquisition_device_audit", alias: "dep"):raw}
                ON {Column("d.dependency_id"):raw} = {Column("dep.id"):raw}
            LEFT JOIN {Table("user_account", alias: "ua"):raw}
                ON {Column("dep.created_by"):raw} = {Column("ua.id"):raw}
            WHERE {Column("d.audit_id"):raw} = {deviceAuditId};
        """);

        IEnumerable<DeviceAuditDependencyRowDto> dependencies =
            await dependencySql.QueryAsync<DeviceAuditDependencyRowDto, DeviceAuditDetailDto, DeviceAuditDependencyRowDto>(
                (row, dependency) =>
                {
                    row.Dependency = dependency;
                    return row;
                },
                splitOn: nameof(DeviceAuditDetailDto.Id)
            );

        foreach (DeviceAuditDependencyRowDto row in dependencies)
        {
            audit.DeviceDependencies = audit.DeviceDependencies
                .Append(row)
                .ToArray();
        }

        return audit;
    }

    public async Task<IReadOnlyList<DeviceAuditDetailDto>> GetDeviceAuditsByTaskIdAsync(Guid taskId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder auditSql = connection.SqlBuilder($"""
            SELECT
                {DeviceAuditDetailColumns:raw}
            FROM {Table("isp_acquisition_device_audit", alias: "a"):raw}
            LEFT JOIN {Table("user_account", alias: "ua"):raw} ON {Column("a.created_by"):raw} = {Column("ua.id"):raw}
            LEFT JOIN {Table("isp_acquisition_area", alias: "aa"):raw} ON {Column("aa.id"):raw} = {Column("a.audit_area_id"):raw}
            LEFT JOIN {Table("isp_acquisition", alias: "isp"):raw} ON {Column("isp.id"):raw} = {Column("aa.isp_acquisition_id"):raw}
            WHERE {Column("a.task_id"):raw} = {taskId}
            ORDER BY {Column("a.created_at"):raw} DESC;
            """);

        List<DeviceAuditDetailDto> audits =
            (await auditSql.QueryAsync<DeviceAuditDetailDto>()).ToList();

        SqlBuilder dependencySql = connection.SqlBuilder($"""
            SELECT
                {DeviceAuditDependencyColumns:raw}
            FROM {Table("isp_acquisition_device_dependency", alias: "d"):raw}
            JOIN {Table("isp_acquisition_device_audit", alias: "dep"):raw}
                ON {Column("d.dependency_id"):raw} = {Column("dep.id"):raw}
            LEFT JOIN {Table("user_account", alias: "ua"):raw}
                ON {Column("dep.created_by"):raw} = {Column("ua.id"):raw}
            WHERE {Column("dep.task_id"):raw} = {taskId};
            """);

        IEnumerable<DeviceAuditDependencyRowDto> dependencies =
            await dependencySql.QueryAsync<DeviceAuditDependencyRowDto, DeviceAuditDetailDto, DeviceAuditDependencyRowDto>(
                (row, dependency) =>
                {
                    row.Dependency = dependency;
                    return row;
                },
                splitOn: nameof(DeviceAuditDetailDto.Id)
            );

        Dictionary<Guid, DeviceAuditDetailDto> lookup = audits.ToDictionary(x => x.Id);

        foreach (DeviceAuditDependencyRowDto row in dependencies)
        {
            if (lookup.TryGetValue(row.AuditId, out DeviceAuditDetailDto? audit))
            {
                audit.DeviceDependencies =
                    audit.DeviceDependencies.Append(row).ToArray();
            }
        }

        return audits.AsList();
    }

    public async Task<PagedResult<DeviceAuditDetailDto>> GetDeviceAuditsAsync(
        DeviceAuditFilter filter,
        int offset,
        int limit)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        FormattableString whereClause = ApplyFilter(filter);

        SqlBuilder auditSql = connection.SqlBuilder($"""
            SELECT
                {DeviceAuditDetailColumns:raw}
            FROM {Table("isp_acquisition_device_audit", alias: "a"):raw}
            LEFT JOIN {Table("user_account", alias: "ua"):raw}
                ON {Column("a.created_by"):raw} = {Column("ua.id"):raw}
            LEFT JOIN {Table("isp_acquisition_area", alias: "aa"):raw}
                ON {Column("aa.id"):raw} = {Column("a.audit_area_id"):raw}
            LEFT JOIN {Table("isp_acquisition", alias: "isp"):raw}
                ON {Column("isp.id"):raw} = {Column("aa.isp_acquisition_id"):raw}
            WHERE {whereClause}
            ORDER BY {Column("a.created_at"):raw} DESC
            LIMIT {limit} OFFSET {offset};
        """);

        SqlBuilder countSql = connection.SqlBuilder($"""
            SELECT COUNT(*)
            FROM {Table("isp_acquisition_device_audit", alias: "a"):raw}
            LEFT JOIN {Table("isp_acquisition_area", alias: "aa"):raw}
                ON {Column("aa.id"):raw} = {Column("a.audit_area_id"):raw}
            LEFT JOIN {Table("isp_acquisition", alias: "isp"):raw}
                ON {Column("isp.id"):raw} = {Column("aa.isp_acquisition_id"):raw}
            WHERE {whereClause};
        """);

        List<DeviceAuditDetailDto> audits =
            (await auditSql.QueryAsync<DeviceAuditDetailDto>())
            .ToList();

        int totalCount = await countSql.ExecuteScalarAsync<int>();

        if (audits.Count == 0)
        {
            return new PagedResult<DeviceAuditDetailDto>
            {
                Items = audits,
                TotalCount = totalCount
            };
        }

        Guid[] auditIds = audits.Select(x => x.Id).ToArray();

        SqlBuilder dependencySql = connection.SqlBuilder($"""
            SELECT
                {DeviceAuditDependencyColumns:raw}
            FROM {Table("isp_acquisition_device_dependency", alias: "d"):raw}
            JOIN {Table("isp_acquisition_device_audit", alias: "dep"):raw}
                ON {Column("d.dependency_id"):raw} = {Column("dep.id"):raw}
            LEFT JOIN {Table("user_account", alias: "ua"):raw}
                ON {Column("dep.created_by"):raw} = {Column("ua.id"):raw}
            WHERE {Column("d.audit_id"):raw} = ANY({auditIds});
        """);

        IEnumerable<DeviceAuditDependencyRowDto> dependencies =
            await dependencySql.QueryAsync<DeviceAuditDependencyRowDto, DeviceAuditDetailDto, DeviceAuditDependencyRowDto>(
                (row, dependency) =>
                {
                    row.Dependency = dependency;
                    return row;
                },
                splitOn: nameof(DeviceAuditDetailDto.Id)
            );

        Dictionary<Guid, DeviceAuditDetailDto> lookup =
            audits.ToDictionary(x => x.Id);

        foreach (DeviceAuditDependencyRowDto row in dependencies)
        {
            if (lookup.TryGetValue(row.AuditId, out DeviceAuditDetailDto? audit))
            {
                audit.DeviceDependencies = audit.DeviceDependencies
                    .Append(row)
                    .ToArray();
            }
        }

        return new PagedResult<DeviceAuditDetailDto>
        {
            Items = audits,
            TotalCount = totalCount
        };

        static FormattableString ApplyFilter(DeviceAuditFilter filter)
        {
            List<FormattableString> conditions = [];

            if (filter.RfidFilter)
            {
                conditions.Add($"""
                    (
                        {Column("a.device_category"):raw} IN ('odp','odc')
                        AND
                        (
                            ({Column("a.audit_details"):raw} IS NULL)
                            OR ({Column("a.audit_details"):raw}->'additional_info'->>'rfid_number') IS NULL
                            OR TRIM({Column("a.audit_details"):raw}->'additional_info'->>'rfid_number') = ''
                        )
                    )
                """);
            }

            if (filter.CreatedAt.HasValue)
            {
                conditions.Add($"""
                    DATE({Column("a.created_at"):raw}) = {filter.CreatedAt.Value.Date}
                """);
            }

            if (!string.IsNullOrWhiteSpace(filter.AreaName))
            {
                string wildcard = $"%{filter.AreaName}%";

                conditions.Add($"""
                    {Column("aa.name"):raw} ILIKE {wildcard}
                """);
            }

            if (!string.IsNullOrWhiteSpace(filter.IspName))
            {
                string wildcard = $"%{filter.IspName}%";

                conditions.Add($"""
                    {Column("isp.isp_name"):raw} ILIKE {wildcard}
                """);
            }

            if (conditions.Count == 0)
                return $"1=1";

            return conditions.AsWhereClauses("AND");
        }
    }

    public async Task<int> UpdateIspAcquisitionInfoAsync(IspAcquisition ispAcquisition)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.isp_acquisition
            SET
                isp_name = {ispAcquisition.IspName},
                contact_name = {ispAcquisition.ContactName},
                contact_phone = {ispAcquisition.ContactPhone},
                contact_email = {ispAcquisition.ContactEmail},
                contact_address = {ispAcquisition.ContactAddress},
                is_active = {ispAcquisition.IsActive}
            WHERE id = {ispAcquisition.Id}
        """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> UpdateIspAcquisitionAreaInfoAsync(IspAcquisitionArea area)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.isp_acquisition_area
            SET
                name = {area.Name},
                address = {area.Address},
                exact_coordinate = {area.ExactCoordinate}
            WHERE id = {area.Id}
        """);

        return await sql.ExecuteAsync();
    }
}