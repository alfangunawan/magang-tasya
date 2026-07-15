using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web;
using Havit.Blazor.Components.Web.Bootstrap;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.UserProfile;

public partial class UserProfilePage : ComponentBase
{
    [Inject] IHxMessengerService HxMessenger { get; set; } = default!;
    [Inject] UserAccountHandler UserAccountHandler { get; set; } = default!;

    private EditContext _editContext = default!;
    private ChangeUserPasswordForm _PasswordForm = default!;

    protected override async Task OnInitializedAsync()
    {
        _email = await WhoIAm.GetMyEmailAsync();

        await GetUserAccountAsync();

        ResetForm();

        _editContext.OnFieldChanged += (_, __) =>
        {
            _isValid = _editContext.Validate();
            StateHasChanged();
        };
    }

    private async Task GetUserAccountAsync()
    {
        if(_email is null)
            return;

        Either<IError, UserAccount> result = await userAccountHandler
                .GetUserAccountByEmailAsync(_email);

        result.Match(
            onSuccess: userAccount => {
                _userAccount = userAccount;
            },
            onError: _ =>
            {

            }
        );
    }

    private async Task ConfirmChangePasswordAsync()
    {
        if (_editContext is null || !_editContext.Validate())
            return;

        _isLoading = true;

        Either<IError, Success> result = await UserAccountHandler
            .ChangePasswordAsync(
                userAccountId: _userAccount.Id,
                currentPassword: _PasswordForm.CurrentPassword!,
                newPassword: _PasswordForm.NewPassword!);

        result.Match(
            onSuccess: _ =>
            {
                ResetModal();

                HxMessenger.AddInformation("Success", "Your password has been changed.");
            },
            onError: _ =>
            {
                HxMessenger.AddError("Failed", _.Detail);
            }
        );

        _isLoading = false;
    }

    private void ResetForm()
    {
        _PasswordForm = new ChangeUserPasswordForm();
        _editContext = new EditContext(_PasswordForm);
    }
}