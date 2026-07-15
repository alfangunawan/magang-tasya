using System.ComponentModel.DataAnnotations;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class SmartLockTokenCheckoutViewForm
{
    [Required(ErrorMessage = "Email wajib diisi.")]
    public string Email { get; set; } = default!;

    [Required(ErrorMessage = "Nomor checkout wajib diisi.")]
    public string CheckoutNumber { get; set; } = default!;
}