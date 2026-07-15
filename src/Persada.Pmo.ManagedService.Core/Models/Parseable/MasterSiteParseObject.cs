using System.Globalization;
using CsvHelper.Configuration;

namespace Persada.Pmo.ManagedService.Core.Models.Parseable;

public sealed class MasterSiteParseObject
{
    public string SiteStatus { get; set; } = default!;
    public string SiteId { get; set; } = default!;
    public string SiteName { get; set; } = default!;
    public string SiteCategory { get; set; } = default!;
    public string SiteType { get; set; } = default!;
    public string? TlpId { get; set; }
    public string? TlpName { get; set; }
    public string? TlpOrDaopKai { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string Region { get; set; } = default!;
    // public string ClusterId { get; set; } = default!;
    public string Cluster { get; set; } = default!;
    public string MsManager { get; set; } = default!;
    public string OperationLeaderName { get; set; } = default!;
    public string SpvName { get; set; } = default!;
    public string Fm1Name { get; set; } = default!;
    public string Fm2Name { get; set; } = default!;
}

public sealed class MasterSiteParseObjectMap : ClassMap<MasterSiteParseObject>
{
    public MasterSiteParseObjectMap()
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
        Map(m => m.TlpId).Name("Site TLP Id");
        Map(m => m.TlpName).Name("Site TLP Name");
        Map(m => m.TlpOrDaopKai).Name("TLP / DAOP KAI");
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
        // Map(m => m.ClusterId).Name("Cluster Id");
        Map(m => m.Cluster).Name("Cluster");
        Map(m => m.MsManager).Name("MS Manager");
        Map(m => m.OperationLeaderName).Name("Operation Leader Name");
        Map(m => m.SpvName).Name("SPV Name");
        Map(m => m.Fm1Name).Name("FM_1 Name");
        Map(m => m.Fm2Name).Name("FM_2 Name");
    }
}