using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Filters;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

public sealed class UserFilterForm
{
    public string[] AccessGroupOptions = [
        "managed_service",
        "isp_acquisition",
        "permit_and_access"
    ];

    public List<(string Label, bool Value)> StatusOptions =
    [
        ("Active", true),
        ("Inactive", false)
    ];

    public string? Name { get; set; }
    public string? Email { get; set; }
    public List<string> AccessGroupsAll { get; set; } = [];
    public List<string> AccessGroupsAny { get; set; } = [];
    public List<string> Roles { get; set; } = [];
    public bool? Status { get; set; }

    public UserFilter GetFilter()
    {
        return new UserFilter(
            Name: Name,
            Email: Email,
            AccessGroupsAll: AccessGroupsAll.ToArray(),
            AccessGroupsAny: AccessGroupsAny.ToArray(),
            Role: Roles.ToArray(),
            Status: Status);
    }

    public string GetActiveFilterLabel()
    {
        if (!HasFilter())
            return "No filter used";

        int count = GetActiveFilterCount();
        string noun = count == 1 ? "filter" : "filters";

        return $"{count} {noun} applied";
    }

    public bool HasFilter()
    {
        return Name.IsNotEmptyString()
            || Email.IsNotEmptyString()
            || AccessGroupsAll.Count > 0
            || Roles.Count > 0
            || Status is not null;
    }

    public int GetActiveFilterCount()
    {
        int count = 0;

        if (Name.IsNotEmptyString())
            count++;

        if (Email.IsNotEmptyString())
            count++;

        if (AccessGroupsAll.Count > 0)
            count++;

        if (Roles.Count > 0)
            count++;

        if (Status is not null)
            count++;

        return count;
    }

    public List<(string Key, string Label)> GetActiveFilters()
    {
        List<(string, string)> filters = [];

        if (Name.IsNotEmptyString())
            filters.Add(("Name", $"Name: {Name}"));

        if (Email.IsNotEmptyString())
            filters.Add(("Email", $"Email: {Email}"));

        if (AccessGroupsAll.Count > 0)
        {
            filters.Add((
                "AccessGroups",
                $"Access Group: {string.Join(", ", AccessGroupsAll)}"
            ));
        }

        if (Roles.Count > 0)
        {
            filters.Add((
                "Roles",
                $"Role: {string.Join(", ", Roles)}"
            ));
        }

        if (Status is not null)
        {
            filters.Add((
                "Status",
                $"Status: {(Status.Value ? "Active" : "Inactive")}"
            ));
        }

        return filters;
    }
}