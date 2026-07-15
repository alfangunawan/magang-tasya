using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Persada.Pmo.ManagedService.Core.Extensions;

namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class DeviceAuditDetailDto
{
    public Guid Id { get; set; }
    public Guid TaskId { get; set; }
    public Guid AuditAreaId { get; set; }
    public string IspName { get; set; } = default!;
    public string AuditArea { get; set; } = default!;

    public string DeviceCategory { get; set; } = default!;
    public string DeviceName { get; set; } = default!;

    public JsonElement AuditDetails { get; set; }

    public double Latitude { get; init; }
    public double Longitude { get; init; }

    public DateTimeOffset CreatedAt { get; set; }
    public Guid CreatedBy { get; set; }

    public string CreatedByName { get; set; } = default!;
    public string CreatedByRole { get; set; } = default!;

    public bool IsOlt => DeviceCategory == "olt";
    public bool IsPole => DeviceCategory == "pole";
    public bool IsOdc => DeviceCategory == "odc";
    public bool IsOdp => DeviceCategory == "odp";
    public bool IsServer => DeviceCategory == "server";
    public bool IsRouter => DeviceCategory == "router";
    public bool IsSwitch => DeviceCategory == "switch";
    public bool IsOther =>!IsOlt && !IsPole && !IsOdc && !IsOdp && !IsServer && !IsRouter && !IsSwitch;

    public DeviceAuditDependencyRowDto[] DeviceDependencies { get; set; } = [];

    public string GetCreatedAt()
        => CreatedAt.ToJakartaTimeFormatted();

    public AuditDetailDto? GetAuditDetails()
    {
        JsonSerializerOptions jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
        };

        return AuditDetails.Deserialize<AuditDetailDto>(jsonOptions);
    }

    public string GetCoordinates()
    {
        string lat = Latitude.ToString("F6", CultureInfo.InvariantCulture);
        string lng = Longitude.ToString("F6", CultureInfo.InvariantCulture);

        return $"{lat}, {lng}";
    }

    public string GetGoogleMapsUrl()
    {
        string lat = Latitude.ToString(CultureInfo.InvariantCulture);
        string lng = Longitude.ToString(CultureInfo.InvariantCulture);

        return $"https://www.google.com/maps?q={lat},{lng}";
    }

    public int GetOdpHomePass()
    {
        if (!IsOdp)
            return 0;

        AuditDetailDto? details = GetAuditDetails();

        if (details is null)
            return 0;

        string? ratio = details.AdditionalInfo.SplitterRatio;

        if (string.IsNullOrWhiteSpace(ratio))
            return 0;

        if (ratio.Contains(':'))
        {
            string[] parts = ratio.Split(':');
            if (parts.Length == 2 && int.TryParse(parts[1], out int result))
                return result;
        }

        if (int.TryParse(ratio, out int value))
            return value;

        return 0;
    }

    public int GetOdpHomeConnect()
    {
        if (!IsOdp)
            return 0;

        AuditDetailDto? details = GetAuditDetails();

        if (details is null)
            return 0;

        string? usedPort = details.AdditionalInfo.PortUsed;

        if (int.TryParse(usedPort, out int result))
            return result;

        return 0;
    }
}

public sealed class DeviceAuditDependencyRowDto
{
    public Guid AuditId { get; set; }
    public DeviceAuditDetailDto Dependency { get; set; } = default!;
}