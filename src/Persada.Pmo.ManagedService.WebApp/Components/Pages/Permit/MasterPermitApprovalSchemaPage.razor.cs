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
using Persada.Pmo.ManagedService.WebApp.Models.Forms;
using Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.Permit;

public partial class MasterPermitApprovalSchemaPage : ComponentBase
{
    [Inject] ILogger<MasterPermitApprovalSchemaPage> Logger { get; init; } = default!;
    [Inject] IHxMessengerService HxMessenger { get; init; } = default!;
    [Inject] SitePermitHandler PermitHandler { get; init; } = default!;
    [Inject] UserAccountHandler UserAccountHandler { get; init; } = default!;

    private HxGrid<SitePermitApprovalSchemaDetailDto>? _grid;
    private int _pageSize = 8;
    private IReadOnlyList<int> _pageSizes = [8, 15, 25];
    private SitePermitApprovalSchemaDetailDto? _selectedApproval;
    private IReadOnlyList<UserAccount>? _userAccountOptions;

    private EditContext? _editContext;
    private PermitApprovalSchemaForm _permitApprovalSchemaForm = new();

    private void SetApproval(int index, Guid? value)
        => _permitApprovalSchemaForm.SetApproval(index, value);

    protected override async Task OnInitializedAsync()
    {   
        await GetUserAccountOptions();

        ResetForm();
    }

    private async Task<GridDataProviderResult<SitePermitApprovalSchemaDetailDto>> GetGridDataAsync(
        GridDataProviderRequest<SitePermitApprovalSchemaDetailDto> request)
    {
        Either<IError, IReadOnlyList<SitePermitApprovalSchemaDetailDto>> result = await PermitHandler
            .GetSitePermitApprovalSchemaDetailsAsync();

        return result.Match(
        onSuccess: schema =>
        {
            List<SitePermitApprovalSchemaDetailDto> data = schema
                .Skip(request.StartIndex)
                .Take(request.Count ?? int.MaxValue)
                .ToList();

            return new GridDataProviderResult<SitePermitApprovalSchemaDetailDto>
            {
                Data = data,
                TotalCount = schema.Count
            };
        },
        onError: _ => new GridDataProviderResult<SitePermitApprovalSchemaDetailDto>
        {
            Data = [],
            TotalCount = 0
        });
    }

    private async Task OnSelectedApprovalAsync(SitePermitApprovalSchemaDetailDto value)
    {
        _selectedApproval = value;

        await ShowModalUpdate();
    }

    private void ResetForm()
    {
        _permitApprovalSchemaForm = new PermitApprovalSchemaForm();
        _editContext = new EditContext(_permitApprovalSchemaForm);
    }

    private async Task GetUserAccountOptions()
    {
        UserFilterForm form = new UserFilterForm
        {
            Roles =
            [
                "developer",
                "manager",
                "admin"
            ]
        };
        UserFilter filter = form.GetFilter();

        Either<IError, PagedResult<UserAccount>> result = await UserAccountHandler
            .GetAllUserAccountAsync(
                filter: filter,
                skip: 0,
                take: int.MaxValue);

        result.Match(
            onSuccess: pagedResult =>
            {
                _userAccountOptions = pagedResult.Items;
            },
            onError: _ =>
            {
                _userAccountOptions = [];
            }
        );
    }

    private async Task OnChangeApprovalLineAsync()
    {
        if (_editContext is null || !_editContext.Validate())
            return;

        SitePermitApprovalSchema editedSchema = _permitApprovalSchemaForm.CreateSitePermitApprovalSchema();

        Either<IError, Success> result = await PermitHandler
            .EditSitePermitApprovalSchemasAsync(editedSchema);

        result.Match(
            onSuccess: async _ =>
            {
                await RefreshGridDataAsync();

                HxMessenger.AddInformation("Success","Permit approval line has been changed.");
            },
            onError: error =>
            {
                
            });

        await HideModalUpdate();
    }

    private async Task RefreshGridDataAsync()
    {
        if(_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task OnSuccessCreation()
    {
        await RefreshGridDataAsync();

        _createNewApprovalLineView = false;
    }
}