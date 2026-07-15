using System.Globalization;
using NetTopologySuite.Geometries;
using Persada.Pmo.ManagedService.Core.Models.Entities;

namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class IspAcquisitionAreaDto
{
    public Guid Id { get; set; }
    public required string Name { get; set; } = default!;
    public string Address { get; set; } = default!;
    public required Point ExactCoordinate { get; set; } = default!;
    public Guid IspAcquisitionId { get; set; }
    public IspAcquisition IspAcquisition { get; set; } = default!;

    public string GetAddress()
    {
        if (string.IsNullOrWhiteSpace(Address))
            return "No address";

        return Address.Trim();
    }

    public string GetCssAddress()
    {
        return string.IsNullOrWhiteSpace(Address)
            ? "no-address"
            : "has-address";
    }

    public string GetCoordinate()
    {
        return $"{ExactCoordinate.Y}, {ExactCoordinate.X}";
    }

    public string GetGoogleMapsUrl()
    {
        var lat = ExactCoordinate.Y.ToString(CultureInfo.InvariantCulture);
        var lng = ExactCoordinate.X.ToString(CultureInfo.InvariantCulture);

        return $"https://www.google.com/maps?q={lat},{lng}";
    }

    public string GetGoogleMapsEmbed()
    {
        var lat = ExactCoordinate.Y.ToString(CultureInfo.InvariantCulture);
        var lng = ExactCoordinate.X.ToString(CultureInfo.InvariantCulture);

        return $"https://www.google.com/maps?q={lat},{lng}&hl=id&z=15&output=embed";
    }
}