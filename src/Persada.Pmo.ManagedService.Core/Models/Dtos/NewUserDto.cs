namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class NewUserDto
{
    public string[] AccessGroups { get; set; } = [];
    public string[] Permissions { get; set; } = [];
    public required string Email { get; set; } = default!;
    public required string Password { get; set; } = default!;
    public required string Role { get; set; } = default!;
    public required string FullName { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;

    public Guid? RefId { get; set; }
}