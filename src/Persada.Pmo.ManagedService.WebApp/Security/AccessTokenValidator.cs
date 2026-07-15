using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Persada.Pmo.ManagedService.WebApp.Security;

public static class AccessTokenValidator
{
    public static TokenValidationParameters GetTokenValidationParameters(AccessTokenOptions accessTokenOptions)
    {
        return new TokenValidationParameters
        {
            ValidIssuer = accessTokenOptions.Issuer,
            ValidAudience = accessTokenOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8
                .GetBytes(accessTokenOptions.SecretKey)),
            ValidateIssuer = true,
            ValidateAudience = true,
            RequireSignedTokens = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    }
}
