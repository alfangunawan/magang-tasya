namespace Persada.Pmo.ManagedService.Core.Models.Filters;

public record SiteFilter(
    string? SiteId,
    string? SiteName,
    string? SiteCategory,
    string? SiteType,
    string? SiteStatus,
    string? ClusterId,
    string? Region)
{
    public static SiteFilter CreateEmpty()
        => new SiteFilter(null, null, null, null, null, null, null);

    public static SiteFilter FilterOnlySiteId(string siteId)
        => new SiteFilter(siteId, null, null, null, null, null, null);
};