using CsvHelper.Configuration;

namespace Persada.Pmo.ManagedService.Core.Models.Parseable;

public sealed class UserParseObject
{
    public Guid Id { get; set; } = default!;
    public required string FullName { get; set; } = default!;
    public required string Role { get; set; } = default!;
    public required string Email { get; set; } = default!;
    public required string Password { get; set; } = default!;
    public required string PhoneNumber { get; set; } = default!;
}

public sealed class UserParseObjectMap : ClassMap<UserParseObject>
{
    public UserParseObjectMap()
    {
        Map(m => m.Id).Name("User Id");
        Map(m => m.FullName).Name("Full Name");
        Map(m => m.Role).Name("Role");
        Map(m => m.Email).Name("Email");
        Map(m => m.Password).Name("Password");
        Map(m => m.PhoneNumber).Name("Phone Number");
    }
}