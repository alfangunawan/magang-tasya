using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web;
using Havit.Blazor.Components.Web.Bootstrap;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;
using Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.AuditIspAcquisition.TabPanels;

public partial class IspAcquisitionTabPanel : ComponentBase
{
    [Parameter] public EventCallback OnIspCreated { get; set; }

    [Inject] IspAcquisitionHandler IspAcquisitionHandler { get; set; } = default!;
    [Inject] IHxMessengerService Messenger { get; set; } = default!;

    private IspAcquisitionForm _CreateIspAcquisitionForm = new();
    private EditContext _editContextCreateIsp = default!;

    private IspAcquisitionForm _editIspAcquisitionForm = new();
    private EditContext _editContextEditIsp = default!;

    private IspAcquisition? _selectedIspAcquisition;
    private IReadOnlyList<IspAcquisitionArea>? _areaOfSelectedIsp;
    private IspAcquisitionArea? _selectedArea;
    private IspAcquisitionFilterForm _filterForm = new();

    private int _pageSize = 5;
    private readonly List<int> _pageSizes = [5, 10, 25];

    protected override async Task OnInitializedAsync()
    {
        ResetCreateForm();
        await ResetFilterAsync();
    }

    private async Task<GridDataProviderResult<IspAcquisition>> GetIspGridData(
        GridDataProviderRequest<IspAcquisition> request)
    {
        IspAcquisitionFilter filter = _filterForm.GetIspAcquisitionFilter();

        Either<IError, PagedResult<IspAcquisition>> result =
            await IspAcquisitionHandler.GetIspAcquisitionsAsync(
                filter: filter,
                skip: request.StartIndex,
                take: request.Count ?? 0);

        return result.Match(
            onSuccess: pagedResult =>
            {
                return new GridDataProviderResult<IspAcquisition>
                {
                    Data = pagedResult.Items,
                    TotalCount = pagedResult.TotalCount
                };

            },
            onError: _ => new GridDataProviderResult<IspAcquisition>
            {
                Data = [],
                TotalCount = 0
            });
    }

    private async Task OnSelectedIspAcquisition(IspAcquisition value)
    {
        if (value is null)
        {
            _selectedIspAcquisition = null;
            return;
        }

        _selectedIspAcquisition = value;

        Either<IError, IReadOnlyList<IspAcquisitionArea>> result = await IspAcquisitionHandler
            .GetIspAcquisitionAreasAsync(ispId: _selectedIspAcquisition.Id);

        result.Match(
            onSuccess: areas =>
            {
                _areaOfSelectedIsp = areas;
            },
            onError: error =>
            {
                Messenger.AddError("Error", "Failed to load ISP areas");
                _areaOfSelectedIsp = [];
            }
        );
    }

    private async Task EditIspInfoAsync()
    {
        

        if(_selectedIspAcquisition is null)
            return;

        IspAcquisition ispAcquisition = _editIspAcquisitionForm
            .GetIspAcquisition(_selectedIspAcquisition.Id);

        Either<IError, Success> result = await IspAcquisitionHandler
            .UpdateIspAcquisitionInfoAsync(ispAcquisition);

        result.Match(
            onSuccess: async _ =>
            {
                Messenger.AddInformation("Success", "ISP info successfully changed.");
            
                if(_modalEditInfo is not null)
                    await _modalEditInfo.HideAsync();

                ResetEditForm();
                _selectedIspAcquisition = null;

                if(_grid is not null)
                    await _grid.RefreshDataAsync();
            },
            onError: _ =>
            {
                Messenger.AddError("Failed", "ISP info failed to change.");
            }
        );
    }

    private async Task OnSearchIspChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterForm.IspName = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnSearchContactChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterForm.ContactName = value;
        await _grid.RefreshDataAsync();
    }

    private async Task CreateIspAcquisitionAsync()
    {
        IspAcquisition ispAcquisition = new IspAcquisition
        {
            IspName = _CreateIspAcquisitionForm.IspName,
            ContactName = _CreateIspAcquisitionForm.ContactName,
            ContactPhone = _CreateIspAcquisitionForm.ContactPhone,
            ContactEmail = _CreateIspAcquisitionForm.ContactEmail,
            ContactAddress = _CreateIspAcquisitionForm.ContactAddress
        };

        Either<IError, Success> result = await IspAcquisitionHandler
            .AddIspAcquisitionAsync(ispAcquisition);

        if (_modalConfirmation is not null)
            await _modalConfirmation.HideAsync();

        result.Match(
            onSuccess: async _ =>
            {
                if (_grid is not null)
                    await _grid.RefreshDataAsync();

                await OnIspCreated.InvokeAsync();

                Messenger.AddInformation("Success", "ISP added");

                _formCreate = false;
                ResetCreateForm();

                StateHasChanged();
            },
            onError: _ =>
            {
                Messenger.AddError("Failed", "ISP cannot be add");
            });
    }

    private void ResetCreateForm()
    {
        _CreateIspAcquisitionForm = new IspAcquisitionForm();
        _editContextCreateIsp = new EditContext(_CreateIspAcquisitionForm);
        _isConsent = false;
    }

    private async Task ResetFilterAsync()
    {
        _filterForm = new();

        if (_grid is not null)
            await _grid.RefreshDataAsync();

        if (_modalFilter is not null)
            await _modalFilter.HideAsync();
    }

    private async Task ViewAreaAsync(IspAcquisitionArea area)
    {
        if (_modalViewArea is null)
            return;

        _selectedArea = area;
        await _modalViewArea.ShowAsync();
    }

    private void ResetEditForm()
    {
        _editIspAcquisitionForm = new IspAcquisitionForm();
        _editContextEditIsp = new EditContext(_editIspAcquisitionForm);
    }
}