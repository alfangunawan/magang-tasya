using System.ComponentModel.DataAnnotations;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class LoginForm
{
    [Required(ErrorMessage = "Email is required.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    public string? Password { get; set; }
}