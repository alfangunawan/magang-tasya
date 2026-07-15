using Microsoft.Extensions.Logging;
using AliasTopan.EitherPattern;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Repositories;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.Core.Models.Common;

namespace Persada.Pmo.ManagedService.Core.Handlers;

public sealed class UserAccountHandler
{
    private readonly ILogger<UserAccountHandler> _logger;
    private readonly CryptographyService _cryptography;
    private readonly Repository _repository;

    public UserAccountHandler(ILogger<UserAccountHandler> logger,
        CryptographyService cryptography,
        Repository repository)
    {
        _logger = logger;
        _cryptography = cryptography;
        _repository = repository;
    }

    public async Task<Either<IError, Success>> AddUserAccountAsync(NewUserDto newUser)
    {
        try
        {
            UserAccount UserAccount = new UserAccount
            {
                Email = newUser.Email,
                HashedPassword = _cryptography.HashPassword(newUser.Password),
                AccessGroups = newUser.AccessGroups,
                Permissions = newUser.Permissions,
                Role = newUser.Role,
                FullName = newUser.FullName,
                PhoneNumber = newUser.PhoneNumber,
                IsActive = true,
                RefId = newUser.RefId
            };

            await _repository.AddUserAccountAsync(UserAccount);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, UserAccount>> GetUserAccountByEmailAsync(string email)
    {
        try
        {
            UserAccount? user = await _repository.GetUserAccountByEmailAsync(email);

            if (user is null)
                return Either<IError, UserAccount>.Error(new InternalServerError("User not found."));
            else
                return Either<IError, UserAccount>.Success(user);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Something went wrong.");
            return Either<IError, UserAccount>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, PagedResult<UserAccount>>> GetAllUserAccountAsync(
        UserFilter filter,
        int skip,
        int take)
    {
        try
        {
            PagedResult<UserAccount> users = await _repository.GetAllUserAccountAsync(
                filter: filter,
                offset: skip,
                limit: take);

            return Either<IError, PagedResult<UserAccount>>.Success(users);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Something went wrong.");
            return Either<IError, PagedResult<UserAccount>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, IReadOnlyList<UserDto>>> GetUsersAsync(UserFilter filter)
    {
        try
        {
            IReadOnlyList<UserDto> users = await _repository.GetUsersAsync(filter);
            return Either<IError, IReadOnlyList<UserDto>>.Success(users);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<UserDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, IReadOnlyList<UserDto>>> GetUsersByIdsAsync(IEnumerable<Guid> userIds)
    {
        try
        {
            IReadOnlyList<UserDto> users = await _repository.GetUsersByIdsAsync(userIds);
            return Either<IError, IReadOnlyList<UserDto>>.Success(users);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}",ex);
            return Either<IError, IReadOnlyList<UserDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> UpdateUserAccountAsync(UserAccount userAccount)
    {
        try
        {
            await _repository.UpdateUserAccountAsync(userAccount);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> UpdateLastLoginAsync(Guid userAccountId)
    {
        try
        {
            await _repository.UpdateLastLoginAsync(userAccountId);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> RecoveryPasswordAsync(Guid userAccountId, string newPassword)
    {
        try
        {
            string hashedPassword = _cryptography.HashPassword(newPassword);

            await _repository.RecoveryPasswordAsync(userAccountId, hashedPassword);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> ChangePasswordAsync(
        Guid userAccountId,
        string currentPassword,
        string newPassword)
    {
        try
        {
            string? currentHashedPassword =
                await _repository.GetHashedPasswordAsync(userAccountId);

            if (currentHashedPassword is null)
            {
                return Either<IError, Success>.Error(
                    new NotFoundError("User account not found."));
            }

            bool isValidPassword =
                _cryptography.VerifyPassword(
                    currentPassword,
                    currentHashedPassword);

            if (!isValidPassword)
            {
                return Either<IError, Success>.Error(
                    new InternalServerError("Current password is incorrect"));
            }

            string newHashedPassword =
                _cryptography.HashPassword(newPassword);

            int affectedRows =
                await _repository.ChangePasswordAsync(
                    userAccountId,
                    newHashedPassword);

            if (affectedRows == 0)
            {
                return Either<IError, Success>.Error(
                    new NotFoundError("User account not found."));
            }

            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to change password");

            return Either<IError, Success>.Error(
                new InternalServerError(ex.Message));
        }
    }
}