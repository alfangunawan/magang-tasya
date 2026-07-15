using System.ComponentModel.DataAnnotations;
using System.Globalization;
using NetTopologySuite.Geometries;
using Persada.Pmo.ManagedService.Core.Models.Entities;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class IspAcquisitionAreaForm
{
    public IspAcquisition IspAcquisition { get; set; } = default!;

    [Required(ErrorMessage = "Area name is required.")]
    public string AreaName { get; set; } = default!;
    public string Address { get; set; } = default!;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public Guid IspAcquisitionId { get; set; }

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

    public IspAcquisitionArea GetIspAcquisitionArea(Guid AreaId)
    {
        return new IspAcquisitionArea
        {
            Id = AreaId,
            Name = AreaName,
            Address = Address,
            ExactCoordinate = new Point(Longitude, Latitude)
            {
                SRID = 4326
            },
            IspAcquisitionId = IspAcquisitionId
        };
    }
}