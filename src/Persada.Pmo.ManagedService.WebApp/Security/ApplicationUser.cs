namespace Persada.Pmo.ManagedService.WebApp.Security;

public sealed class ApplicationUser
{
    public Guid UserAccountId { get; init; }
    public string Email { get; init; }
    public string FullName { get; init; }
    public string? PhoneNumber { get; init; }
    public string? AccessGroups { get; init; }
    public string? Permissions { get; init; }
    public string Role { get; init; }
    public Guid? RefId { get; init; }

    public ApplicationUser(Guid userAccountId,
        string fullName,
        string email,
        string? phoneNumber,
        string? accessGroups,
        string? permissions,
        string role,
        Guid? refId)
    {
        UserAccountId = userAccountId;
        FullName = fullName;
        Email = email;
        PhoneNumber = phoneNumber;
        AccessGroups = accessGroups;
        Permissions = permissions;
        Role = role;
        RefId = refId;
    }

    public string GetRefIdString()
    {
        return RefId is null
            ? string.Empty
            : RefId.Value.ToString();
    }
}