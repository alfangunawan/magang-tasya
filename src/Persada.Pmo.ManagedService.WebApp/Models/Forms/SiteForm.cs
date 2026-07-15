using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class SiteForm
{
    [Required]
    public string Id { get; set; } = default!;

    [Required]
    public string Name { get; set; } = default!;

    [Required]
    public string SiteCategory { get; set; } = default!;
    public string? SiteType { get; set; } = default!;
    public string? TlpId { get; set; } = default!;
    public string? TlpName { get; set; } = default!;
    public string? DaopKai { get; set; } = default!;
    public string? Address { get; set; } = default!;
    public double Latitude { get; set; } = default!;
    public double Longitude { get; set; } = default!;

    [Required]
    public string ClusterId { get; set; } = default!;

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
}