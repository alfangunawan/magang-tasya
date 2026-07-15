using System.Globalization;
using NetTopologySuite.Geometries;
using Persada.Pmo.ManagedService.Core.Models.Entities;

namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class SiteDetailDto
{
    public string SiteId { get; init; } = default!;
    public string SiteName { get; init; } = default!;
    public string SiteCategory { get; init; } = default!;
    public string? SiteType { get; init; }
    public string SiteStatus { get; init; } = default!;

    public string? TlpId { get; init; }
    public string? TlpName { get; init; }

    public string? DaopKai { get; init; }
    public string? Address { get; init; }

    public double Latitude { get; init; }
    public double Longitude { get; init; }

    public string ClusterId { get; init; } = default!;
    public string ClusterName { get; init; } = default!;
    public string Region { get; init; } = default!;

    public Guid SiteManagerId { get; init; }
    public string? SiteManagerName { get; init; }

    public Guid OpsLeaderId { get; init; }
    public string? OpsLeaderName { get; init; }

    public Guid SpvId { get; init; }
    public string? SpvName { get; init; }

    public Guid Fm1Id { get; init; }
    public string? Fm1Name { get; init; }

    public Guid Fm2Id { get; init; }
    public string? Fm2Name { get; init; }

    public Site AsSite()
    {
        return new Site
        {
            Id = SiteId,
            Name = SiteName,
            SiteCategory = SiteCategory,
            SiteType = SiteType,
            Status = SiteStatus,
            TlpId = TlpId,
            TlpName = TlpName,
            DaopKai = DaopKai,
            Address = Address,
            ExactCoordinate = new Point(
                (double)Longitude,
                (double)Latitude)
                { SRID = 4326 },
            ClusterId = ClusterId
        };

    }

    public string GetName(string? name)
    {
        return name is not null ? name : "-";
    }

    public string GetCoordinate()
    {
        return $"{Latitude:F8}, {Longitude:F8}";
    }

    public string GetSiteStatusToString()
    {
        return SiteStatus switch
        {
            "online" => "Active",
            "offline" => "Inactive",
            _ => "To be Determined"
        };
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
}