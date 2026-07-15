using System.ComponentModel.DataAnnotations;

public sealed class PermitViewForm
{
    [Required(ErrorMessage = "Email wajib diisi.")]
    public string Email { get; set; } = default!;

    [Required(ErrorMessage = "Nomor permit wajib diisi.")]
    public string CheckoutNumber { get; set; } = default!;
}