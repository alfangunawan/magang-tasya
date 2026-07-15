using System.Globalization;
using System.Text.RegularExpressions;
using Persada.Pmo.ManagedService.Core.Extensions;

namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class TaskDetailDto
{
    public Guid Id { get; set; }
    public string TaskType { get; set; } = default!;

    // polymorphic association
    public string? SiteId { get; set; }
    public Guid? IspAcquisitionAreaId { get; set; }

    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string Priority { get; set; } = default!;
    public string Status { get; set; } = default!;
    public DateOnly DueDate { get; set; }
    public string? SpecialInstructions { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public Guid? AssignedBy { get; set; }
    public string? AssignedByFullName { get; set; }

    public Guid[] AssignedTo { get; set; } = [];
    public Guid[] DelegatedSpvTo { get; set; } = [];

    // unified polymorphic coordinate
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    // preventive maintenance
    public string? SiteName { get; set; }
    public string? SiteCategory { get; set; }
    public string? SiteType { get; set; }
    public string? ClusterName { get; set; }
    public string? Region { get; set; }
    public IReadOnlyList<PmSectionDto> PmSections { get; set; } = [];

    // audit isp acquisition
    public IReadOnlyList<DeviceAuditDetailDto> DeviceAudits { get; set; } = [];
    public string? IspName { get; set; }
    public string? IspAcquisitionAreaName { get; set; }

    public bool IsPmTask
        => TaskType.StartsWith("preventive_maintenance");

    public bool IsAuditIspTask
        => TaskType == "audit_isp_acquisition";

    public bool IsTaskPending => Status == "pending";
    public bool IsTaskInProgress => Status == "in_progress";
    public bool IsTaskCompleted => Status == "completed";
    public bool IsTaskCancelled => Status == "cancelled";

    public DateTimeOffset? GetEarliestSubmissionAt()
    {
        return PmSections
            .Select(pm => (DateTimeOffset?)pm.CreatedAt)
            .OrderBy(x => x)
            .FirstOrDefault();
    }

    public string GetAssignedToString(Dictionary<Guid, string> siteMembers)
    {
        if (AssignedTo == null || AssignedTo.Length == 0)
            return string.Empty;

        return string.Join(", ", AssignedTo
            .Where(id => siteMembers.ContainsKey(id))
            .Select(id => siteMembers[id]));
    }

    public string GetAssignedToStringWithNumber(Dictionary<Guid, string> siteMembers)
    {
        if (AssignedTo == null || AssignedTo.Length == 0)
            return string.Empty;

        List<string> names = AssignedTo
            .Where(id => siteMembers.ContainsKey(id))
            .Select(id => siteMembers[id])
            .ToList();

        return string.Join("\n", names.Select((name, index) => $"{index + 1}. {name}"));
    }

    public string GetDelegatedSpvToString(Dictionary<Guid, string> siteMembers)
    {
        if (DelegatedSpvTo == null || DelegatedSpvTo.Length == 0)
            return string.Empty;

        return string.Join(", ", DelegatedSpvTo
            .Where(id => siteMembers.ContainsKey(id))
            .Select(id => siteMembers[id]));
    }

    public string GetCreatedAt()
    {
        return CreatedAt.ToJakartaTime().ToString("dd MMM yyyy HH:mm");
    }

    public string GetRangeDate()
    {
        return $"Started At {StartedAt?.ToString("dd/MMM/yyyy") ?? "(not specified)"} and Completed At {CompletedAt?.ToString("dd/MMM/yyyy") ?? "(not specified)"}";
    }

    // TODO: merge GetRangeDate methods
    public string GetRangeDateSimply()
    {
        return $"{StartedAt?.ToString("dd/MMM/yyyy") ?? "(not specified)"} until {CompletedAt?.ToString("dd/MMM/yyyy") ?? "(not specified)"}";
    }

    public string GetFormatCycle()
    {
        Match match = Regex.Match(TaskType, @"\d+$");

        if (match.Success)
        {
            int number = int.Parse(match.Value);
            string unit = number == 1 ? "Month" : "Months";

            return $"Cycle {number} {unit}";
        }

        return TaskType;
    }

    public string GetCoordinate()
    {
        return $"{Latitude:F8}, {Longitude:F8}";
    }

    public string GetGoogleMapsUrl()
    {
        var lat = Latitude.ToString(CultureInfo.InvariantCulture);
        var lng = Longitude.ToString(CultureInfo.InvariantCulture);

        return $"https://www.google.com/maps?q={lat},{lng}";
    }

    public string GetGoogleMapsEmbed()
    {
        var lat = Latitude.ToString(CultureInfo.InvariantCulture);
        var lng = Longitude.ToString(CultureInfo.InvariantCulture);

        return $"https://www.google.com/maps?q={lat},{lng}&hl=id&z=15&output=embed";
    }

    public int GetTotalHomePass()
    {
        if (DeviceAudits == null || DeviceAudits.Count == 0)
            return 0;

        return DeviceAudits
            .Where(x => x.IsOdp)
            .Sum(x => x.GetOdpHomePass());
    }

    public int GetTotalHomeConnect()
    {
        if (DeviceAudits == null || DeviceAudits.Count == 0)
            return 0;

        return DeviceAudits
            .Where(x => x.IsOdp)
            .Sum(x => x.GetOdpHomeConnect());
    }
}