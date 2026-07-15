using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace Persada.Pmo.ManagedService.WebApp.Security;

public sealed class CustomAuthenticationStateProvider : AuthenticationStateProvider
{
    private static readonly AuthenticationState _anonymous =
        new AuthenticationState(new ClaimsPrincipal());

    private readonly ILogger<CustomAuthenticationStateProvider> _logger;
    private readonly AccessTokenProvider _accessTokenProvider;
    private readonly CurrentUser _currentUser;
    private readonly CookieStorage _cookieStorage;

    public CustomAuthenticationStateProvider(ILogger<CustomAuthenticationStateProvider> logger,
        AccessTokenProvider accessTokenProvider,
        CurrentUser currentUser,
        CookieStorage cookieStorage)
    {
        _logger = logger;
        _accessTokenProvider = accessTokenProvider;
        _cookieStorage = cookieStorage;
        _currentUser = currentUser;

        // Disable WS-Federation-style claim
        JwtSecurityTokenHandler.DefaultMapInboundClaims = false;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            string? token = _cookieStorage.GetToken();

            if (token is null)
                return _anonymous;

            if (_accessTokenProvider.ValidateJsonWebToken(token, out ClaimsPrincipal? principal)
                && principal != null)
            {
                _currentUser.SetCurrentUser(principal);

                return new AuthenticationState(principal);
            }

            return _anonymous;
        }
        catch (Exception)
        {
            return _anonymous;
        }
    }

    public void NotifyUserAuthentication()
    {
        Task<AuthenticationState> authStateTask = GetAuthenticationStateAsync();
        NotifyAuthenticationStateChanged(authStateTask);
    }

    public void NotifyUserLogout()
    {
        Task<AuthenticationState> authStateTask = Task.FromResult(_anonymous);
        NotifyAuthenticationStateChanged(authStateTask);
    }
}
