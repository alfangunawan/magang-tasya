using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web;
using Havit.Blazor.Components.Web.Bootstrap;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;
using Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Extensions;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.PreventiveMaintenance.TabPanels;

public partial class PmChecklistTabPanel : ComponentBase
{
    [Inject] IJSRuntime JS { get; set; } = default!;
    [Inject] IHxMessengerService HxMessenger { get; set; } = default!;
    [Inject] PreventiveMaintenanceHandler PmHandler { get; set; } = default!;

    private HxGrid<PmChecklistDto>? _grid;
    private int _pageSize = 10;
    private IReadOnlyList<int> _pageSizes = [5, 10, 25];

    private PmChecklistFilterForm _filterForm = new();
    private EditContext? _editContextCreatePm;
    private PmChecklistForm _pmChecklistCreateForm = new();
    private EditContext? _editContextEditPm;
    private PmChecklistForm _pmChecklistEditForm = new();
    private IReadOnlyList<string> _scopeSectionOptions = [];
    private IReadOnlyList<PmChecklistDto>? _pmChecklistOptions;
    private PmChecklistDto _selectedPmChecklist = default!;

    private List<string> _filteredScopeSections = [];

    protected override async Task OnInitializedAsync()
    {
        await LoadScopeSectionOptionsAsync();
        await LoadPmChecklistOptionsAsync();

        ResetCreatePmForm();
    }

    private async Task<GridDataProviderResult<PmChecklistDto>> GetPmChecklistGridData(
        GridDataProviderRequest<PmChecklistDto> request)
    {
        PmChecklistFilter filter = _filterForm.GetPmChecklistFilter();

        Either<IError, IReadOnlyList<PmChecklistDto>> result = await PmHandler
            .GetPmChecklistAsync(filter);

        return result.Match(
            onSuccess: pm =>
            {
                int totalCount = pm.Count;

                List<PmChecklistDto> data = pm
                    .Skip(request.StartIndex)
                    .Take(request.Count ?? _pageSize)
                    .ToList();

                return new GridDataProviderResult<PmChecklistDto>
                {
                    Data = data,
                    TotalCount = totalCount
                };
            },
            onError: _ => new GridDataProviderResult<PmChecklistDto>
            {
                Data = [],
                TotalCount = 0
            }
        );
    }

    private async Task LoadPmChecklistOptionsAsync()
    {
        PmChecklistFilter filter = new PmChecklistFilter(
            ScopeSection: null,
            StepReferenceName: null,
            MaintenanceCycle: null,
            DisplayOrder: null,
            IsDeleted: IsDeletedOption.Active
        );

        Either<IError, IReadOnlyList<PmChecklistDto>> result = await PmHandler
            .GetPmChecklistAsync(filter);

        result.Match(
            onSuccess: pm =>
            {
                _pmChecklistOptions = pm;
            },
            onError: _ =>
            {

            }
        );
    }

    private async Task LoadScopeSectionOptionsAsync()
    {
        PmChecklistFilter filter = _filterForm.GetPmChecklistFilter();

        Either<IError, IReadOnlyList<string>> result = await PmHandler
            .GetPmChecklistScopeSectionsAsync();

        result.Match(
            onSuccess: sectionList =>
            {
                _scopeSectionOptions = sectionList.ToArray();
            },
            onError: _ =>
            {
                _scopeSectionOptions = [];
            });
    }

