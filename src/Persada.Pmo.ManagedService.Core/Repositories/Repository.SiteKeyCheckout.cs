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
    private static string SiteKeyCheckoutDetailColumns => $"""
        sp.permit_number        AS {nameof(SiteKeyCheckoutDetailDto.PermitNumber)},
        skc.id                  AS {nameof(SiteKeyCheckoutDetailDto.Id)},
        skc.full_name           AS {nameof(SiteKeyCheckoutDetailDto.FullName)},
        skc.phone_number        AS {nameof(SiteKeyCheckoutDetailDto.PhoneNumber)},
        skc.company_name        AS {nameof(SiteKeyCheckoutDetailDto.CompanyName)},
        skc.email               AS {nameof(SiteKeyCheckoutDetailDto.Email)},
        skc.ktp_photo           AS {nameof(SiteKeyCheckoutDetailDto.KtpPhoto)},
        skc.nik                 AS {nameof(SiteKeyCheckoutDetailDto.Nik)},
        skc.purpose_visit       AS {nameof(SiteKeyCheckoutDetailDto.PurposeVisit)},
        skc.site_id             AS {nameof(SiteKeyCheckoutDetailDto.SiteId)},
        s.name                  AS {nameof(SiteKeyCheckoutDetailDto.SiteName)},
        s.site_category         AS {nameof(SiteKeyCheckoutDetailDto.SiteCategory)},
        s.site_type             AS {nameof(SiteKeyCheckoutDetailDto.SiteType)},
        ST_Y(s.exact_coordinate::geometry) AS {nameof(SiteKeyCheckoutDetailDto.Latitude)},
        ST_X(s.exact_coordinate::geometry) AS {nameof(SiteKeyCheckoutDetailDto.Longitude)},
        c.name                  AS {nameof(SiteKeyCheckoutDetailDto.ClusterName)},
        c.region                AS {nameof(SiteKeyCheckoutDetailDto.ClusterRegion)},
        skc.checkout_number     AS {nameof(SiteKeyCheckoutDetailDto.CheckoutNumber)},
        skc.status              AS {nameof(SiteKeyCheckoutDetailDto.Status)},
        skc.requested_at        AS {nameof(SiteKeyCheckoutDetailDto.RequestedAt)},
        skc.updated_at          AS {nameof(SiteKeyCheckoutDetailDto.UpdatedAt)},
        skc.est_checkout_date   AS {nameof(SiteKeyCheckoutDetailDto.EstCheckoutDate)},
        skc.est_return_date     AS {nameof(SiteKeyCheckoutDetailDto.EstReturnDate)},
        skc.act_checkout_date   AS {nameof(SiteKeyCheckoutDetailDto.ActCheckoutDate)},
        skc.act_return_date     AS {nameof(SiteKeyCheckoutDetailDto.ActReturnDate)},
        skc.checkout_details    AS {nameof(SiteKeyCheckoutDetailDto.CheckoutDetails)},
        skc.return_details      AS {nameof(SiteKeyCheckoutDetailDto.ReturnDetails)},
        ua.id                   AS {nameof(UserDto.Id)},
        ua.email                AS {nameof(UserDto.Email)},
        ua.role                 AS {nameof(UserDto.Role)},
        ua.full_name            AS {nameof(UserDto.FullName)},
        ua.phone_number         AS {nameof(UserDto.PhoneNumber)}
        """;

    public async Task<SiteKeyCheckout> AddSiteKeyCheckoutAsync(
        SiteKeyCheckout keyCheckout)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            // transaction-scoped advisory lock
            // prevents checkout_number race condition
            SqlBuilder advisoryLock = connection.SqlBuilder($"""
                SELECT pg_advisory_xact_lock(1001);
            """);

            await advisoryLock.ExecuteAsync(transaction);

            SqlBuilder sql = connection.SqlBuilder($"""
                WITH next_number AS (
                    SELECT
                        CONCAT(
                            'KC-',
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
                    FROM pmo_ms.site_key_checkout
                    WHERE checkout_number
                        LIKE CONCAT(
                            'KC-',
                            TO_CHAR(CURRENT_DATE, 'YYYYMMDD'),
                            '-%'
                        )
                )
                INSERT INTO pmo_ms.site_key_checkout (
                    full_name,
                    phone_number,
                    company_name,
                    email,
                    ktp_photo,
                    nik,
                    purpose_visit,
                    site_id,
                    checkout_number,
                    status,
                    est_checkout_date,
                    est_return_date,
                    site_coordinators,
                    permit_id
                )
                SELECT
                    {keyCheckout.FullName},
                    {keyCheckout.PhoneNumber},
                    {keyCheckout.CompanyName},
                    {keyCheckout.Email},
                    {keyCheckout.KtpPhoto},
                    {keyCheckout.Nik},
                    {keyCheckout.PurposeVisit},
                    {keyCheckout.SiteId},
                    next_number.checkout_number,
                    {keyCheckout.Status},
                    {keyCheckout.EstCheckoutDate},
                    {keyCheckout.EstReturnDate},
                    {keyCheckout.SiteCoordinators},
                    {keyCheckout.PermitId}
                FROM next_number
                RETURNING
                    {Column("id"):raw},
                    {Column("full_name"):raw},
                    {Column("phone_number"):raw},
                    {Column("company_name"):raw},
                    {Column("email"):raw},
                    {Column("ktp_photo"):raw},
                    {Column("nik"):raw},
                    {Column("purpose_visit"):raw},
                    {Column("site_id"):raw},
                    {Column("checkout_number"):raw},
                    {Column("status"):raw},
                    {Column("requested_at"):raw},
                    {Column("updated_at"):raw},
                    {Column("est_checkout_date"):raw},
                    {Column("est_return_date"):raw},
                    {Column("act_checkout_date"):raw},
                    {Column("act_return_date"):raw},
                    {Column("site_coordinators"):raw},
                    {Column("checkout_details"):raw},
                    {Column("return_details"):raw}
                """);

            SiteKeyCheckout created = await sql.QuerySingleAsync<SiteKeyCheckout>();

            await transaction.CommitAsync();

            return created;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<PagedResult<SiteKeyCheckoutDetailDto>> GetAllSiteKeyCheckoutDetailAsync(
        KeyCheckoutFilter filter,
        int offset,
        int limit)
    {
        await using NpgsqlConnection connection =
            await _dataSource.OpenConnectionAsync();

        FormattableString whereClauses = ApplyFilter(filter);

        SqlBuilder dataSql = connection.SqlBuilder($"""
            WITH paged_checkout AS (
                SELECT skc.*
                FROM pmo_ms.site_key_checkout skc
                LEFT JOIN pmo_ms.site_permit sp
                    ON sp.id = skc.permit_id
                WHERE {whereClauses}
                ORDER BY skc.requested_at DESC
                LIMIT {limit}
                OFFSET {offset}
            )
            SELECT
                {SiteKeyCheckoutDetailColumns:raw}
            FROM paged_checkout skc
            LEFT JOIN pmo_ms.site_permit sp
                ON sp.id = skc.permit_id
            LEFT JOIN pmo_ms.site s
                ON s.id = skc.site_id
            LEFT JOIN pmo_ms.cluster c
                ON c.id = s.cluster_id
            LEFT JOIN pmo_ms.user_account ua
                ON ua.id = ANY(skc.site_coordinators)
            ORDER BY skc.requested_at DESC
        """);

        SqlBuilder countSql = connection.SqlBuilder($"""
            SELECT COUNT(*)
            FROM pmo_ms.site_key_checkout skc
            LEFT JOIN pmo_ms.site_permit sp
                ON sp.id = skc.permit_id
            WHERE {whereClauses}
        """);

        Dictionary<Guid, SiteKeyCheckoutDetailDto> lookup = [];

        await dataSql.QueryAsync<SiteKeyCheckoutDetailDto, UserDto, SiteKeyCheckoutDetailDto>(
            (checkout, coordinator) =>
            {
                if (!lookup.TryGetValue(checkout.Id, out SiteKeyCheckoutDetailDto? existing))
                {
                    existing = checkout;
                    lookup.Add(existing.Id, existing);
                }

                if (coordinator is not null &&
                    coordinator.Id != Guid.Empty)
                {
                    existing.SiteCoordinators.Add(coordinator);
                }

                return existing;
            },
            splitOn: nameof(UserDto.Id));

        int totalCount = await countSql.ExecuteScalarAsync<int>();

        return new PagedResult<SiteKeyCheckoutDetailDto>
        {
            Items = lookup.Values.ToList(),
            TotalCount = totalCount
        };

        static FormattableString ApplyFilter(KeyCheckoutFilter filter)
        {
            List<FormattableString> conditions = [];

            if (filter.RequestStatus is { Length: > 0 })
            {
                List<FormattableString> statusConditions = [];

                foreach (string status in filter.RequestStatus)
                {
                    statusConditions.Add($"""
                        skc.status = {status}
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
                    skc.checkout_number ILIKE {wildcard}
                """);
            }

            if (filter.ApplicantName.IsNotEmptyString())
            {
                string wildcard = $"%{filter.ApplicantName}%";

                conditions.Add($"""
                    skc.full_name ILIKE {wildcard}
                """);
            }

            if (filter.ApplicantEmail.IsNotEmptyString())
            {
                string wildcard = $"%{filter.ApplicantEmail}%";

                conditions.Add($"""
                    skc.email ILIKE {wildcard}
                """);
            }

            if (filter.PermitNumber.IsNotEmptyString())
            {
                conditions.Add($"""
                    sp.permit_number = {filter.PermitNumber}
                """);
            }

            if (conditions.Count == 0)
                return $"1=1";

            return conditions.AsWhereClauses("AND");
        }
    }

    public async Task<SiteKeyCheckoutDetailDto?> GetSiteKeyCheckoutDetailByIdAsync(
        string email,
        string checkoutNumber)
    {
        await using NpgsqlConnection connection =
            await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {SiteKeyCheckoutDetailColumns:raw}
            FROM pmo_ms.site_key_checkout skc
            LEFT JOIN pmo_ms.site_permit sp
                ON sp.id = skc.permit_id
            LEFT JOIN pmo_ms.site s
                ON s.id = skc.site_id
            LEFT JOIN pmo_ms.cluster c
                ON c.id = s.cluster_id
            LEFT JOIN pmo_ms.user_account ua
                ON ua.id = ANY(skc.site_coordinators)
            WHERE skc.email = {email}
                AND skc.checkout_number = {checkoutNumber}
        """);

        Dictionary<Guid, SiteKeyCheckoutDetailDto> lookup = [];

        await sql.QueryAsync<
            SiteKeyCheckoutDetailDto,
            UserDto,
            SiteKeyCheckoutDetailDto>(
            (checkout, coordinator) =>
            {
                if (!lookup.TryGetValue(checkout.Id, out var existing))
                {
                    existing = checkout;

                    lookup.Add(existing.Id, existing);
                }

                if (coordinator is not null
                    && coordinator.Id != Guid.Empty)
                {
                    existing.SiteCoordinators.Add(coordinator);
                }

                return existing;
            },
            splitOn: nameof(UserDto.Id));

        return lookup.Values.SingleOrDefault();
    }

    public async Task<IReadOnlyList<SiteKeyCheckoutDetailDto>> GetSiteKeyCheckoutDetailsByFmIdAsync(Guid fmId)
    {
        await using NpgsqlConnection connection =
            await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {SiteKeyCheckoutDetailColumns:raw}
            FROM pmo_ms.site_key_checkout skc
            LEFT JOIN pmo_ms.site_permit sp
                ON sp.id = skc.permit_id
            LEFT JOIN pmo_ms.site s
                ON s.id = skc.site_id
            LEFT JOIN pmo_ms.cluster c
                ON c.id = s.cluster_id
            LEFT JOIN pmo_ms.user_account ua
                ON ua.id = ANY(skc.site_coordinators)
            WHERE {fmId} = ANY(skc.site_coordinators)
                AND skc.status != 'cancelled'

            ORDER BY skc.requested_at DESC
        """);

        Dictionary<Guid, SiteKeyCheckoutDetailDto> lookup = [];

        await sql.QueryAsync<SiteKeyCheckoutDetailDto, UserDto, SiteKeyCheckoutDetailDto>(
            (checkout, coordinator) =>
            {
                if (!lookup.TryGetValue(checkout.Id, out var existing))
                {
                    existing = checkout;

                    lookup.Add(existing.Id, existing);
                }

                if (coordinator is not null
                    && coordinator.Id != Guid.Empty)
                {
                    existing.SiteCoordinators.Add(coordinator);
                }

                return existing;
            },
            splitOn: nameof(UserDto.Id));

        return lookup.Values.ToList();
    }

    public async Task<int> UpdateOnKeyCheckedOutAsync(Guid keyCheckoutId, JsonElement checkoutDetail)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE {Table("site_key_checkout"):raw}
            SET
                {Column("checkout_details"):raw} = {checkoutDetail}::jsonb,
                {Column("status"):raw} = 'checked_out',
                {Column("act_checkout_date"):raw} = NOW(),
                {Column("updated_at"):raw} = NOW()
            WHERE {Column("id"):raw} = {keyCheckoutId};
            """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> UpdateOnKeyReturnedAsync(Guid keyCheckoutId, JsonElement returnDetail)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE {Table("site_key_checkout"):raw}
            SET
                {Column("return_details"):raw} = {returnDetail}::jsonb,
                {Column("status"):raw} = 'returned',
                {Column("act_return_date"):raw} = NOW(),
                {Column("updated_at"):raw} = NOW()
            WHERE {Column("id"):raw} = {keyCheckoutId};
            """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> UpdateOnCheckoutRejectedAsync(Guid keyCheckoutId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE {Table("site_key_checkout"):raw}
            SET
                {Column("status"):raw} = 'rejected',
                {Column("updated_at"):raw} = NOW()
            WHERE {Column("id"):raw} = {keyCheckoutId};
        """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> UpdateOnCheckoutCancelledAsync(Guid keyCheckoutId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE {Table("site_key_checkout"):raw}
            SET
                {Column("status"):raw} = 'cancelled',
                {Column("updated_at"):raw} = NOW()
            WHERE {Column("id"):raw} = {keyCheckoutId};
        """);

        return await sql.ExecuteAsync();
    }
}