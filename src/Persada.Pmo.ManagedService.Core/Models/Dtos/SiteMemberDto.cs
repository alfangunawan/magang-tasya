namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class SiteMemberDto
{
    public Guid? Id { get; set; }
    public string FullName { get; set; } = default!;
    public string Role { get; set; } = default!;
    public string? PhoneNumber { get; set; }
}