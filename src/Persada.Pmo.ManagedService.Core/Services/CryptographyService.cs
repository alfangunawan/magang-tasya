namespace Persada.Pmo.ManagedService.Core.Services;

public sealed class CryptographyService
{
    private const int WorkFactor = 10;

    public string HashPassword(string rawPassword)
        => BCrypt.Net.BCrypt.HashPassword(rawPassword, WorkFactor, enhancedEntropy: true);

    public bool VerifyPassword(string rawPassword, string hashedPassword)
        => BCrypt.Net.BCrypt.Verify(rawPassword, hashedPassword, enhancedEntropy: true);
}