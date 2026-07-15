using System.ComponentModel.DataAnnotations;
using Persada.Pmo.ManagedService.Core.Models.Entities;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class IspAcquisitionForm
{
    [Required(ErrorMessage = "ISP name is required.")]
    public string IspName { get; set; } = default!;
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactAddress { get; set; }
    public bool IsActive { get; set; } = true;

    public IspAcquisition GetIspAcquisition(Guid IspId)
    {
        return new IspAcquisition
        {
            Id = IspId,
            IspName = IspName,
            ContactName = ContactName,
            ContactPhone = ContactPhone,
            ContactEmail = ContactEmail,
            ContactAddress = ContactAddress,
            IsActive = IsActive
        };
    }
}