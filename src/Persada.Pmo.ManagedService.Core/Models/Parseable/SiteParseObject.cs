using System.Globalization;
using CsvHelper.Configuration;

namespace Persada.Pmo.ManagedService.Core.Models.Parseable;

public sealed class SiteParseObject : ClassMap<SiteParseObject>
{
    public string SiteStatus { get; set; } = default!;
    public string SiteId { get; set; } = default!;
    public string SiteName { get; set; } = default!;
    public string SiteCategory { get; set; } = default!;
    public string SiteType { get; set; } = default!;
    public string? TlpId { get; set; }
    public string? TlpName { get; set; }
    public string? DaopKai { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string Region { get; set; } = default!;
    public string Cluster { get; set; } = default!;
}

public sealed class SiteParseObjectMap : ClassMap<SiteParseObject>
{
    public SiteParseObjectMap()
    {
        Map(m => m.SiteStatus).Convert(args =>
        {
            var raw = args.Row.GetField("Site Status");

            if (string.Equals(raw, "On Air", StringComparison.OrdinalIgnoreCase))
                return "online";

            return "tbd";
        });
        Map(m => m.SiteId).Name("Site Id");
        Map(m => m.SiteName).Name("Site Name");
        Map(m => m.SiteCategory).Name("Site Category");
        Map(m => m.SiteType).Name("Site Type");
        Map(m => m.TlpId).Name("TLP Id");
        Map(m => m.TlpName).Name("TLP Name");
        Map(m => m.DaopKai).Name("DAOP KAI");
        Map(m => m.Latitude).Convert(args =>
            decimal.Parse(
                args.Row.GetField("Latitude") ?? "0",
                NumberStyles.Any,
                CultureInfo.InvariantCulture));

        Map(m => m.Longitude).Convert(args =>
            decimal.Parse(
                args.Row.GetField("Longitude") ?? "0",
                NumberStyles.Any,
                CultureInfo.InvariantCulture));
        Map(m => m.Region).Name("Region");
        Map(m => m.Cluster).Name("Cluster");
    }
}