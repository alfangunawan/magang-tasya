using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web.Bootstrap;
using Havit.Blazor.Components.Web;
using NetTopologySuite.Geometries;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Filters;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.AuditIspAcquisition.TabPanels;

public partial class IspAcquisitionAreaTabPanel : ComponentBase
{
    [Inject] IspAcquisitionHandler IspAcquisitionHandler { get; set; } = default!;
    [Inject] IHxMessengerService Messenger { get; set; } = default!;

    private IspAcquisitionAreaForm _createIspAcquisitionAreaForm = new();
    private EditContext _editContextCreateIspArea = default!;

    private IspAcquisitionAreaForm _editIspAcquisitionAreaForm = new();
    private EditContext _editContextEditIspArea = default!;

    private IReadOnlyList<IspAcquisition> _ispAcquisitions = [];
    private IspAcquisitionAreaDto? _selectedIspAcquisitionArea;
    private string? _filterAreaName;
    private string? _filterIspName;

    private int _pageSize = 5;
    private readonly List<int> _pageSizes = [5, 10, 25];

    protected override async Task OnInitializedAsync()
    {
        ResetCreateForm();

        await RefreshIspAcquisitionsAsync();
    }

    private async Task<GridDataProviderResult<IspAcquisitionAreaDto>> GetAreaGridData(
        GridDataProviderRequest<IspAcquisitionAreaDto> request)
    {
        IspAcquisitionAreaFilter filter = new IspAcquisitionAreaFilter(
            AreaName: _filterAreaName,
            IspName: _filterIspName);

        Either<IError, PagedResult<IspAcquisitionAreaDto>> result =
            await IspAcquisitionHandler.GetIspAcquisitionAreasAsync(
                filter: filter,
                skip: request.StartIndex,
                take: request.Count ?? 0);

        return result.Match(
            onSuccess: pagedResult =>
            {
                return new GridDataProviderResult<IspAcquisitionAreaDto>
                {
                    Data = pagedResult.Items,
                    TotalCount = pagedResult.TotalCount
                };

            },
            onError: _ => new GridDataProviderResult<IspAcquisitionAreaDto>
            {
                Data = [],
                TotalCount = 0
            });
    }

    private Task<SearchBoxDataProviderResult<IspAcquisition>> ProvideSearchResults(
        SearchBoxDataProviderRequest request)
    {
        IEnumerable<IspAcquisition> query = _ispAcquisitions;

        if (!string.IsNullOrWhiteSpace(request.UserInput))
        {
            query = query.Where(isp =>
                isp.IspName.Contains(
                    request.UserInput,
                    StringComparison.OrdinalIgnoreCase));
        }

        List<IspAcquisition> result = query.Take(10).ToList();

        return Task.FromResult(new SearchBoxDataProviderResult<IspAcquisition>
        {
            Data = result
        });
    }

    private void OnSelectedIspAcquisitionArea(IspAcquisitionAreaDto value)
    {
        _selectedIspAcquisitionArea = value;
    }

    private async Task OnSelectedIspAcquisitionCreateFormAsync(IspAcquisition ispAcquisition)
    {
        _createIspAcquisitionAreaForm.IspAcquisition = ispAcquisition;
    }

    private async Task CreateIspAcquisitionAreaAsync()
    {
        if (_createIspAcquisitionAreaForm.IspAcquisition is null)
            return;

        _createIspAcquisitionAreaForm.IspAcquisitionId = _createIspAcquisitionAreaForm.IspAcquisition.Id;

        IspAcquisitionArea ispAcquisitionArea = new IspAcquisitionArea
        {
            Name = _createIspAcquisitionAreaForm.AreaName,
            Address = _createIspAcquisitionAreaForm.Address,
            ExactCoordinate = new Point(
                (double)_createIspAcquisitionAreaForm.Longitude,
                (double)_createIspAcquisitionAreaForm.Latitude)
            { SRID = 4326 },
            IspAcquisitionId = _createIspAcquisitionAreaForm.IspAcquisitionId
        };

        Either<IError, Success> result = await IspAcquisitionHandler
            .AddIspAcquisitionAreaAsync(ispAcquisitionArea);

        result.Match(
            onSuccess: async _ =>
            {
                if (_grid is not null)
                    await _grid.RefreshDataAsync();

                Messenger.AddInformation("Success", "Area Added");
                _formCreate = false;

                ResetCreateForm();
                StateHasChanged();
            },
            onError: _ =>
            {
                Messenger.AddError("Failed", "Area cannot be added");
            });

        await ResetModalAsync();
    }

    private void ResetCreateForm()
    {
        _createIspAcquisitionAreaForm = new IspAcquisitionAreaForm();
        _editContextCreateIspArea = new EditContext(_createIspAcquisitionAreaForm);
        _isConsent = false;
    }

    private void ResetEditForm()
    {
        _editIspAcquisitionAreaForm = new IspAcquisitionAreaForm();
        _editContextEditIspArea = new EditContext(_editIspAcquisitionAreaForm);
        _isConsent = false;
    }

    private async Task ResetModalAsync()
    {
        if (_modalConfirmation is null)
            return;

        _isConsent = false;
        await _modalConfirmation.HideAsync();
    }

    private async Task OnSearchAreaChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterAreaName = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterIspNameChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterIspName = value;
        await _grid.RefreshDataAsync();
    }

    public async Task RefreshIspAcquisitionsAsync()
    {
        Either<IError, IReadOnlyList<IspAcquisition>> result =
            await IspAcquisitionHandler.GetIspAcquisitionsAsync();

        result.Match(
            onSuccess: ispAcquisitions =>
            {
                _ispAcquisitions = ispAcquisitions;
            },
            onError: _ =>
            {
                _ispAcquisitions = [];
            });
    }

    private async Task EditAreaInfoAsync()
    {
        if(_selectedIspAcquisitionArea is null)
            return;

        IspAcquisitionArea IspAcquisitionArea = _editIspAcquisitionAreaForm
            .GetIspAcquisitionArea(_selectedIspAcquisitionArea.Id);

        Either<IError, Success> result = await IspAcquisitionHandler
            .UpdateIspAcquisitionAreaInfoAsync(IspAcquisitionArea);

        result.Match(
            onSuccess: async _ =>
            {
                if (_modalEditInfo is not null)
                    await _modalEditInfo.HideAsync();

                Messenger.AddInformation("Success", "Area info successfully changed.");

                ResetEditForm();
                _selectedIspAcquisitionArea = null;

                if (_grid is not null)
                    await _grid.RefreshDataAsync();
            },
            onError: _ =>
            {
                Messenger.AddError("Failed", "Area info failed change.");    
            }
        );

    }
}