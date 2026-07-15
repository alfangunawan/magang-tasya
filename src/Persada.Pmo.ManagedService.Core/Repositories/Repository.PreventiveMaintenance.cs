using System.Runtime.CompilerServices;
using System.Text.Json;
using Dapper;
using DapperQueryBuilder;
using InterpolatedSql.Dapper.SqlBuilders;
using Microsoft.Extensions.Logging;
using Npgsql;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Filters;

namespace Persada.Pmo.ManagedService.Core.Repositories;

public sealed partial class Repository
{
    public async Task<int> AddPmChecklistAsync(PmChecklist checklist)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            INSERT INTO pmo_ms.pm_checklist (
                scope_section,
                step,
                maintenance_scopes,
                maintenance_cycle,
                report_type_1,
                report_type_2,
                report_type_3,
                step_reference_id,
                additional_info
            )
            VALUES (
                {checklist.ScopeSection},
                {checklist.Step},
                {checklist.MaintenanceScopes},
                {checklist.MaintenanceCycle},
                {checklist.ReportType1},
                {checklist.ReportType2},
                {checklist.ReportType3},
                {checklist.StepReferenceId},
                {checklist.AdditionalInfo}
            )
            """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> AddBulkPmChecklistAsync(IEnumerable<PmChecklist> checklists)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            int affectedRows = 0;

            foreach (PmChecklist checklist in checklists)
            {
                SqlBuilder sql = connection.SqlBuilder($"""
                    INSERT INTO pmo_ms.pm_checklist (
                        scope_section,
                        step,
                        maintenance_scopes,
                        maintenance_cycle,
                        report_type_1,
                        report_type_2,
                        report_type_3,
                        step_reference_id,
                        additional_info
                    )
                    VALUES (
                        {checklist.ScopeSection},
                        {checklist.Step},
                        {checklist.MaintenanceScopes},
                        {checklist.MaintenanceCycle},
                        {checklist.ReportType1},
                        {checklist.ReportType2},
                        {checklist.ReportType3},
                        {checklist.StepReferenceId},
                        {checklist.AdditionalInfo},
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

    public async Task<int> EditPmChecklistAsync(PmChecklist checklist)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.pm_checklist
            SET
                scope_section = {checklist.ScopeSection},
                step = {checklist.Step},
                maintenance_scopes = {checklist.MaintenanceScopes},
                maintenance_cycle = {checklist.MaintenanceCycle},
                report_type_1 = {checklist.ReportType1},
                report_type_2 = {checklist.ReportType2},
                report_type_3 = {checklist.ReportType3},
                display_order = {checklist.DisplayOrder},
                is_deleted = {checklist.IsDeleted},
                step_reference_id = {checklist.StepReferenceId},
                additional_info = {checklist.AdditionalInfo}
            WHERE id = {checklist.Id} 
            """);

        return await sql.ExecuteAsync();
    }

    public async Task<IReadOnlyList<PmChecklistDto>> GetPmChecklistAsync(PmChecklistFilter filter)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        FormattableString whereClause = ApplyFilter(filter);

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                pmc.id                  AS {nameof(PmChecklistDto.Id):raw},
                pmc.scope_section       AS {nameof(PmChecklistDto.ScopeSection):raw},
                pmc.step                AS {nameof(PmChecklistDto.Step):raw},
                ref.step                AS {nameof(PmChecklistDto.StepReferenceName):raw},
                pmc.maintenance_cycle   AS {nameof(PmChecklistDto.MaintenanceCycle):raw},
                pmc.maintenance_scopes  AS {nameof(PmChecklistDto.MaintenanceScopes):raw},
                pmc.report_type_1       AS {nameof(PmChecklistDto.ReportType1):raw},
                pmc.report_type_2       AS {nameof(PmChecklistDto.ReportType2):raw},
                pmc.report_type_3       AS {nameof(PmChecklistDto.ReportType3):raw},
                pmc.display_order       AS {nameof(PmChecklistDto.DisplayOrder):raw},
                pmc.is_deleted          AS {nameof(PmChecklistDto.IsDeleted):raw},
                pmc.step_reference_id   AS {nameof(PmChecklistDto.StepReferenceId):raw},
                pmc.additional_info     AS {nameof(PmChecklistDto.AdditionalInfo):raw}
            FROM pmo_ms.pm_checklist pmc
            LEFT JOIN pmo_ms.pm_checklist ref
                ON ref.id = pmc.step_reference_id
            WHERE {whereClause}
            ORDER BY pmc.scope_section, pmc.display_order ASC
            """);

        IEnumerable<PmChecklistDto> result = await sql.QueryAsync<PmChecklistDto>();

        return result.AsList();

