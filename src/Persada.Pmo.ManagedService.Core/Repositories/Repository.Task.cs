using Dapper;
using DapperQueryBuilder;
using InterpolatedSql.Dapper.SqlBuilders;
using Npgsql;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Filters;

namespace Persada.Pmo.ManagedService.Core.Repositories;

public sealed partial class Repository
{
    public async Task<int> AddPmTaskAsync(PolymorphicTask task)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            INSERT INTO pmo_ms.task (
                task_type,
                site_id,
                title,
                description,
                priority,
                status,
                due_date,
                special_instructions,
                assigned_by,
                assigned_to,
                delegated_spv_to
            )
            VALUES (
                {task.TaskType},
                {task.SiteId},
                {task.Title},
                {task.Description},
                {task.Priority},
                {task.Status},
                {task.DueDate},
                {task.SpecialInstructions},
                {task.AssignedBy},
                {task.AssignedTo},
                {task.DelegatedSpvTo}
            )
            """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> AddAuditTaskAsync(PolymorphicTask task)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            INSERT INTO pmo_ms.task (
                task_type,
                isp_acquisition_area_id,
                title,
                description,
                priority,
                status,
                due_date,
                special_instructions,
                assigned_by,
                assigned_to
            )
            VALUES (
                {task.TaskType},
                {task.IspAcquisitionAreaId},
                {task.Title},
                {task.Description},
                {task.Priority},
                {task.Status},
                {task.DueDate},
                {task.SpecialInstructions},
                {task.AssignedBy},
                {task.AssignedTo}
            )
            """);

        return await sql.ExecuteAsync();
    }

    private static string TaskColumn => $"""
        id                  AS {nameof(PolymorphicTask.Id)},
        task_type           AS {nameof(PolymorphicTask.TaskType)},
        site_id             AS {nameof(PolymorphicTask.SiteId)},
        isp_acquisition_area_id AS {nameof(PolymorphicTask.IspAcquisitionAreaId)},
        title               AS {nameof(PolymorphicTask.Title)},
        description         AS {nameof(PolymorphicTask.Description)},
        priority            AS {nameof(PolymorphicTask.Priority)},
        status              AS {nameof(PolymorphicTask.Status)},
        due_date            AS {nameof(PolymorphicTask.DueDate)},
        special_instructions AS {nameof(PolymorphicTask.SpecialInstructions)},
        started_at          AS {nameof(PolymorphicTask.StartedAt)},
        completed_at        AS {nameof(PolymorphicTask.CompletedAt)},
        created_at          AS {nameof(PolymorphicTask.CreatedAt)},
        updated_at          AS {nameof(PolymorphicTask.UpdatedAt)},
        assigned_by         AS {nameof(PolymorphicTask.AssignedBy)},
        assigned_to         AS {nameof(PolymorphicTask.AssignedTo)},
        delegated_spv_to    AS {nameof(PolymorphicTask.DelegatedSpvTo)}
        """;

    public async Task<IReadOnlyList<TaskDetailDto>> GetAssignedTasksAsync(
        Guid assignedTo,
        string? taskStatus = null)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {TaskDetailColumns:raw}
            FROM pmo_ms.task t
            LEFT JOIN pmo_ms.site s
                ON s.id = t.site_id
            LEFT JOIN pmo_ms.cluster c
                ON c.id = s.cluster_id
            LEFT JOIN pmo_ms.isp_acquisition_area aa
                ON aa.id = t.isp_acquisition_area_id
            LEFT JOIN pmo_ms.isp_acquisition isp
                ON isp.id = aa.isp_acquisition_id
            LEFT JOIN pmo_ms.user_account ab
                ON ab.id = t.assigned_by
            WHERE {assignedTo} = ANY(t.assigned_to)
            """);

        if (taskStatus.IsNotEmptyString())
            sql.Append($"""
                AND t.status = {taskStatus}
            """);

        IEnumerable<TaskDetailDto> result = await sql.QueryAsync<TaskDetailDto>();

        return result.ToList();
    }

    public async Task<IReadOnlyList<TaskDetailDto>> GetDelegatedSpvTasksAsync(
        Guid delegatedSpvTo,
        string? taskStatus = null)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {TaskDetailColumns:raw}
            FROM pmo_ms.task t
            LEFT JOIN pmo_ms.site s
                ON s.id = t.site_id
            LEFT JOIN pmo_ms.cluster c
                ON c.id = s.cluster_id
            LEFT JOIN pmo_ms.isp_acquisition_area aa
                ON aa.id = t.isp_acquisition_area_id
            LEFT JOIN pmo_ms.isp_acquisition isp
                ON isp.id = aa.isp_acquisition_id
            LEFT JOIN pmo_ms.user_account ab
                ON ab.id = t.assigned_by
            WHERE {delegatedSpvTo} = ANY(delegated_spv_to)
            """);

        if (taskStatus.IsNotEmptyString())
            sql.Append($"""
                AND t.status = {taskStatus}
            """);

        IEnumerable<TaskDetailDto> result = await sql.QueryAsync<TaskDetailDto>();

        return result.ToList();
    }

    public async Task<PolymorphicTask?> GetTaskByIdAsync(Guid taskId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {TaskColumn:raw}
            FROM pmo_ms.task
            WHERE id = {taskId}
            """);

        return await sql.QuerySingleOrDefaultAsync<PolymorphicTask>();
    }

    public async Task<int> TakeTaskAsync(Guid taskId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.task
            SET
                status = 'in_progress',
                started_at = NOW(),
                updated_at = NOW()
            WHERE id = {taskId}
            AND status = 'pending';
            """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> CompleteTaskAsync(Guid taskId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.task
            SET
                status = 'completed',
                completed_at = COALESCE(completed_at, NOW()),
                updated_at = NOW()
            WHERE id = {taskId}
            AND status = 'in_progress'
            """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> ReopenTaskAsync(Guid taskId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.task
            SET
                status = 'in_progress',
                updated_at = NOW()
            WHERE id = {taskId}
            AND status IN ('completed', 'cancelled')
            """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> AppendDelegatedSpvToAsync(Guid taskId, Guid spvId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.task
            SET delegated_spv_to = array_append(delegated_spv_to, {spvId}::uuid)
            WHERE id = {taskId}
            AND NOT delegated_spv_to @> ARRAY[{spvId}::uuid];
            """);

        return await sql.ExecuteAsync();
    }

    private static string TaskDetailColumns => $"""
        t.id                AS {nameof(TaskDetailDto.Id)},
        t.task_type         AS {nameof(TaskDetailDto.TaskType)},
        t.site_id           AS {nameof(TaskDetailDto.SiteId)},
        t.isp_acquisition_area_id AS {nameof(TaskDetailDto.IspAcquisitionAreaId)},

        t.title             AS {nameof(TaskDetailDto.Title)},
        t.description       AS {nameof(TaskDetailDto.Description)},
        t.priority          AS {nameof(TaskDetailDto.Priority)},
        t.status            AS {nameof(TaskDetailDto.Status)},
        t.due_date          AS {nameof(TaskDetailDto.DueDate)},
        t.special_instructions AS {nameof(TaskDetailDto.SpecialInstructions)},

        t.started_at        AS {nameof(TaskDetailDto.StartedAt)},
        t.completed_at      AS {nameof(TaskDetailDto.CompletedAt)},
        t.created_at        AS {nameof(TaskDetailDto.CreatedAt)},
        t.updated_at        AS {nameof(TaskDetailDto.UpdatedAt)},

        t.assigned_by       AS {nameof(TaskDetailDto.AssignedBy)},
        ab.full_name        AS {nameof(TaskDetailDto.AssignedByFullName)},

        t.assigned_to       AS {nameof(TaskDetailDto.AssignedTo)},
        t.delegated_spv_to  AS {nameof(TaskDetailDto.DelegatedSpvTo)},

        s.name              AS {nameof(TaskDetailDto.SiteName)},
        s.site_category     AS {nameof(TaskDetailDto.SiteCategory)},
        s.site_type         AS {nameof(TaskDetailDto.SiteType)},
        c.name              AS {nameof(TaskDetailDto.ClusterName)},
        c.region            AS {nameof(TaskDetailDto.Region)},

        isp.isp_name        AS {nameof(TaskDetailDto.IspName)},
        aa.name             AS {nameof(TaskDetailDto.IspAcquisitionAreaName)},

        COALESCE(
            ST_Y(s.exact_coordinate::geometry),
            ST_Y(aa.exact_coordinate::geometry)
        ) AS {nameof(TaskDetailDto.Latitude)},

        COALESCE(
            ST_X(s.exact_coordinate::geometry),
            ST_X(aa.exact_coordinate::geometry)
        ) AS {nameof(TaskDetailDto.Longitude)}
        """;

    public async Task<TaskDetailDto?> GetTaskDetailByIdAsync(Guid taskId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {TaskDetailColumns:raw}
            FROM pmo_ms.task t
            LEFT JOIN pmo_ms.site s
                ON s.id = t.site_id
            LEFT JOIN pmo_ms.cluster c
                ON c.id = s.cluster_id
            LEFT JOIN pmo_ms.isp_acquisition_area aa
                ON aa.id = t.isp_acquisition_area_id
            LEFT JOIN pmo_ms.isp_acquisition isp
                ON isp.id = aa.isp_acquisition_id
            LEFT JOIN pmo_ms.user_account ab
                ON ab.id = t.assigned_by
            WHERE t.id = {taskId}
            """);

        return await sql.QuerySingleOrDefaultAsync<TaskDetailDto>();
    }

    public async Task<PagedResult<TaskDetailDto>> GetTaskDetailsAsync(
        TaskFilter filter,
        int offset,
        int limit)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        string baseJoinSql = $"""
            FROM pmo_ms.task t
            LEFT JOIN pmo_ms.site s
                ON s.id = t.site_id
            LEFT JOIN pmo_ms.cluster c
                ON c.id = s.cluster_id
            LEFT JOIN pmo_ms.isp_acquisition_area aa
                ON aa.id = t.isp_acquisition_area_id
            LEFT JOIN pmo_ms.isp_acquisition isp
                ON isp.id = aa.isp_acquisition_id
            LEFT JOIN pmo_ms.user_account ab
                ON ab.id = t.assigned_by
            """;

        FormattableString whereClauses = ApplyFilter(filter);

        SqlBuilder dataSql = connection.SqlBuilder($"""
            SELECT {TaskDetailColumns:raw}
                {baseJoinSql:raw}
            WHERE {whereClauses}
            ORDER BY t.created_at DESC
            LIMIT {limit}
            OFFSET {offset}
            """);

        SqlBuilder countSql = connection.SqlBuilder($"""
            SELECT COUNT(*)
                {baseJoinSql:raw}
            WHERE {whereClauses}
            """);

        IEnumerable<TaskDetailDto> result = await dataSql.QueryAsync<TaskDetailDto>();
        int totalCount = await countSql.ExecuteScalarAsync<int>();

        return new PagedResult<TaskDetailDto>
        {
            Items = result.ToList(),
            TotalCount = totalCount
        };

        static FormattableString ApplyFilter(TaskFilter filter)
        {
            List<FormattableString> conditions = new List<FormattableString>();

            if (filter.TaskTypes.Length > 0)
            {
                conditions.Add($"""
                    t.task_type = ANY({filter.TaskTypes})
                """);
            }

            if (filter.CreatedAtRange?.FromDate.HasValue == true &&
                filter.CreatedAtRange?.ToDate.HasValue == true)
            {
                DateTime from = filter.CreatedAtRange.FromDate.Value.Date;
                DateTime to = filter.CreatedAtRange.ToDate.Value.Date.AddDays(1).AddTicks(-1);

                conditions.Add($"""
                    t.created_at
                    BETWEEN {from} AND {to}
                """);
            }

            if (filter.IdTask is not null)
            {
                string wildcard = $"%{filter.IdTask}%";

                conditions.Add($"""
                    t.id::text ILIKE {wildcard}
                """);
            }

            if (filter.Status is not null)
            {
                string wildcard = $"%{filter.Status}%";

                conditions.Add($"""
                    t.status ILIKE {wildcard}
                """);
            }

            if (filter.Priority is not null)
            {
                string wildcard = $"%{filter.Priority}%";

                conditions.Add($"""
                    t.priority ILIKE {wildcard}
                """);
            }

            if (filter.AssignedTo is { Length: > 0 })
            {
                conditions.Add($"""
                    t.assigned_to && {filter.AssignedTo}
                """);
            }

            if (filter.DelegatedSpvTo is not null)
            {
                conditions.Add($"""
                    {filter.DelegatedSpvTo} = ANY(t.delegated_spv_to)
                """);
            }

            if (filter.SiteId is not null)
            {
                string wildcard = $"%{filter.SiteId}%";

                conditions.Add($"""
                    s.id ILIKE {wildcard}
                """);
            }

            if (filter.SiteName is not null)
            {
                string wildcard = $"%{filter.SiteName}%";

                conditions.Add($"""
                    s.name ILIKE {wildcard}
                """);
            }

            if (filter.IspName is not null)
            {
                string wildcard = $"%{filter.IspName}%";

                conditions.Add($"""
                    isp.isp_name ILIKE {wildcard}
                """);
            }

            if (filter.AuditAreaIds is { Length: > 0 })
            {
                conditions.Add($"""
                    aa.id = ANY({filter.AuditAreaIds})
                """);
            }

            if (filter.AuditArea is not null)
            {
                string wildcard = $"%{filter.AuditArea}%";

                conditions.Add($"""
                    aa.name ILIKE {wildcard}
                """);
            }

            if (conditions.Count == 0)
                return $"1=1";

            return conditions.AsWhereClauses("AND");
        }
    }
}