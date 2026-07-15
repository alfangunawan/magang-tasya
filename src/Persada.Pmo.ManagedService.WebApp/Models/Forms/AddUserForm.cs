using System.ComponentModel.DataAnnotations;
using Persada.Pmo.ManagedService.Core.Models.Entities;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class AddUserForm : BaseUserForm
{
    public IspAcquisition? IspAcquisition { get; set; }

    // [MinLength(1, ErrorMessage = "Must have at least 1 access group.")]
    public List<string> AccessGroups { get; set; } = [];

    public List<string> Permissions { get; set; } = [];

    [Required(ErrorMessage = "Email address is required.")]
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;

    [Required(ErrorMessage = "Role is required.")]
    public string Role { get; set; } = default!;

    [Required(ErrorMessage = "User full name is required.")]
    public string FullName { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;

    public string GetAccessGroups()
    {
        return string.Join(";", AccessGroups);
    }

    public string GetPermissions()
    {
        return string.Join(";", Permissions);
    }
}
