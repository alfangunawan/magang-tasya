using System.ComponentModel.DataAnnotations;
using Persada.Pmo.ManagedService.WebApp.Common.Constants;
using SimplyValidate = AliasTopan.SimplyValidate.DataAnnotations;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class ChangeUserPasswordForm
{
    [Required(ErrorMessage = "Current password is required.")]
    public string? CurrentPassword { get; set; } = default!;

    [Required(ErrorMessage = "New password is required.")]
    [RegularExpression(RegexPattern.Password,
        ErrorMessage = "Password must include at least 1 number, 1 special character, and be 8 characters or longer.")]
    public string? NewPassword { get; set; }

    [Required(ErrorMessage = "Confirm password is required.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]

    public string? ConfirmPassword { get; set; }

    [SimplyValidate.MustBeTrue(ErrorMessage = "Your new password cannot be the same as your old password.")]
    public bool IsProperNewPassword => IsEligibleNewPassword();

    public bool IsEligibleNewPassword()
    {
        // bypass empty
        if (string.IsNullOrWhiteSpace(CurrentPassword) || string.IsNullOrWhiteSpace(NewPassword))
            return true;

        return NewPassword == ConfirmPassword
            && NewPassword != CurrentPassword;
    }
}