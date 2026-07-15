using System.Text.Json;
using Dapper;
using DapperQueryBuilder;
using DocumentFormat.OpenXml.Presentation;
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
    private static string SiteSmartLockTokenCheckoutDetailColumns => $"""
        sp.permit_number        AS {nameof(SiteSmartLockTokenCheckoutDetailDto.PermitNumber)},
        sltc.id                 AS {nameof(SiteSmartLockTokenCheckoutDetailDto.Id)},
        sltc.full_name          AS {nameof(SiteSmartLockTokenCheckoutDetailDto.FullName)},
        sltc.phone_number       AS {nameof(SiteSmartLockTokenCheckoutDetailDto.PhoneNumber)},
        sltc.company_name       AS {nameof(SiteSmartLockTokenCheckoutDetailDto.CompanyName)},
        sltc.email              AS {nameof(SiteSmartLockTokenCheckoutDetailDto.Email)},
        sltc.ktp_photo          AS {nameof(SiteSmartLockTokenCheckoutDetailDto.KtpPhoto)},
        sltc.nik                AS {nameof(SiteSmartLockTokenCheckoutDetailDto.Nik)},
        sltc.on_site_selfie_photo AS {nameof(SiteSmartLockTokenCheckoutDetailDto.OnSiteSelfiePhoto)},
        sltc.purpose_visit      AS {nameof(SiteSmartLockTokenCheckoutDetailDto.PurposeVisit)},
        sltc.site_id            AS {nameof(SiteSmartLockTokenCheckoutDetailDto.SiteId)},
        s.name                  AS {nameof(SiteSmartLockTokenCheckoutDetailDto.SiteName)},
        s.site_category         AS {nameof(SiteSmartLockTokenCheckoutDetailDto.SiteCategory)},
        s.site_type             AS {nameof(SiteSmartLockTokenCheckoutDetailDto.SiteType)},
        ST_Y(s.exact_coordinate::geometry) AS {nameof(SiteSmartLockTokenCheckoutDetailDto.Latitude)},
        ST_X(s.exact_coordinate::geometry) AS {nameof(SiteSmartLockTokenCheckoutDetailDto.Longitude)},
        c.name                  AS {nameof(SiteSmartLockTokenCheckoutDetailDto.ClusterName)},
        c.region                AS {nameof(SiteSmartLockTokenCheckoutDetailDto.ClusterRegion)},
        sltc.checkout_number    AS {nameof(SiteSmartLockTokenCheckoutDetailDto.CheckoutNumber)},
        sltc.status             AS {nameof(SiteSmartLockTokenCheckoutDetailDto.Status)},
        sltc.requested_at       AS {nameof(SiteSmartLockTokenCheckoutDetailDto.RequestedAt)},
        sltc.updated_at         AS {nameof(SiteSmartLockTokenCheckoutDetailDto.UpdatedAt)},
        sltc.checkout_date_for  AS {nameof(SiteSmartLockTokenCheckoutDetailDto.CheckoutDateFor)},
        sltc.checkout_date_at   AS {nameof(SiteSmartLockTokenCheckoutDetailDto.CheckoutDateAt)},
        sltc.acknowledge_at     AS {nameof(SiteSmartLockTokenCheckoutDetailDto.AcknowledgeAt)},
        ua.id                   AS {nameof(SiteSmartLockTokenCheckoutDetailDto.AcknowledgeBy)},
        ua.full_name            AS {nameof(SiteSmartLockTokenCheckoutDetailDto.AcknowledgeByName)},
        sltc.checkout_evidence  AS {nameof(SiteSmartLockTokenCheckoutDetailDto.CheckoutEvidence)},
        sltc.checkout_evidence_submitted_at AS {nameof(SiteSmartLockTokenCheckoutDetailDto.CheckoutEvidenceSubmittedAt)}
        """;

    public async Task<SiteSmartLockTokenCheckout> AddSiteSmartLockTokenCheckoutAsync(
        SiteSmartLockTokenCheckout smartLockTokenCheckout)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            // transaction-scoped advisory lock
            // prevents checkout_number race condition
            SqlBuilder advisoryLock = connection.SqlBuilder($"""
                SELECT pg_advisory_xact_lock(1002);
            """);

            await advisoryLock.ExecuteAsync(transaction);

            SqlBuilder sql = connection.SqlBuilder($"""
                WITH next_number AS (
                    SELECT
                        CONCAT(
                            'TC-',
                            TO_CHAR(CURRENT_DATE, 'YYYYMMDD'),
                            '-',
                            LPAD(
                                (
                                    COALESCE(
                                        MAX(
                                            RIGHT(checkout_number, 6)::INT
                                        ),
                                        0
                                    ) + 1
                                )::TEXT,
                                6,
                                '0'
                            )
                        ) AS checkout_number
                    FROM pmo_ms.site_smartlock_token_checkout
                    WHERE checkout_number
                        LIKE CONCAT(
                            'TC-',
                            TO_CHAR(CURRENT_DATE, 'YYYYMMDD'),
                            '-%'
                        )
                )
                INSERT INTO pmo_ms.site_smartlock_token_checkout (
                    permit_id,
                    full_name,
                    phone_number,
                    company_name,
                    email,
                    ktp_photo,
                    nik,
                    on_site_selfie_photo,
                    purpose_visit,
                    site_id,
                    checkout_number,
                    status,
                    checkout_date_for
                )
                SELECT
                    {smartLockTokenCheckout.PermitId},
                    {smartLockTokenCheckout.FullName},
                    {smartLockTokenCheckout.PhoneNumber},
                    {smartLockTokenCheckout.CompanyName},
                    {smartLockTokenCheckout.Email},
                    {smartLockTokenCheckout.KtpPhoto},
                    {smartLockTokenCheckout.Nik},
                    {smartLockTokenCheckout.OnSiteSelfiePhoto},
                    {smartLockTokenCheckout.PurposeVisit},
                    {smartLockTokenCheckout.SiteId},
                    next_number.checkout_number,
                    {smartLockTokenCheckout.Status},
                    NOW()
                FROM next_number
                RETURNING
                    id,
                    full_name,
                    phone_number,
                    company_name,
                    email,
                    ktp_photo,
                    nik,
                    on_site_selfie_photo,
                    purpose_visit,
                    site_id,
                    checkout_number,
                    status,
                    requested_at,
                    updated_at,
                    checkout_date_for,
                    checkout_date_at
                """);

            SiteSmartLockTokenCheckout created = await sql.QuerySingleAsync<SiteSmartLockTokenCheckout>();

            await transaction.CommitAsync();

            return created;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<SiteSmartLockTokenCheckoutDetailDto?> GetSiteSmartLockTokenCheckoutDetailAsync(
        string email,
        string checkoutNumber)
    {
        await using NpgsqlConnection connection =
            await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {SiteSmartLockTokenCheckoutDetailColumns:raw}
            FROM pmo_ms.site_smartlock_token_checkout sltc
            LEFT JOIN pmo_ms.site_permit sp
                ON sp.id = sltc.permit_id
            LEFT JOIN pmo_ms.site s
                ON s.id = sltc.site_id
            LEFT JOIN pmo_ms.cluster c
                ON c.id = s.cluster_id
            LEFT JOIN pmo_ms.user_account ua
                ON sltc.acknowledge_by = ua.id
            WHERE sltc.email = {email}
                AND sltc.checkout_number = {checkoutNumber}
        """);

        SiteSmartLockTokenCheckoutDetailDto? result = await sql
            .QueryFirstOrDefaultAsync<SiteSmartLockTokenCheckoutDetailDto>();

        return result;
    }

    public async Task<PagedResult<SiteSmartLockTokenCheckoutDetailDto>> GetAllSiteSmartLockTokenCheckoutDetailsAsync(
        SmartLockTokenCheckoutFilter filter,
        int offset,
        int limit)
    {
        await using NpgsqlConnection connection =
            await _dataSource.OpenConnectionAsync();

        FormattableString whereClauses = ApplyFilter(filter);

        SqlBuilder dataSql = connection.SqlBuilder($"""
            SELECT
                {SiteSmartLockTokenCheckoutDetailColumns:raw}
            FROM pmo_ms.site_smartlock_token_checkout sltc
            LEFT JOIN pmo_ms.site_permit sp
                ON sp.id = sltc.permit_id
            LEFT JOIN pmo_ms.site s
                ON s.id = sltc.site_id
            LEFT JOIN pmo_ms.cluster c
                ON c.id = s.cluster_id
            LEFT JOIN pmo_ms.user_account ua
                ON sltc.acknowledge_by = ua.id
            WHERE {whereClauses}
            ORDER BY sltc.requested_at DESC
            LIMIT {limit}
            OFFSET {offset}
        """);

        SqlBuilder countSql = connection.SqlBuilder($"""
            SELECT COUNT(*)
            FROM pmo_ms.site_smartlock_token_checkout sltc
            LEFT JOIN pmo_ms.site_permit sp
                ON sp.id = sltc.permit_id
            WHERE {whereClauses}
        """);

        IEnumerable<SiteSmartLockTokenCheckoutDetailDto> result = await dataSql
            .QueryAsync<SiteSmartLockTokenCheckoutDetailDto>();

        int totalCount = await countSql.ExecuteScalarAsync<int>();

        return new PagedResult<SiteSmartLockTokenCheckoutDetailDto>
        {
            Items = result.ToList(),
            TotalCount = totalCount
        };

        static FormattableString ApplyFilter(
            SmartLockTokenCheckoutFilter filter)
        {
            List<FormattableString> conditions = [];

            if (filter.RequestStatus is { Length: > 0 })
            {
                List<FormattableString> statusConditions = [];

                foreach (string status in filter.RequestStatus)
                {
                    statusConditions.Add($"""
                        sltc.status = {status}
                    """);
                }

                conditions.Add(
                    statusConditions.AsWhereClauses("OR")
                );
            }

            if (filter.CheckoutNumber.IsNotEmptyString())
            {
                string wildcard = $"%{filter.CheckoutNumber}%";

                conditions.Add($"""
                    sltc.checkout_number ILIKE {wildcard}
                """);
            }

            if (filter.ApplicantName.IsNotEmptyString())
            {
                string wildcard = $"%{filter.ApplicantName}%";

                conditions.Add($"""
                    sltc.full_name ILIKE {wildcard}
                """);
            }

            if (filter.ApplicantEmail.IsNotEmptyString())
            {
                string wildcard = $"%{filter.ApplicantEmail}%";

                conditions.Add($"""
                    sltc.email ILIKE {wildcard}
                """);
            }

            if (filter.PermitNumber.IsNotEmptyString())
            {
                conditions.Add($"""
                    sp.permit_number = {filter.PermitNumber}
                """);
            }

            if(filter.Evidence != "All")
            {
                switch (filter.Evidence)
                {
                    case "With Evidence":
                        conditions.Add($"""
                            sltc.status = 'checked_out'
                            AND sltc.checkout_evidence_submitted_at IS NOT NULL
                        """);
                        break;

                    case "No Evidence":
                        conditions.Add($"""
                            sltc.status = 'checked_out'
                            AND sltc.checkout_evidence_submitted_at IS NULL
                        """);
                        break;
                }
            }

            if (conditions.Count == 0)
                return $"1=1";

            return conditions.AsWhereClauses("AND");
        }
    }

    public async Task ApproveSmartLockTokenCheckoutAsync(
        Guid checkoutId,
        Guid assessorUserId)
    {
        await using NpgsqlConnection connection =
            await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.site_smartlock_token_checkout
            SET
                status = 'checked_out',
                checkout_date_at = NOW(),
                acknowledge_at = NOW(),
                acknowledge_by = {assessorUserId},
                updated_at = NOW()
            WHERE id = {checkoutId}
        """);

        await sql.ExecuteAsync();
    }

    public async Task RejectSmartLockTokenCheckoutAsync(
        Guid checkoutId,
        Guid assessorUserId)
    {
        await using NpgsqlConnection connection =
            await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.site_smartlock_token_checkout
            SET
                status = 'rejected',
                checkout_date_at = NOW(),
                acknowledge_at = NOW(),
                acknowledge_by = {assessorUserId},
                updated_at = NOW()
            WHERE id = {checkoutId}
        """);

        await sql.ExecuteAsync();
    }

    public async Task CancelSmartLockTokenCheckoutAsync(
        Guid checkoutId,
        Guid assessorUserId)
    {
        await using NpgsqlConnection connection =
            await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.site_smartlock_token_checkout
            SET
                status = 'cancelled'
                checkout_date_at = NOW(),
                acknowledge_at = NOW(),
                acknowledge_by = {assessorUserId},
                updated_at = NOW()
            WHERE id = {checkoutId}
        """);

        await sql.ExecuteAsync();
    }

    public async Task<IReadOnlyList<SiteSmartLockTokenCheckoutPreviewDto>> GetSmartLockTokenCheckoutsByEmailAsync(
        string requesterEmail)
    {
        await using NpgsqlConnection connection =
            await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                sltc.id                 AS {nameof(SiteSmartLockTokenCheckoutPreviewDto.Id):raw},
                sltc.full_name          AS {nameof(SiteSmartLockTokenCheckoutPreviewDto.FullName):raw},
                sltc.email              AS {nameof(SiteSmartLockTokenCheckoutPreviewDto.Email):raw},
                sltc.site_id            AS {nameof(SiteSmartLockTokenCheckoutPreviewDto.SiteId):raw},
                s.name                  AS {nameof(SiteSmartLockTokenCheckoutPreviewDto.SiteName):raw},
                sltc.checkout_number    AS {nameof(SiteSmartLockTokenCheckoutPreviewDto.CheckoutNumber):raw},
                sltc.status             AS {nameof(SiteSmartLockTokenCheckoutPreviewDto.Status):raw}
            FROM pmo_ms.site_smartlock_token_checkout sltc
            JOIN pmo_ms.site s
                ON s.id = sltc.site_id
            WHERE email = {requesterEmail}
        """);

        _logger.LogWarning(sql.Sql);

        IEnumerable<SiteSmartLockTokenCheckoutPreviewDto> result = await sql.QueryAsync<SiteSmartLockTokenCheckoutPreviewDto>();

        return result.ToList();
    }

    public async Task SubmitCheckoutEvidenceAsync(
        Guid checkoutId,
        string[] checkoutEvidence)
    {
        await using NpgsqlConnection connection =
            await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.site_smartlock_token_checkout
            SET
                checkout_evidence = {checkoutEvidence},
                checkout_evidence_submitted_at = NOW(),
                updated_at = NOW()
            WHERE id = {checkoutId}
        """);

        await sql.ExecuteAsync();
    }
}