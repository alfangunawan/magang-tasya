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
    public async Task<int> AddLastMileAuditAsync(LastMile lastMileAudit)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            INSERT INTO {Table("last_mile"):raw} (
                {Column("task_id"):raw},
                {Column("device_audit_id"):raw},
                {Column("isp_subscription"):raw},
                {Column("homepass_name"):raw},
                {Column("homepass_phone_number"):raw},
                {Column("homepass_coordinate"):raw},
                {Column("homepass_address"):raw},
                {Column("homepass_number"):raw},
                {Column("homepass_detail"):raw},
                {Column("remark"):raw},
                {Column("created_by"):raw}
            )
            VALUES (
                {lastMileAudit.TaskId},
                {lastMileAudit.DeviceAuditId},
                {lastMileAudit.IspSubscription},
                {lastMileAudit.HomePassName},
                {lastMileAudit.HomePassPhoneNumber},
                {lastMileAudit.HomePassCoordinate},
                {lastMileAudit.HomePassAddress},
                {lastMileAudit.HomePassNumber},
                {lastMileAudit.HomePassDetail},
                {lastMileAudit.Remark},
                {lastMileAudit.CreatedBy}
            )
            """);

        return await sql.ExecuteAsync();
    }

    public async Task<IReadOnlyList<LastMilePreviewDto>> GetLastMilePreviewsAsync(LastMileFilter filter)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        FormattableString appliedFilter = ApplyFilter(filter);

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {Column("id",               alias: nameof(LastMilePreviewDto.Id)):raw},
                {Column("homepass_name",  alias: nameof(LastMilePreviewDto.HomePassName)):raw},
                {Column("homepass_address",     alias: nameof(LastMilePreviewDto.HomePassAddress)):raw},
                {Column("ST_Y(homepass_coordinate::geometry)", alias: nameof(LastMilePreviewDto.Latitude)):raw},
                {Column("ST_X(homepass_coordinate::geometry)", alias: nameof(LastMilePreviewDto.Longitude)):raw}
            FROM {Table("last_mile"):raw}
            WHERE {appliedFilter}
            ORDER BY {Column("created_at"):raw} DESC
            """);

        IEnumerable<LastMilePreviewDto> result = await sql.QueryAsync<LastMilePreviewDto>();

        return result.ToList();

        static FormattableString ApplyFilter(LastMileFilter filter)
        {
            List<FormattableString> conditions = new List<FormattableString>();

            // mandatory filter by task_id
            conditions.Add($"""
                {Column("task_id"):raw} = {filter.TaskId}
            """);

            if (filter.DeviceAuditId.HasValue)
            {
                conditions.Add($"""
                    {Column("device_audit_id"):raw} = {filter.DeviceAuditId}
                """);
            }

            if (conditions.Count == 0)
                return $"1=1";

            return conditions.AsWhereClauses("AND");
        }
    }

    public async Task<LastMileDetailDto> GetLastMileDetailByIdAsync(Guid lastMileId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {Column("lm.id",                    alias: nameof(LastMileDetailDto.Id)):raw},
                {Column("lm.isp_subscription",      alias: nameof(LastMileDetailDto.IspSubscription)):raw},
                {Column("lm.homepass_name",         alias: nameof(LastMileDetailDto.HomePassName)):raw},
                {Column("lm.homepass_phone_number", alias: nameof(LastMileDetailDto.HomePassPhoneNumber)):raw},
                {Column("ST_Y(lm.homepass_coordinate::geometry)", alias: nameof(LastMileDetailDto.HomePassLatitude)):raw},
                {Column("ST_X(lm.homepass_coordinate::geometry)", alias: nameof(LastMileDetailDto.HomePassLongitude)):raw},
                {Column("lm.homepass_address",      alias: nameof(LastMileDetailDto.HomePassAddress)):raw},
                {Column("lm.homepass_number",       alias: nameof(LastMileDetailDto.HomePassNumber)):raw},
                {Column("lm.homepass_detail",       alias: nameof(LastMileDetailDto.HomePassDetail)):raw},
                {Column("lm.remark",                alias: nameof(LastMileDetailDto.Remark)):raw},
                {Column("lm.created_at",            alias: nameof(LastMileDetailDto.CreatedAt)):raw},
                {Column("ua.full_name",             alias: nameof(LastMileDetailDto.CreatedByName)):raw},
                {Column("da.id",                    alias: nameof(LastMileDetailDto.DeviceAuditId)):raw},
                {Column("da.device_category",       alias: nameof(LastMileDetailDto.DeviceCategory)):raw},
                {Column("da.device_name",           alias: nameof(LastMileDetailDto.DeviceName)):raw},
                {Column("ST_Y(da.exact_coordinate::geometry)", alias: nameof(LastMileDetailDto.DeviceLatitude)):raw},
                {Column("ST_X(da.exact_coordinate::geometry)", alias: nameof(LastMileDetailDto.DeviceLongitude)):raw},
                {Column("ia.isp_name",              alias: nameof(LastMileDetailDto.IspName)):raw},
                {Column("ar.name",                  alias: nameof(LastMileDetailDto.IspAreaName)):raw},
                {Column("ST_Y(ar.exact_coordinate::geometry)", alias: nameof(LastMileDetailDto.IspAreaLatitude)):raw},
                {Column("ST_X(ar.exact_coordinate::geometry)", alias: nameof(LastMileDetailDto.IspAreaLongitude)):raw}
            FROM {Table("last_mile", alias: "lm"):raw}
            LEFT JOIN {Table("isp_acquisition_device_audit", alias: "da"):raw}
                ON {Column("lm.device_audit_id"):raw} = {Column("da.id"):raw}
            JOIN {Table("user_account", alias: "ua"):raw}
                ON {Column("lm.created_by"):raw} = {Column("ua.id"):raw}
            JOIN {Table("task", alias: "t"):raw}
                ON {Column("lm.task_id"):raw} = {Column("t.id"):raw}
            JOIN {Table("isp_acquisition_area", alias: "ar"):raw}
                ON {Column("t.isp_acquisition_area_id"):raw} = {Column("ar.id"):raw}
            JOIN {Table("isp_acquisition", alias: "ia"):raw}
                ON {Column("ar.isp_acquisition_id"):raw} = {Column("ia.id"):raw}
            WHERE {Column("lm.id"):raw} = {lastMileId}
        """);

        return await sql.QuerySingleOrDefaultAsync<LastMileDetailDto>();
    }
}