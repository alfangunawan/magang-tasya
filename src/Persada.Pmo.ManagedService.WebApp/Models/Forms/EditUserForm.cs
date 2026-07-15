using System.ComponentModel.DataAnnotations;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class EditUserForm : BaseUserForm
{
    [Required(ErrorMessage = "Id is required.")]
    public Guid Id { get; set; } = default!;

    [Required(ErrorMessage = "Please enter an email address.")]
    public string Email { get; set; } = default!;
    public string HashedPassword { get; set; } = default!;

    // [MinLength(1, ErrorMessage = "Must have at least 1 access group.")]
    public List<string> AccessGroups { get; set; } = [];

    public List<string> Permissions { get; set; } = [];

    [Required(ErrorMessage = "A role must be selected.")]
    public string Role { get; set; } = default!;

    [Required(ErrorMessage = "Please enter a full name.")]
    public string FullName { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public bool Status { get; set; } = default!;

    public string GetAccessGroups()
    {
        return string.Join(";", AccessGroups);
    }

    public string GetPermissions()
    {
        return string.Join(";", Permissions);
    }
}