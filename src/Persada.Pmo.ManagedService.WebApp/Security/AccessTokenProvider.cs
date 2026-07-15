using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Persada.Pmo.ManagedService.WebApp.Security;

public sealed class AccessTokenProvider
{
    private readonly ILogger<AccessTokenProvider> _logger;
    private readonly AccessTokenOptions _accessTokenOption;

    public AccessTokenProvider(ILogger<AccessTokenProvider> logger,
        IOptions<AccessTokenOptions> option)
    {
        _logger = logger;

        // Disable WS-Federation-style claim
        JwtSecurityTokenHandler.DefaultMapInboundClaims = false;
        _accessTokenOption = option.Value;
    }

    public string GenerateJsonWebToken(ApplicationUser user)
    {
        SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_accessTokenOption.SecretKey));
        SigningCredentials credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
        JwtSecurityToken jwt = new JwtSecurityToken(
            issuer: _accessTokenOption.Issuer,
            audience: _accessTokenOption.Audience,
            expires: DateTime.UtcNow.AddMinutes(_accessTokenOption.Expiry.TotalMinutes),
            claims: GenerateUserClaims(user),
            signingCredentials: credentials
        );

        return handler.WriteToken(jwt);
    }

    public bool ValidateJsonWebToken(string token, out ClaimsPrincipal? principal)
    {
        principal = null;

        JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();

        try
        {
            ClaimsPrincipal validatedPrincipal = tokenHandler.ValidateToken(token: token,
                validationParameters: AccessTokenValidator.GetTokenValidationParameters(_accessTokenOption),
                validatedToken: out SecurityToken validatedToken);

            if (!HasValidSecurityAlgorithm(validatedToken))
            {
                _logger.LogWarning("Invalid token algorithm.");
                return false;
            }

            ClaimsIdentity rawIdentity = (ClaimsIdentity)validatedPrincipal.Identity!;
            ClaimsIdentity newIdentity = new ClaimsIdentity(claims: rawIdentity.Claims,
                authenticationType: "JwtAuth",
                nameType: "name",
                roleType: "role");

            principal = new ClaimsPrincipal(newIdentity);

            return true;
        }
        catch (SecurityTokenException ex)
        {
            _logger.LogWarning(ex, "Token validation failed.");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while validating token.");
            return false;
        }
    }

    private List<Claim> GenerateUserClaims(ApplicationUser user)
    {
        return new List<Claim>
        {
            new Claim("jti", Guid.NewGuid().ToString()),
            new Claim("sub", user.UserAccountId.ToString()),
            new Claim("email", user.Email),
            new Claim("name", user.FullName),
            new Claim("acg", user.AccessGroups ?? string.Empty),
            new Claim("acl", user.Permissions ?? string.Empty),
            new Claim("role", user.Role),
            new Claim("phone", user.PhoneNumber ?? string.Empty),
            new Claim("refid", user.GetRefIdString())
        };
    }

    private static bool HasValidSecurityAlgorithm(SecurityToken securityToken)
    {
        const string securityAlgorithm = SecurityAlgorithms.HmacSha256;

        if (securityToken is not JwtSecurityToken jwtToken)
            return false;

        return jwtToken.Header.Alg.Equals(securityAlgorithm, StringComparison.OrdinalIgnoreCase);
    }
}