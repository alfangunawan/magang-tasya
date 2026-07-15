using Persada.Pmo.ManagedService.Core.Models.Filters;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

public sealed class IspAcquisitionFilterForm
{
    public string? IspName { get; set; }
    public string? ContactName { get; set; }

    public IspAcquisitionFilter GetIspAcquisitionFilter()
    {
        return new IspAcquisitionFilter(
            IspName: IspName,
            ContactName: ContactName);
    }
}