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
    private static string UserAccountColumns => $"""
        id              AS {nameof(UserAccount.Id)},
        email           AS {nameof(UserAccount.Email)},
        hashed_password AS {nameof(UserAccount.HashedPassword)},
        access_groups   AS {nameof(UserAccount.AccessGroups)},
        permissions     AS {nameof(UserAccount.Permissions)},
        role            AS {nameof(UserAccount.Role)},
        full_name       AS {nameof(UserAccount.FullName)},
        phone_number    AS {nameof(UserAccount.PhoneNumber)},
        is_active       AS {nameof(UserAccount.IsActive)},
        created_at      AS {nameof(UserAccount.CreatedAt)},
        last_logged_at  AS {nameof(UserAccount.LastLoggedAt)},
        ref_id          AS {nameof(UserAccount.RefId)}
        """;

    public async Task<int> AddUserAccountAsync(UserAccount user)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            INSERT INTO pmo_ms.user_account (
                id,
                email,
                hashed_password,
                access_groups,
                permissions,
                role,
                full_name,
                phone_number,
                is_active,
                ref_id
            )
            VALUES (
                COALESCE(NULLIF({user.Id}, {Guid.Empty}), uuidv7()),
                {user.Email.ToLower()},
                {user.HashedPassword},
                (
                    SELECT ARRAY(
                        SELECT DISTINCT unnest({user.AccessGroups})
                    )
                ),
                (
                    SELECT ARRAY(
                        SELECT DISTINCT unnest({user.Permissions})
                    )
                ),
                {user.Role},
                {user.FullName},
                {user.PhoneNumber},
                {user.IsActive},
                {user.RefId}
            )
            """);

        return await sql.ExecuteAsync();
    }

    public async Task<UserAccount?> GetUserAccountByEmailAsync(string email)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                {UserAccountColumns:raw}
            FROM pmo_ms.user_account
            WHERE email = {email.ToLower()}
            """);

        return await sql.QuerySingleOrDefaultAsync<UserAccount>();
    }

    public async Task<PagedResult<UserAccount>> GetAllUserAccountAsync(
        UserFilter filter,
        int offset,
        int limit)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        FormattableString whereClauses = ApplyFilter(filter);

        SqlBuilder dataSql = connection.SqlBuilder($"""
            SELECT
                {UserAccountColumns:raw}
            FROM pmo_ms.user_account
            WHERE {whereClauses}
            ORDER BY created_at DESC
            LIMIT {limit}
            OFFSET {offset}
            """);

        SqlBuilder countSql = connection.SqlBuilder($"""
            SELECT COUNT(*)
            FROM pmo_ms.user_account
            WHERE {whereClauses}
            """);

        IEnumerable<UserAccount> result = await dataSql.QueryAsync<UserAccount>();
        int totalCount = await countSql.ExecuteScalarAsync<int>();

        return new PagedResult<UserAccount>
        {
            Items = result.ToList(),
            TotalCount = totalCount
        };

        static FormattableString ApplyFilter(UserFilter filter)
        {
            List<FormattableString> conditions = [];

            if (filter.Role.Length > 0)
            {
                conditions.Add($"""
                    role = ANY({filter.Role})
                """);
            }

            if (filter.AccessGroupsAll.Length > 0)
            {
                conditions.Add($"""
                    access_groups @> {filter.AccessGroupsAll}
                """);
            }

            if (filter.AccessGroupsAny.Length > 0)
            {
                conditions.Add($"""
                    access_groups && {filter.AccessGroupsAny}
                """);
            }

            if (filter.Name.IsNotEmptyString())
            {
                string wildcard = $"%{filter.Name}%";

                conditions.Add($"""
                    full_name ILIKE {wildcard}
                """);
            }

            if (filter.Email.IsNotEmptyString())
            {
                string wildcard = $"%{filter.Email}%";

                conditions.Add($"""
                    email ILIKE {wildcard}
                """);
            }

            if (filter.Status.HasValue)
            {
                conditions.Add($"""
                    is_active = {filter.Status.Value}
                """);
            }

            if (conditions.Count == 0)
                return $"1=1";

            return conditions.AsWhereClauses("AND");
        }
    }

    public async Task<IReadOnlyList<UserDto>> GetUsersAsync(UserFilter filter)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                id           AS Id,
                email        AS Email,
                role         AS Role,
                full_name    AS FullName,
                phone_number AS PhoneNumber
            FROM pmo_ms.user_account
            WHERE 1=1
            """);

        if (filter.Role != null && filter.Role.Length > 0)
            sql.Append($"""AND role = ANY({filter.Role})""");

        sql.Append($"""ORDER BY created_at DESC""");

        IEnumerable<UserDto> result = await sql.QueryAsync<UserDto>();

        return result.ToList();
    }

    public async Task<IReadOnlyList<UserDto>> GetUsersByIdsAsync(
        IEnumerable<Guid> userIds)
    {
        await using NpgsqlConnection connection =
            await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT
                id           AS Id,
                email        AS Email,
                role         AS Role,
                full_name    AS FullName,
                phone_number AS PhoneNumber
            FROM pmo_ms.user_account
            WHERE 1=1
            """);

        sql.Append($"""
            AND id = ANY(@UserIds)
        """);

        sql.Append($"""
            ORDER BY created_at DESC
        """);

        IEnumerable<UserDto> result =
            await connection.QueryAsync<UserDto>(
                sql.Sql,
                new
                {
                    UserIds = userIds.ToArray()
                });

        return result.ToList();
    }

    public async Task<int> UpdateUserAccountAsync(UserAccount user)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.user_account
            SET
                access_groups = (
                    SELECT ARRAY(
                        SELECT DISTINCT unnest({user.AccessGroups})
                    )
                ),
                permissions = (
                    SELECT ARRAY(
                        SELECT DISTINCT unnest({user.Permissions})
                    )
                ),
                role = {user.Role},
                full_name = {user.FullName},
                phone_number = {user.PhoneNumber},
                is_active = {user.IsActive}
            WHERE id = {user.Id}
        """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> UpdateLastLoginAsync(Guid userAccountId)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.user_account
            SET last_logged_at = NOW()
            WHERE id = {userAccountId}
        """);

        return await sql.ExecuteAsync();
    }

    public async Task<int> RecoveryPasswordAsync(Guid userAccountId, string hashedPassword)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.user_account
            SET hashed_password = {hashedPassword}
            WHERE id = {userAccountId}
        """);

        return await sql.ExecuteAsync();
    }

    public async Task<string?> GetHashedPasswordAsync(Guid userAccountId)
    {
        await using NpgsqlConnection connection =
            await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            SELECT hashed_password
            FROM pmo_ms.user_account
            WHERE id = {userAccountId}
        """);

        return await sql.QuerySingleOrDefaultAsync<string?>();
    }

    public async Task<int> ChangePasswordAsync(
        Guid userAccountId,
        string hashedPassword)
    {
        await using NpgsqlConnection connection =
            await _dataSource.OpenConnectionAsync();

        SqlBuilder sql = connection.SqlBuilder($"""
            UPDATE pmo_ms.user_account
            SET hashed_password = {hashedPassword}
            WHERE id = {userAccountId}
        """);

        return await sql.ExecuteAsync();
    }
}