        FormattableString ApplyFilter(PmChecklistFilter filter)
        {
            List<FormattableString> conditions = new();

            if (filter.ScopeSection.IsNotEmptyString())
            {
                string wildcard = $"%{filter.ScopeSection}%";

                conditions.Add($"""
                    pmc.scope_section ILIKE {wildcard}
                """);
            }

            if (filter.MaintenanceCycle.HasValue)
            {
                conditions.Add($"""
                    pmc.maintenance_cycle = {filter.MaintenanceCycle}
                """);
            }

            if (filter.StepName.IsNotEmptyString())
            {
                string wildcard = $"%{filter.StepName}%";

                conditions.Add($"""
                    pmc.step ILIKE {wildcard}
                """);
            }

            if (filter.MaintenanceScope.IsNotEmptyString())
            {
                conditions.Add($"""
                    {filter.MaintenanceScope} = ANY(pmc.maintenance_scopes)
                """);
            }

            if (filter.DisplayOrder.HasValue)
            {
                conditions.Add($"""
                    pmc.display_order = {filter.DisplayOrder}
                """);
            }

            if (filter.StepReferenceName.IsNotEmptyString())
            {
                string wildcard = $"%{filter.StepReferenceName}%";

                conditions.Add($"""
                    ref.step ILIKE {wildcard}
                """);
            }

            if (filter.ReportTypes is { Length: > 0 })
            {
                foreach (string reportType in filter.ReportTypes)
                {
                    conditions.Add($"""
                        (
                            pmc.report_type_1 = {reportType}
                            OR pmc.report_type_2 = {reportType}
                            OR pmc.report_type_3 = {reportType}
                        )
                    """);
                }
            }

            switch (filter.IsDeleted)
            {
                case IsDeletedOption.Active:
                    conditions.Add($"pmc.is_deleted = FALSE");
                    break;

                case IsDeletedOption.Deleted:
                    conditions.Add($"pmc.is_deleted = TRUE");
                    break;
            }

            if (conditions.Count == 0)
                return $"1=1";

            return conditions.AsWhereClauses("AND");
        }
    }

    public async Task<IReadOnlyList<string>> GetPmChecklistScopeSectionsAsync()
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT DISTINCT scope_section
            FROM pmo_ms.pm_checklist
            ORDER BY scope_section ASC  
            """);

        IEnumerable<string> result = await sql.QueryAsync<string>();

        return result.AsList();
    }

    public async Task<int> AddPreventiveMaintenanceAsync(PreventiveMaintenance maintenance,
        bool isDrafting = false)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            INSERT INTO pmo_ms.preventive_maintenance (
                task_id,
                site_id,
                maintenance_details,
                scope_section,
                created_by,
                approval_status,
                checklist_snapshot
            )
            VALUES (
                {maintenance.TaskId},
                {maintenance.SiteId},
                {maintenance.MaintenanceDetails},
                {maintenance.ScopeSection},
                {maintenance.CreatedBy},
                {GetApprovalStatus(isDrafting)},
                {maintenance.ChecklistSnapshot}
            )
            """);

        return await sql.ExecuteAsync();

        static string GetApprovalStatus(bool isDrafting)
            => isDrafting ? "drafting" : "pending";
    }

    public async Task<int> UpdateMaintenanceDetailsAsync(Guid pmId, JsonElement maintenanceDetails)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.preventive_maintenance
            SET
                maintenance_details = {maintenanceDetails}::jsonb,
                approval_status = 'pending'
            WHERE id = {pmId};
            """);

        return await sql.ExecuteAsync();
    }

    public async Task<IReadOnlyList<PmSectionDto>> GetPreventiveMaintenanceByTaskIdAsync(Guid taskId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                pm.id                   AS {nameof(PmSectionDto.Id):raw},
                pm.task_id              AS {nameof(PmSectionDto.TaskId):raw},
                pm.site_id              AS {nameof(PmSectionDto.SiteId):raw},
                pm.checklist_snapshot   AS {nameof(PmSectionDto.ChecklistSnapshot):raw},
                pm.maintenance_details  AS {nameof(PmSectionDto.MaintenanceDetails):raw},
                pm.scope_section        AS {nameof(PmSectionDto.ScopeSection):raw},
                pm.created_at           AS {nameof(PmSectionDto.CreatedAt):raw},
                pm.created_by           AS {nameof(PmSectionDto.CreatedBy):raw},
                ua.full_name            AS {nameof(PmSectionDto.CreatedByFullName):raw},
                ua.role                 AS {nameof(PmSectionDto.CreatedByRole):raw},
                ua.phone_number         AS {nameof(PmSectionDto.CreatedByPhoneNumber):raw},
                pm.approval_status      AS {nameof(PmSectionDto.ApprovalStatus):raw},
                pm.approval_remark      AS {nameof(PmSectionDto.ApprovalRemark):raw},
                pm.reviewed_at          AS {nameof(PmSectionDto.ReviewedAt):raw}
            FROM pmo_ms.preventive_maintenance pm
            JOIN pmo_ms.user_account ua
                ON pm.created_by = ua.id
            WHERE pm.task_id = {taskId}
            ORDER BY pm.created_at DESC
            """);

        IEnumerable<PmSectionDto> result = await sql.QueryAsync<PmSectionDto>();

        return result.ToList();
    }

    public async Task<int> ReviewPreventiveMaintenanceAsync(Guid pmId, bool isApproved, string remark)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.preventive_maintenance
            SET
                approval_status = {GetApprovalStatus(isApproved)},
                approval_remark = {remark},
                reviewed_at = NOW()
            WHERE id = {pmId}
            """);

        return await sql.ExecuteAsync();

        static string GetApprovalStatus(bool isApproved)
            => isApproved ? "approved" : "rejected";
    }

    public async Task<int> UpdatePmChecklistDisplayOrderAsync(
        IEnumerable<PmChecklistDisplayOrderDto> pmChecklists)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            int affectedRows = 0;

            foreach (PmChecklistDisplayOrderDto item in pmChecklists)
            {
                SqlBuilder sql = connection.SqlBuilder($"""
                    UPDATE pmo_ms.pm_checklist
                    SET
                        display_order = {item.DisplayOrder}
                    WHERE id = {item.Id}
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
}