namespace Persada.Pmo.ManagedService.Core.Models.Entities;

public sealed class UserAccount
{
    public Guid Id { get; set; }
    public string Email { get; set; } = default!;
    public string HashedPassword { get; set; } = default!;
    public string Role { get; set; } = default!;
    public string[] AccessGroups { get; set; } = [];
    public string[] Permissions { get; set; } = [];
    public string FullName { get; set; } = default!;
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? LastLoggedAt { get; set; }

    public Guid? RefId { get; set; } = default!;

    public string GetAccessGroups()
    {
        return string.Join(";", AccessGroups);
    }

    public string GetPermissions()
    {
        return string.Join(";", Permissions);
    }
}