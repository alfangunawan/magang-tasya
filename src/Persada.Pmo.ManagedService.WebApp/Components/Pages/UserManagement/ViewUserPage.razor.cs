using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web;
using Havit.Blazor.Components.Web.Bootstrap;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;
using Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;
using Persada.Pmo.ManagedService.WebApp.Security;
using Persada.Pmo.ManagedService.Core.Extensions;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.UserManagement;

public partial class ViewUserPage : ComponentBase
{
    [Inject] UserAccountHandler UserAccountHandler { get; init; } = default!;
    [Inject] IHxMessengerService HxMessenger { get; set; } = default!;
    [Inject] IConfiguration Configuration { get; set; } = default!;
    [Inject] WhoIAm WhoIAm { get; set; } = default!;

    private UserFilterForm _filterForm = new();
    private string[] _roles = default!;

    private HxGrid<UserAccount>? _grid;
    private int _pageSize = 5;
    private readonly List<int> _pageSizes = [5, 10, 25];
    private UserAccount? _selectedUserAccount;

    private EditContext _editContext = default!;
    private EditUserForm _editUserAccountForm = default!;
    private string _confirmationText = "";
    private string _newPassword = "";

    private bool _userIsDeveloper = false;

    //TODO: refactor to does not allow self-change
    private bool IsEnabledToEdit()
        => _isChecked;

    protected override async Task OnInitializedAsync()
    {
        _editUserAccountForm = new EditUserForm();
        _editContext = new EditContext(_editUserAccountForm);

        _userIsDeveloper = await WhoIAm.AmIDeveloper();

        _roles = _editUserAccountForm.RoleOptions;
    }

    private async Task<GridDataProviderResult<UserAccount>> GetGridData(
        GridDataProviderRequest<UserAccount> request)
    {
        if (!_userIsDeveloper)
        {
            string[] accessGroups = await WhoIAm.GetMyAccessGroupsAsync();

            _filterForm.AccessGroupsAny = accessGroups.ToList();
            _filterForm.AccessGroupOptions = accessGroups;
        }

        UserFilter filter = _filterForm.GetFilter();

        Either<IError, PagedResult<UserAccount>> result =
            await UserAccountHandler.GetAllUserAccountAsync(
                filter: filter,
                skip: request.StartIndex,
                take: request.Count ?? 0);

        return result.Match(
            onSuccess: pagedResult =>
            {
                return new GridDataProviderResult<UserAccount>
                {
                    Data = pagedResult.Items,
                    TotalCount = pagedResult.TotalCount
                };
            },
            onError: _ => new GridDataProviderResult<UserAccount>
            {
                Data = [],
                TotalCount = 0
            });
    }

    private async Task OnSelectedAccount(UserAccount userAccount)
    {
        _selectedUserAccount = userAccount;

        if (userAccount is null)
            return;

        _editUserAccountForm = new EditUserForm
        {
            Id = userAccount.Id,
            Email = userAccount.Email,
            Role = userAccount.Role,
            AccessGroups = userAccount.AccessGroups.ToList(),
            Permissions = userAccount.Permissions.ToList(),
            FullName = userAccount.FullName,
            PhoneNumber = userAccount.PhoneNumber ?? "",
            Status = userAccount.IsActive
        };

        _editContext = new EditContext(_editUserAccountForm);
    }

    private async Task EditUserAccountAsync()
    {
        UserAccount userAccount = new UserAccount
        {
            Id = _editUserAccountForm.Id,
            Email = _editUserAccountForm.Email,
            AccessGroups = _editUserAccountForm.AccessGroups.ToArray(),
            Permissions = _editUserAccountForm.Permissions.ToArray(),
            Role = _editUserAccountForm.Role,
            FullName = _editUserAccountForm.FullName,
            PhoneNumber = _editUserAccountForm.PhoneNumber,
            IsActive = _editUserAccountForm.Status
        };

        Either<IError, Success> result = await UserAccountHandler
            .UpdateUserAccountAsync(userAccount);

        result.Match(
            onSuccess: async _ =>
            {
                if (_grid is not null)
                    await _grid.RefreshDataAsync();

                HxMessenger.AddInformation("Success", "Data was changed");
            },
            onError: _ =>
            {
                HxMessenger.AddError("Failed", "changes not be successfully");
            }
        );

        await ResetFormAsync();
    }

    private async Task ResetFormAsync()
    {
        if (_editUserModal is not null)
            await _editUserModal.HideAsync();

        _editUserAccountForm = new EditUserForm();
        _editContext = new EditContext(_editUserAccountForm);

        _isChecked = false;
    }

    private async Task OnFilterNameChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterForm.Name = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterEmailChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterForm.Email = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnRolesChangedAsync(IEnumerable<string> roles)
    {
        if (_grid is null)
            return;

        _filterForm.Roles = roles.ToList();
        await _grid.RefreshDataAsync();
    }

    private async Task OnStatusChangedAsync(bool? status)
    {
        if (_grid is null)
            return;

        _filterForm.Status = status;
        await _grid.RefreshDataAsync();
    }

    private async Task OnAccessGroupChangedAsync(IEnumerable<string> accessGroup)
    {
        if (_grid is null)
            return;

        _filterForm.AccessGroupsAll = accessGroup.ToList();
        await _grid.RefreshDataAsync();
    }

    private async Task ResetFilterAsync()
    {
        if (_grid is null)
            return;

        _filterForm = new();
        await _grid.RefreshDataAsync();
    }

    private async Task HandleRecoveryPassword()
    {
        if (_selectedUserAccount is null)
            return;

        if (!string.Equals(_confirmationText, "CONFIRM", StringComparison.Ordinal))
        {
            HxMessenger.AddError("Confirmation Required", "Please type \"CONFIRM\" to proceed with the password reset.");
            return;
        }

        Guid UserId = _selectedUserAccount.Id;

        if (_newPassword.IsEmptyString())
        {
            _newPassword = Configuration["AppConfig:DefaultPassword"]!;
        }

        Either<IError, Success> result = await UserAccountHandler
            .RecoveryPasswordAsync(UserId, _newPassword);

        result.Match(
            onSuccess: async _ =>
            {
                if (_grid is not null)
                    await _grid.RefreshDataAsync();

                HxMessenger.AddInformation("Password Recovery Successful",
                    "A new password has been generated successfully.");

                _confirmationText = string.Empty;
                _newPassword = string.Empty;
            },
            onError: _ =>
            {
                HxMessenger.AddError("Password Recovery Failed",
                    "Unable to reset the password. Please try again.");
            });

        await ResetFormAsync();

        _isChecked = false;

        if (_modalRecoveryPassword is not null)
            await _modalRecoveryPassword.HideAsync();
    }
}