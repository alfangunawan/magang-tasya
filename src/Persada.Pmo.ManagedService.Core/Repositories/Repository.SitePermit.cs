using System.Data.SqlTypes;
using System.Text.Json;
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

public partial class Repository
{
    private static string SitePermitDetailColumn => $"""
        sp.id                       AS {nameof(SitePermitDetailDto.Id)},
        sp.applicant_id             AS {nameof(SitePermitDetailDto.ApplicantId)},
        sp.permit_number            AS {nameof(SitePermitDetailDto.PermitNumber)},
        sp.permit_category          AS {nameof(SitePermitDetailDto.PermitCategory)},
        sp.approval_line            AS {nameof(SitePermitDetailDto.ApprovalLine)},
        sp.site_id                  AS {nameof(SitePermitDetailDto.SiteId)},
        s.name                      AS {nameof(SitePermitDetailDto.SiteName)},
        sp.status                   AS {nameof(SitePermitDetailDto.Status)},
        sp.requested_at             AS {nameof(SitePermitDetailDto.RequestedAt)},
        sp.updated_at               AS {nameof(SitePermitDetailDto.UpdatedAt)},
        sp.valid_from               AS {nameof(SitePermitDetailDto.ValidFrom)},
        sp.valid_to                 AS {nameof(SitePermitDetailDto.ValidTo)},
        spa.scope                   AS {nameof(SitePermitDetailDto.Scope)},
        spa.full_name               AS {nameof(SitePermitDetailDto.FullName)},
        spa.phone_number            AS {nameof(SitePermitDetailDto.PhoneNumber)},
        spa.company_name            AS {nameof(SitePermitDetailDto.CompanyName)},
        spa.email                   AS {nameof(SitePermitDetailDto.Email)},
        spa.nik                     AS {nameof(SitePermitDetailDto.Nik)},
        spa.ktp_photo               AS {nameof(SitePermitDetailDto.KtpPhoto)},
        spa.company_id_card_photo   AS {nameof(SitePermitDetailDto.CompanyIdCardPhoto)},
        spa.purpose_visit           AS {nameof(SitePermitDetailDto.PurposeVisit)}
    """;

