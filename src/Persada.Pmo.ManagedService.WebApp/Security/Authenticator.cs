using AliasTopan.EitherPattern;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Repositories;
using Persada.Pmo.ManagedService.Core.Services;

namespace Persada.Pmo.ManagedService.WebApp.Security;

public sealed class Authenticator
{
    private readonly ILogger<Authenticator> _logger;
    private readonly AccessTokenProvider _accessTokenProvider;
    private readonly CryptographyService _cryptography;
    //TODO: swap Repository with UserAccountHandler
    private readonly Repository _repository;

    public Authenticator(ILogger<Authenticator> logger,
        AccessTokenProvider accessTokenProvider,
        CryptographyService cryptography,
        Repository repository)
    {
        _logger = logger;
        _accessTokenProvider = accessTokenProvider;
        _cryptography = cryptography;
        _repository = repository;
    }

    public async Task<Either<IError, string>> LoginAsync(string email, string password)
    {
        try
        {
            UserAccount? userAccount = await _repository
                .GetUserAccountByEmailAsync(email);

            if (userAccount is null)
                return Either<IError, string>.Error(new AuthenticationError());

            bool isCorrectPassword = _cryptography.VerifyPassword(
                rawPassword: password,
                hashedPassword: userAccount.HashedPassword);

            if (!isCorrectPassword)
                return Either<IError, string>.Error(new AuthenticationError());

            ApplicationUser user = new ApplicationUser(
                userAccountId: userAccount.Id,
                fullName: userAccount.FullName ?? string.Empty,
                email: userAccount.Email,
                phoneNumber: userAccount.PhoneNumber,
                accessGroups: userAccount.GetAccessGroups(),
                permissions: userAccount.GetPermissions(),
                role: userAccount.Role ?? string.Empty,
                refId: userAccount.RefId);

            await _repository.UpdateLastLoginAsync(userAccount.Id);

            string accessToken = _accessTokenProvider.GenerateJsonWebToken(user);

            return Either<IError, string>.Success(accessToken);
        }
        catch (Exception ex)
        {
            _logger.LogError("{msg}, {trace}", ex.Message, ex.StackTrace);
            return Either<IError, string>.Error(new InternalServerError(ex.Message));
        }
    }
}