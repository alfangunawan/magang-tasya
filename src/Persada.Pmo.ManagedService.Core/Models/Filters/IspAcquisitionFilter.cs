namespace Persada.Pmo.ManagedService.Core.Models.Filters;

public record IspAcquisitionFilter(
    string? IspName,
    string? ContactName)
{
    public static IspAcquisitionFilter CreateEmpty()
        => new IspAcquisitionFilter(null, null);
};
