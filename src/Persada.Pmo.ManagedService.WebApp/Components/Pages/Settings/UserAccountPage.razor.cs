using Havit.Blazor.Components.Web;
using Havit.Blazor.Components.Web.Bootstrap;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.Settings;

public partial class UserAccountPage : ComponentBase
{
    [Inject] IHxMessengerService Messenger { get; set; } = default!;
    private EditContext _editContext = default!;
    private ChangeUserPasswordForm _PasswordForm = default!;

    protected override void OnInitialized()
    {
        _PasswordForm = new ChangeUserPasswordForm();
        _editContext = new EditContext(_PasswordForm);

        _editContext.OnFieldChanged += (_, __) =>
        {
            _isValid = _editContext.Validate();
            StateHasChanged();
        };
    }

    private async Task ConfirmChangePassword()
    {
        ResetModal();

        Messenger.AddInformation("Success", "Your password has been changed.");
    }
}