    private void OnScopeSectionInput(ChangeEventArgs e)
    {
        string search = e.Value?.ToString() ?? string.Empty;

        _filteredScopeSections = _scopeSectionOptions
            .Where(input =>
                search.IsNotEmptyString() &&
                input.Contains(search, StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(10)
            .ToList();
    }

    private void SelectScopeSection(string value)
    {
        _pmChecklistCreateForm.ScopeSection = value;
        _filteredScopeSections.Clear();
    }

    private async Task OnSelectedPmChecklist(PmChecklistDto value)
    {
        await OpenDetailModalAsync(value);
    }

    private async Task SubmitEditPmAsync()
    {
        if (_editContextEditPm is null)
            return;

        bool isValid = _editContextEditPm.Validate();

        if (!isValid)
            return;

        PmChecklist pmChecklist = _pmChecklistEditForm.CreatePmChecklist();

        Either<IError, Success> result = await PmHandler
            .EditPmChecklistAsync(pmChecklist);

        result.Match(
            onSuccess: async _ =>
            {
                _editFormView = false;

                if (_grid is not null)
                    await _grid.RefreshDataAsync();

                if (_modalDetail is not null)
                    await _modalDetail.HideAsync();

                HxMessenger.AddInformation("Edit PM checklist success");
            },
            onError: error =>
            {
                HxMessenger.AddError(
                    title: error.Title,
                    message: error.Detail);
            });
    }

    private async Task SubmitCreatePmAsync()
    {
        if (_editContextCreatePm is null)
            return;

        bool isValid = _editContextCreatePm.Validate();

        if (!isValid)
            return;

        PmChecklist pmChecklist = _pmChecklistCreateForm.CreatePmChecklist();

        Either<IError, Success> result = await PmHandler
            .AddPmChecklistAsync(pmChecklist);

        result.Match(
            onSuccess: async _ =>
            {
                if (_grid is not null)
                    await _grid.RefreshDataAsync();

                HxMessenger.AddInformation("PM checklist added successfully");

                await OnSuccessCreatePmChecklist();
            },
            onError: error =>
            {
                HxMessenger.AddError(
                    title: error.Title,
                    message: error.Detail);
            });
    }

    private async Task OnFilterScopeSectionChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _selectedPmChecklist = default!;
        _filterForm.ScopeSection = value;

        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterStepNameChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _selectedPmChecklist = default!;
        _filterForm.StepName = value;

        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterMaintenanceCycleChangedAsync(int? value)
    {
        if (_grid is null)
            return;

        _selectedPmChecklist = default!;
        _filterForm.MaintenanceCycle = value;

        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterStepReferenceNameChangedAsync(string? value)
    {
        if (_grid is null)
            return;

        _selectedPmChecklist = default!;
        _filterForm.StepReferenceName = value;

        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterReportTypesChangedAsync(IEnumerable<string>? values)
    {
        if (_grid is null)
            return;

        _selectedPmChecklist = default!;

        _filterForm.ReportTypes = values?.ToList() ?? [];

        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterIsDeletedChangedAsync(IsDeletedOption value)
    {
        if (_grid is null)
            return;

        _selectedPmChecklist = default!;
        _filterForm.IsDeleted = value;

        await _grid.RefreshDataAsync();
    }

    private async Task ResetFilterAsync()
    {
        if (_grid is null)
            return;

        _selectedPmChecklist = default!;
        _filterForm = new PmChecklistFilterForm();

        await _grid.RefreshDataAsync();
    }

    private async Task<SearchBoxDataProviderResult<PmChecklistDto>> ProvideSearchResults(
        SearchBoxDataProviderRequest request)
    {
        IEnumerable<PmChecklistDto> query =
            _pmChecklistOptions ?? Enumerable.Empty<PmChecklistDto>();

        if (!string.IsNullOrWhiteSpace(request.UserInput))
        {
            query = query.Where(pm =>
                pm.Step.Contains(
                    request.UserInput,
                    StringComparison.OrdinalIgnoreCase));
        }

        var result = query.Take(10).ToList();

        return new SearchBoxDataProviderResult<PmChecklistDto>
        {
            Data = result
        };
    }

    private void OnItemSelected(PmChecklistDto item, string form)
    {
        if (form == "edit")
        {
            _pmChecklistEditForm.StepReferenceId = item.Id;
        }
        else
        {
            _pmChecklistCreateForm.StepReferenceId = item.Id;
        }
    }

    private void ClearStepReferenceId(string formType)
    {
        if (formType == "edit")
        {
            _pmChecklistEditForm.StepReferenceId = null;
        }
        else
        {
            _pmChecklistCreateForm.StepReferenceId = null;
        }
    }

    private void ResetCreatePmForm()
    {
        _pmChecklistCreateForm = new PmChecklistForm
        {
            DisplayOrder = 0
        };
        _editContextCreatePm = new EditContext(_pmChecklistCreateForm);
    }

    private async Task OnSuccessCreatePmChecklist()
    {
        if (_modalConfirmation is not null)
            await _modalConfirmation.HideAsync();

        _createFormView = false;

        await LoadScopeSectionOptionsAsync();
        await LoadPmChecklistOptionsAsync();

        ResetCreatePmForm();
        StateHasChanged();
    }
}