    public async Task<IReadOnlyList<SitePermitApprovalSchema>> GetSitePermitApprovalSchemasAsync()
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                id              AS {nameof(SitePermitApprovalSchema.Id):raw},
                permit_category AS {nameof(SitePermitApprovalSchema.PermitCategory):raw},
                approval_line   AS {nameof(SitePermitApprovalSchema.ApprovalLine):raw}
            FROM pmo_ms.site_permit_approval_schema
            ORDER BY permit_category ASC
        """);

        IEnumerable<SitePermitApprovalSchema> result = await sql.QueryAsync<SitePermitApprovalSchema>();

        return result.ToList();
    }

    public async Task<IReadOnlyList<SitePermitApprovalSchemaDetailDto>> GetSitePermitApprovalSchemaDetailsAsync()
    {
        await using NpgsqlConnection connection =
            await _dataSource.OpenConnectionAsync();

        SqlBuilder schemaSql = connection.SqlBuilder($"""
            SELECT
                id              AS {nameof(SitePermitApprovalSchemaDetailDto.Id):raw},
                permit_category AS {nameof(SitePermitApprovalSchemaDetailDto.PermitCategory):raw},
                approval_line   AS {nameof(SitePermitApprovalSchemaDetailDto.ApprovalLineId):raw}
            FROM pmo_ms.site_permit_approval_schema
            ORDER BY permit_category ASC
        """);

        List<SitePermitApprovalSchemaDetailDto> schemas =
            (await schemaSql.QueryAsync<SitePermitApprovalSchemaDetailDto>())
            .ToList();

        Guid[] userIds = schemas
            .SelectMany(x => x.ApprovalLineId)
            .Distinct()
            .ToArray();

        SqlBuilder userSql = connection.SqlBuilder($"""
            SELECT
                {UserAccountColumns:raw}
            FROM pmo_ms.user_account
            WHERE id = ANY({userIds})
        """);

        List<UserAccount> users =
            (await userSql.QueryAsync<UserAccount>())
            .ToList();

        foreach (SitePermitApprovalSchemaDetailDto schema in schemas)
        {
            schema.ApprovalLine = schema.ApprovalLineId
                .Select(id => users.First(x => x.Id == id))
                .ToArray();
        }

        return schemas;
    }

    public async Task<int> AddSitePermitApprovalSchemaAsync(SitePermitApprovalSchema approvalSchema)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();
        
        SqlBuilder sql = connection.SqlBuilder($"""
            INSERT INTO pmo_ms.site_permit_approval_schema (
                permit_category,
                approval_line
            )
            VALUES (
                {approvalSchema.PermitCategory},
                {approvalSchema.ApprovalLine}
            )
        """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> EditSitePermitApprovalSchemasAsync(SitePermitApprovalSchema approvalSchema)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.site_permit_approval_schema
                SET
                approval_line = {approvalSchema.ApprovalLine}
            WHERE id = {approvalSchema.Id}
        """);

        return await sql.ExecuteAsync();
    }

    public async Task<SitePermitApplicant> AddSitePermitApplicantAsync(
        SitePermitApplicant applicant)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            INSERT INTO pmo_ms.site_permit_applicant (
                scope,
                full_name,
                email,
                phone_number,
                nik,
                ktp_photo,
                company_name,
                company_id_card_photo,
                purpose_visit
            )
            VALUES (
                {applicant.Scope},
                {applicant.FullName},
                {applicant.Email},
                {applicant.PhoneNumber},
                {applicant.Nik},
                {applicant.KtpPhoto},
                {applicant.CompanyName},
                {applicant.CompanyIdCardPhoto},
                {applicant.PurposeVisit}
            )
            RETURNING
                id                      AS {nameof(SitePermitApplicant.Id):raw},
                scope                   AS {nameof(SitePermitApplicant.Scope):raw},
                full_name               AS {nameof(SitePermitApplicant.FullName):raw},
                email                   AS {nameof(SitePermitApplicant.Email):raw},
                phone_number            AS {nameof(SitePermitApplicant.PhoneNumber):raw},
                nik                     AS {nameof(SitePermitApplicant.Nik):raw},
                ktp_photo               AS {nameof(SitePermitApplicant.KtpPhoto):raw},
                company_name            AS {nameof(SitePermitApplicant.CompanyName):raw},
                company_id_card_photo   AS {nameof(SitePermitApplicant.CompanyIdCardPhoto):raw},
                purpose_visit           AS {nameof(SitePermitApplicant.PurposeVisit):raw}
        """);

        return await sql.QuerySingleAsync<SitePermitApplicant>();
    }

    public async Task<SitePermitDetailDto> AddSitePermitAsync(
        SitePermitApplicant applicant,
        SitePermit permit)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            // transaction-scoped advisory lock
            // prevents permit_number race condition
            SqlBuilder advisoryLock = connection.SqlBuilder($"""
                SELECT pg_advisory_xact_lock(1003);
            """);

            await advisoryLock.ExecuteAsync(transaction);

            SqlBuilder sql = connection.SqlBuilder($"""
                WITH inserted_applicant AS (
                    INSERT INTO pmo_ms.site_permit_applicant (
                        scope,
                        full_name,
                        email,
                        phone_number,
                        nik,
                        ktp_photo,
                        company_name,
                        company_id_card_photo,
                        purpose_visit
                    )
                    VALUES (
                        {applicant.Scope},
                        {applicant.FullName},
                        {applicant.Email},
                        {applicant.PhoneNumber},
                        {applicant.Nik},
                        {applicant.KtpPhoto},
                        {applicant.CompanyName},
                        {applicant.CompanyIdCardPhoto},
                        {applicant.PurposeVisit}
                    )
                    RETURNING
                        id,
                        scope,
                        full_name,
                        phone_number,
                        company_name,
                        email,
                        nik,
                        ktp_photo,
                        company_id_card_photo,
                        purpose_visit
                ),
                next_number AS (
                    SELECT
                        CONCAT(
                            'SP-',
                            TO_CHAR(CURRENT_DATE, 'YYYYMMDD'),
                            '-',
                            LPAD(
                                (
                                    COALESCE(
                                        MAX(
                                            RIGHT(permit_number, 6)::INT
                                        ),
                                        0
                                    ) + 1
                                )::TEXT,
                                6,
                                '0'
                            )
                        ) AS permit_number
                    FROM pmo_ms.site_permit
                    WHERE permit_number
                        LIKE CONCAT(
                            'SP-',
                            TO_CHAR(CURRENT_DATE, 'YYYYMMDD'),
                            '-%'
                        )
                ),
                inserted_permit AS (
                    INSERT INTO pmo_ms.site_permit (
                        applicant_id,
                        permit_number,
                        permit_category,
                        approval_line,
                        site_id,
                        status,
                        requested_at,
                        updated_at,
                        valid_from,
                        valid_to
                    )
                    SELECT
                        ia.id,
                        nn.permit_number,
                        {permit.PermitCategory},
                        {permit.ApprovalLine},
                        {permit.SiteId},
                        {permit.Status},
                        NOW(),
                        NOW(),
                        {permit.ValidFrom},
                        {permit.ValidTo}
                    FROM inserted_applicant ia
                    CROSS JOIN next_number nn
                    RETURNING
                        id,
                        applicant_id,
                        permit_number,
                        permit_category,
                        approval_line,
                        site_id,
                        status,
                        requested_at,
                        updated_at,
                        valid_from,
                        valid_to
                )
                SELECT
                    {SitePermitDetailColumn:raw}
                FROM inserted_permit sp
                INNER JOIN inserted_applicant spa
                    ON spa.id = sp.applicant_id
                JOIN pmo_ms.site s
                    ON s.id = sp.site_id
            """);

            SitePermitDetailDto created = await sql.QuerySingleAsync<SitePermitDetailDto>(transaction);

            await transaction.CommitAsync();

            return created;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<SitePermitDetailDto?> GetSitePermitDetailByIdAsync(Guid permitId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {SitePermitDetailColumn:raw}
            FROM pmo_ms.site_permit sp
            INNER JOIN pmo_ms.site_permit_applicant spa
                ON spa.id = sp.applicant_id
            JOIN pmo_ms.site s
                ON s.id = sp.site_id
            WHERE sp.id = {permitId}
        """);

        return await sql.QuerySingleOrDefaultAsync<SitePermitDetailDto>();
    }

    public async Task<IReadOnlyList<SitePermitAssessmentDto>> GetSitePermitAssessmentsAsync(Guid permitId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            WITH permit AS (
                SELECT
                    sp.id,
                    sp.permit_number,
                    unnest(sp.approval_line) AS assessor_id
                FROM pmo_ms.site_permit sp
                WHERE sp.id = {permitId}
            )
            SELECT
                p.id                AS {nameof(SitePermitAssessmentDto.PermitId):raw},
                p.permit_number     AS {nameof(SitePermitAssessmentDto.PermitNumber):raw},
                COALESCE(
                    spa.assessment_result,
                    'pending'
                )                   AS {nameof(SitePermitAssessmentDto.AssessmentResult):raw},
                spa.assessed_at     AS {nameof(SitePermitAssessmentDto.AssessedAt):raw},
                ua.id               AS {nameof(SitePermitAssessmentDto.AssessorId):raw},
                ua.full_name        AS {nameof(SitePermitAssessmentDto.AssessorName):raw}
            FROM permit p
            JOIN pmo_ms.user_account ua
                ON ua.id = p.assessor_id
            LEFT JOIN pmo_ms.site_permit_assessment spa
                ON spa.permit_id = p.id
                AND spa.assessed_by = p.assessor_id
            ORDER BY array_position(
                (
                    SELECT approval_line
                    FROM pmo_ms.site_permit
                    WHERE id = {permitId}
                ),
                p.assessor_id
            )
        """);

        IEnumerable<SitePermitAssessmentDto> result = await sql.QueryAsync<SitePermitAssessmentDto>();

        return result.ToList();
    }

    public async Task<PagedResult<SitePermitDetailDto>> GetSitePermitDetailsAsync(
        PermitFilter filter,
        int offset,
        int limit)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        FormattableString whereClauses = ApplyFilter(filter);

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {SitePermitDetailColumn:raw}
            FROM pmo_ms.site_permit sp
            INNER JOIN pmo_ms.site_permit_applicant spa
                ON spa.id = sp.applicant_id
            JOIN pmo_ms.site s
                ON s.id = sp.site_id
            WHERE {whereClauses}
            ORDER BY sp.requested_at DESC
            LIMIT {limit}
            OFFSET {offset}
        """);

        SqlBuilder countSql = connection.SqlBuilder($"""
            SELECT COUNT(*)
            FROM pmo_ms.site_permit sp
            INNER JOIN pmo_ms.site_permit_applicant spa
                ON spa.id = sp.applicant_id
            WHERE {whereClauses}
        """);

        IEnumerable<SitePermitDetailDto> result = await sql.QueryAsync<SitePermitDetailDto>();
        int totalCount = await countSql.ExecuteScalarAsync<int>();

        return new PagedResult<SitePermitDetailDto>
        {
            Items = result.ToList(),
            TotalCount = totalCount
        };

        static FormattableString ApplyFilter(PermitFilter filter)
        {
            List<FormattableString> conditions = [];

            if (filter.PermitStatus.Length > 0)
            {
                List<FormattableString> statusConditions = [];

                foreach (string status in filter.PermitStatus)
                {
                    switch (status)
                    {
                        case "pending":
                            statusConditions.Add($"""
                                sp.status = {"pending"}
                                AND sp.valid_to >= CURRENT_DATE
                            """);
                            break;

                        case "active":
                            statusConditions.Add($"""
                                sp.status = {"approved"}
                                AND sp.valid_to >= CURRENT_DATE
                            """);
                            break;

                        case "rejected":
                            statusConditions.Add($"""
                                sp.status = {"rejected"}
                            """);
                            break;

                        case "expired":
                            statusConditions.Add($"""
                                sp.status = {"approved"}
                                AND sp.valid_to < CURRENT_DATE
                            """);
                            break;

                        case "invalid":
                            statusConditions.Add($"""
                                sp.status = {"pending"}
                                AND sp.valid_to < CURRENT_DATE
                            """);
                            break;

                        case "cancelled":
                            statusConditions.Add($"""
                                sp.status = {"cancelled"}
                            """);
                            break;
                    }
                }

                if (statusConditions.Count > 0)
                {
                    conditions.Add(
                        statusConditions.AsWhereClauses("OR")
                    );
                }
            }

            if (filter.ApplicantName.IsNotEmptyString())
            {
                string wildcard = $"%{filter.ApplicantName}%";

                conditions.Add($"""
                    spa.full_name ILIKE {wildcard}
                """);
            }

            if (filter.ApplicantEmail.IsNotEmptyString())
            {
                string wildcard = $"%{filter.ApplicantEmail}%";

                conditions.Add($"""
                    spa.email ILIKE {wildcard}
                """);
            }

            if (filter.PermitNumber.IsNotEmptyString())
            {
                conditions.Add($"""
                    sp.permit_number = {filter.PermitNumber}
                """);
            }

            if (filter.PermitCategory.IsNotEmptyString())
            {
                conditions.Add($"""
                    sp.permit_category = {filter.PermitCategory}
                """);
            }

            if (filter.LimitByAssessorId is not null)
            {
                conditions.Add($"""
                    {filter.LimitByAssessorId.Value} = ANY(sp.approval_line)
                """);
            }

            if (conditions.Count == 0)
                return $"1=1";

            return conditions.AsWhereClauses("AND");
        }
    }

    public async Task<IReadOnlyList<SitePermitPreviewDto>> GetSitePermitPreviewsByApplicantAsync(
        string applicantEmail)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                sp.id                  AS {nameof(SitePermitPreviewDto.Id):raw},
                spa.email              AS {nameof(SitePermitPreviewDto.ApplicantEmail):raw},
                sp.permit_number       AS {nameof(SitePermitPreviewDto.PermitNumber):raw},
                sp.permit_category     AS {nameof(SitePermitPreviewDto.PermitCategory):raw},
                sp.status              AS {nameof(SitePermitPreviewDto.Status):raw}
            FROM pmo_ms.site_permit sp
            INNER JOIN pmo_ms.site_permit_applicant spa
                ON spa.id = sp.applicant_id
            WHERE spa.email = {applicantEmail}
            ORDER BY sp.requested_at DESC
        """);

        IEnumerable<SitePermitPreviewDto> result = await sql.QueryAsync<SitePermitPreviewDto>();

        return result.ToList();
    }

    public async Task<PagedResult<SitePermitDetailDto>> GetSitePermitOnWaitingApprovalsAsync(
        Guid approverUserId,
        int offset,
        int limit)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {SitePermitDetailColumn:raw}
            FROM pmo_ms.site_permit sp
            INNER JOIN pmo_ms.site_permit_applicant spa
                ON spa.id = sp.applicant_id
            JOIN pmo_ms.site s
                ON s.id = sp.site_id

            WHERE
                -- user exists in approval line
                sp.status = 'pending'

                AND {approverUserId} = ANY(sp.approval_line)
                -- user has not assessed yet
                AND NOT EXISTS (
                    SELECT 1
                    FROM pmo_ms.site_permit_assessment spa_approver
                    WHERE
                        spa_approver.permit_id = sp.id
                        AND
                        spa_approver.assessed_by = {approverUserId}
                )
                AND NOT EXISTS (
                    SELECT 1
                    FROM pmo_ms.site_permit_assessment spa_reject
                    WHERE
                        spa_reject.permit_id = sp.id
                        AND
                        spa_reject.assessment_result = 'rejected'
                )
                -- no rejection exists
                AND (
                    SELECT COUNT(*)
                    FROM pmo_ms.site_permit_assessment spa_count
                    WHERE
                        spa_count.permit_id = sp.id
                ) = array_position(sp.approval_line,{approverUserId}) - 1
            ORDER BY sp.requested_at DESC
            LIMIT {limit}
            OFFSET {offset}
        """);

        SqlBuilder countSql = connection.SqlBuilder($"""
            SELECT COUNT(*)
            FROM pmo_ms.site_permit sp
            INNER JOIN pmo_ms.site_permit_applicant spa
                ON spa.id = sp.applicant_id
            WHERE
                sp.status = 'pending'
                AND {approverUserId} = ANY(sp.approval_line)
                AND NOT EXISTS (
                    SELECT 1
                    FROM pmo_ms.site_permit_assessment spa_approver
                    WHERE
                        spa_approver.permit_id = sp.id
                        AND
                        spa_approver.assessed_by = {approverUserId}
                )
                AND NOT EXISTS (
                    SELECT 1
                    FROM pmo_ms.site_permit_assessment spa_reject
                    WHERE
                        spa_reject.permit_id = sp.id
                        AND
                        spa_reject.assessment_result = 'rejected'
                )
                AND (
                    SELECT COUNT(*)
                    FROM pmo_ms.site_permit_assessment spa_count
                    WHERE
                        spa_count.permit_id = sp.id
                ) = array_position(sp.approval_line,{approverUserId}) - 1
        """);

        IEnumerable<SitePermitDetailDto> result = await sql.QueryAsync<SitePermitDetailDto>();
        int totalCount = await countSql.ExecuteScalarAsync<int>();

        return new PagedResult<SitePermitDetailDto>
        {
            Items = result.ToList(),
            TotalCount = totalCount
        };
    }

    public async Task AddSitePermitAssessmentAsync(
        Guid permitId,
        string assessmentResult,
        Guid assessorId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            INSERT INTO pmo_ms.site_permit_assessment (
                permit_id,
                assessment_result,
                assessed_by,
                assessed_at
            )
            VALUES (
                {permitId},
                {assessmentResult},
                {assessorId},
                NOW()
            )
        """);

        await sql.ExecuteAsync();
    }

    public async Task ApprovePermitAsync(Guid permitId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.site_permit
            SET
                status = 'approved',
                updated_at = NOW()
            WHERE
                id = {permitId}
                AND
                (
                    SELECT COUNT(DISTINCT spa.assessed_by)
                    FROM pmo_ms.site_permit_assessment spa
                    WHERE
                        spa.permit_id = site_permit.id
                        AND
                        spa.assessment_result = 'approved'
                ) = array_length(approval_line,1)
        """);

        await sql.ExecuteAsync();
    }

    public async Task RejectPermitAsync(Guid permitId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.site_permit
            SET
                status = 'rejected',
                updated_at = NOW()
            WHERE
                id = {permitId}
        """);

        await sql.ExecuteAsync();
    }

    public async Task CancelPermitAsync(Guid permitId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.site_permit
            SET
                status = 'cancelled',
                updated_at = NOW()
            WHERE
                id = {permitId}
        """);

        await sql.ExecuteAsync();
    }

    public async Task<SitePermitDetailDto?> GetSitePermitDetailByPermitNumberAsync(string permitNumber)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {SitePermitDetailColumn:raw}
            FROM pmo_ms.site_permit sp
            INNER JOIN pmo_ms.site_permit_applicant spa
                ON spa.id = sp.applicant_id
            JOIN pmo_ms.site s
                ON s.id = sp.site_id
            WHERE sp.permit_number = {permitNumber}
        """);

        SitePermitDetailDto? result = await sql.QueryFirstOrDefaultAsync<SitePermitDetailDto>();

        return result;
    }

    public async Task<IReadOnlyList<string>> GetSitePermitCategoryAsync()
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT DISTINCT permit_category
            FROM pmo_ms.site_permit_approval_schema
            ORDER BY permit_category
        """);

        IEnumerable<string> result = await sql.QueryAsync<string>(); 

        return result.ToList();
    }
}