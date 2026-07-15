namespace Persada.Pmo.ManagedService.Core.Models.Filters;

public record UserFilter(
    string? Name,
    string? Email,
    string[] AccessGroupsAll,
    string[] AccessGroupsAny,
    string[] Role,
    bool? Status)
{
    public static UserFilter CreateEmpty()
        => new UserFilter(null, null, [], [], [], null);
}