using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web;
using Havit.Blazor.Components.Web.Bootstrap;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.UserManagement;

public partial class CreateUserAccountPage : ComponentBase
{
    [Inject] IConfiguration Configuration { get; init; } = default!;
    [Inject] IHxMessengerService HxMessenger { get; init; } = default!;
    [Inject] UserAccountHandler UserAccountHandler { get; init; } = default!;
    [Inject] IspAcquisitionHandler IspAcquisitionHandler { get; init; } = default!;

    private EditContext _editContext = default!;
    private AddUserForm _newUserAccountForm = default!;
    private IReadOnlyList<IspAcquisition> _ispAcquisition = [];

    protected override async Task OnInitializedAsync()
    {
        ResetForm();
    }

    private async Task AddNewUserAsync()
    {
        _newUserAccountForm.Password ??= Configuration["AppConfig:DefaultPassword"]!;

        NewUserDto newUser = new NewUserDto
        {
            AccessGroups = _newUserAccountForm.AccessGroups.ToArray(),
            Permissions = _newUserAccountForm.Permissions.ToArray(),
            Email = _newUserAccountForm.Email,
            Password = _newUserAccountForm.Password,
            Role = _newUserAccountForm.Role,
            FullName = _newUserAccountForm.FullName,
            PhoneNumber = _newUserAccountForm.PhoneNumber,
            RefId = _newUserAccountForm.IspAcquisition?.Id
        };

        Either<IError, Success> result = await UserAccountHandler
            .AddUserAccountAsync(newUser);

        result.Match(
            onSuccess: _ =>
            {
                HxMessenger.AddInformation("Success", "user was created");
            },
            onError: _ =>
            {
                HxMessenger.AddError("Failed", "user cannot be added");
            }
        );

        ResetForm();
        await ResetModalAsync();
    }

    private async Task GetIspAcquisitionsAsync()
    {
        if (_ispAcquisition.Count > 0)
            return;

        Either<IError, PagedResult<IspAcquisition>> result = await IspAcquisitionHandler.GetIspAcquisitionsAsync(
            filter: IspAcquisitionFilter.CreateEmpty(),
            skip: 0,
            take: int.MaxValue);

        result.Match(
            onSuccess: pagedResult =>
            {
                _ispAcquisition = pagedResult.Items;
            },
            onError: error =>
            { });
    }

    private Task<SearchBoxDataProviderResult<IspAcquisition>> IspAcquisitionsProviderResults(
        SearchBoxDataProviderRequest request)
    {
        IEnumerable<IspAcquisition> query = _ispAcquisition;

        if (!string.IsNullOrWhiteSpace(request.UserInput))
        {
            query = query.Where(isp =>
                isp.IspName.Contains(
                    request.UserInput,
                    StringComparison.OrdinalIgnoreCase));
        }

        List<IspAcquisition> result = query
            .Take(10)
            .ToList();

        return Task.FromResult(
            new SearchBoxDataProviderResult<IspAcquisition>
            {
                Data = result
            });
    }

    private void ResetForm()
    {
        _newUserAccountForm = new AddUserForm();
        _editContext = new EditContext(_newUserAccountForm);
    }

    private async Task ResetModalAsync()
    {
        if (_modalConfirmation is not null)
            await _modalConfirmation.HideAsync();

        _isChecked = false;
    }
}