using Microsoft.AspNetCore.Components;
using AliasTopan.EitherPattern;
using Havit;
using Havit.Blazor.Components.Web.Bootstrap;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Helpers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;
using Persada.Pmo.ManagedService.Core.Extensions;
using Havit.Blazor.Components.Web;
using Persada.Pmo.ManagedService.WebApp.Security;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.PreventiveMaintenance.Components;

public partial class WaitingReview : ComponentBase
{
    [Inject] TaskHandler TaskHandler { get; init; } = default!;
    [Inject] SiteHandler SiteHandler { get; set; } = default!;
    [Inject] PreventiveMaintenanceHandler PmHandler { get; init; } = default!;
    [Inject] UserAccountHandler UserAccountHandler { get; set; } = default!;
    [Inject] IHxMessengerService HxMessenger { get; set; } = default!;
    [Inject] WhoIAm whoIAm { get; set; } = default!;

    private int _pageSize = 5;
    private int _pageSizePmGrid = 10;
    private readonly List<int> _pageSizes = [5, 10, 25];
    private HxGrid<TaskDetailDto>? _grid;
    private HxGrid<PmSectionDto>? _gridPm;
    private IReadOnlyList<TaskDetailDto> _currentGridData = [];

    private IReadOnlyList<SiteSnippetDto> _siteSnippets = [];
    private Dictionary<string, PmChecklistDto[]> _pmChecklists = [];
    private TaskDetailDto? _selectedTaskDetail = default!;
    private PmSectionDto? _selectedPm;

    private TaskFormFilter _filterForm = default!;
    private ReviewPmForm _reviewPmForm = default!;

    private IReadOnlyList<UserAccount> _spvs = [];
    private string? _userRole;
    private Guid? _spvId => AccordionFilterState.SpvId;

    protected override async Task OnInitializedAsync()
    {
        _filterForm = new TaskFormFilter();
        _isLoading = true;

        _userRole = await whoIAm.GetMyRoleAsync();

        if (_userRole == "supervisor")
        {
            Guid SpvId = await whoIAm.GetUserAccountIdAsync();

            AccordionFilterState.SetSpv(SpvId);
        }
        else
        {
            await GetSpvsOptionsAsync();
        }

        //TODO: create in memory cache
        Task[] tasks =
        {
            GetPmChecklistsAsync(),
            GetSiteAsync()
        };

        await Task.WhenAll(tasks);

        if (_userRole == "supervisor" && (_spvId is not null || _spvId != Guid.Empty))
            await GetTaskPerDelegatedSpvAsync();

        _isLoading = false;

        if (_grid is not null)
            await _grid.RefreshDataAsync();

        AccordionFilterState.OnChange += StateHasChanged;
    }

    public void Dispose()
    {
        AccordionFilterState.OnChange -= StateHasChanged;
    }

    private async Task GetSpvsOptionsAsync()
    {
        UserFilterForm filterForm = new UserFilterForm
        {
            Name = null,
            Email = null,
            AccessGroupsAll = [],
            Roles = new List<string> {
                "supervisor"},
            Status = null
        };

        UserFilter filter = filterForm.GetFilter();

        Either<IError, PagedResult<UserAccount>> result = await UserAccountHandler
            .GetAllUserAccountAsync(
                filter: filter,
                skip: 0,
                take: int.MaxValue
            );

        result.Match(
            onSuccess: user =>
            {
                _spvs = user.Items;
            },
            onError: _ =>
            {

            }
        );
    }

    private Task<AutosuggestDataProviderResult<UserAccount>> SpvsProviderResults(
        AutosuggestDataProviderRequest request)
    {
        IEnumerable<UserAccount> filtered = _spvs;

        if (!string.IsNullOrWhiteSpace(request.UserInput))
        {
            filtered = _spvs.Where(spv =>
                spv.FullName.Contains(request.UserInput, StringComparison.OrdinalIgnoreCase));
        }

        return Task.FromResult(new AutosuggestDataProviderResult<UserAccount>
        {
            Data = filtered.Take(10).ToList()
        });
    }

    private async Task OnSpvFilterChangedAsync(Guid? value)
    {
        _isLoading = true;

        AccordionFilterState.SetSpv(value);

        await GetTaskPerDelegatedSpvAsync();

        if (_grid is not null)
            await _grid.RefreshDataAsync();

        _isLoading = false;
    }

    private Task<UserAccount?> ResolveAutosuggestItemFromValue(Guid? value)
    {
        if (value is null)
            return Task.FromResult<UserAccount?>(null);

        var user = _spvs.FirstOrDefault(x => x.Id == value);

        return Task.FromResult(user);
    }

    private async Task GetPmChecklistsAsync()
    {
        PmChecklistFilter filter = new PmChecklistFilter(
            ScopeSection: null,
            MaintenanceCycle: null);

        Either<IError, IReadOnlyList<PmChecklistDto>> result = await PmHandler
            .GetPmChecklistAsync(filter);

        result.Match(
            onSuccess: checklists =>
            {
                _pmChecklists = checklists
                    .GroupBy(x => x.ScopeSection)
                    .ToDictionary(
                        g => g.Key,
                        g => g.ToArray()
                    );
            },
            onError: error => { });
    }

    private async Task OnSelectedTaskDetail(TaskDetailDto taskDetail)
    {
        _selectedTaskDetail = taskDetail;

        if (_gridPm is not null)
            await _gridPm.RefreshDataAsync();
    }

    private async Task<GridDataProviderResult<TaskDetailDto>> GetGridData(
        GridDataProviderRequest<TaskDetailDto> request)
    {
        IEnumerable<TaskDetailDto> data = _currentGridData;

        if (!string.IsNullOrWhiteSpace(_filterForm.Status) && _filterForm.Status != "all")
        {
            data = data.Where(x => x.Status == _filterForm.Status);
        }

        if (!string.IsNullOrWhiteSpace(_filterForm.Priority) && _filterForm.Priority != "all")
        {
            data = data.Where(x => x.Priority == _filterForm.Priority);
        }

        if (!string.IsNullOrWhiteSpace(_filterForm.IdTask))
        {
            data = data.Where(x => x.Id.ToString().Contains(_filterForm.IdTask, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(_filterForm.SiteName))
        {
            data = data.Where(x => x.SiteName != null &&
                x.SiteName.Contains(_filterForm.SiteName, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(_filterForm.SiteId))
        {
            data = data.Where(x => x.SiteId != null &&
                x.SiteId.Contains(_filterForm.SiteId, StringComparison.OrdinalIgnoreCase));
        }

        if (_filterForm.CreatedAtRange.StartDate != default &&
            _filterForm.CreatedAtRange.EndDate != default)
        {
            DateTime? start = _filterForm.CreatedAtRange.StartDate;
            DateTime? end = _filterForm.CreatedAtRange.EndDate;

            data = data.Where(x =>
                x.CreatedAt >= start && x.CreatedAt <= end);
        }

        int totalCount = data.Count();

        data = data
            .Skip(request.StartIndex)
            .Take(request.Count ?? _pageSize);

        return new GridDataProviderResult<TaskDetailDto>
        {
            Data = data.ToList(),
            TotalCount = totalCount
        };
    }

    private async Task<IReadOnlyList<TaskDetailDto>> GetTaskPerDelegatedSpvAsync()
    {
        _filterForm.DelegatedSpvTo = _spvId;
        _filterForm.Status = "in_progress";

        TaskFilter filter = _filterForm.GetTaskFilter(
            FilterTaskType.PreventiveMaintenance);

        Either<IError, PagedResult<TaskDetailDto>> result =
            await TaskHandler.GetTaskDetailsAsync(
                filter: filter,
                skip: 0,
                take: int.MaxValue);

        var data = result.Match(
            onSuccess: pagedResult => pagedResult.Items,
            onError: _ => []);

        _currentGridData = data;

        return data;
    }

    private async Task<GridDataProviderResult<PmSectionDto>> GetPmGridData(
        GridDataProviderRequest<PmSectionDto> request)
    {
        IEnumerable<PmSectionDto> data = [];

        if (_selectedTaskDetail is not null)
        {
            data = _selectedTaskDetail.PmSections;
        }

        int totalCount = data.Count();

        data = data.Skip(request.StartIndex)
            .Take(request.Count ?? 10);

        return new GridDataProviderResult<PmSectionDto>
        {
            Data = data.ToList(),
            TotalCount = totalCount
        };
    }

    private async Task SubmitReviewAsync()
    {
        if (_selectedPm is null)
            return;

        if (!_reviewPmForm.IsReviewed)
            return;

        if (_reviewPmForm.IsApproved == false && !_reviewPmForm.Remark.IsNotEmptyString())
        {
            HxMessenger.AddWarning("Validation", "Remark is required");
            return;
        }

        Either<IError, Success> result = await PmHandler
            .ReviewPreventiveMaintenanceAsync(
                pmId: _selectedPm.Id,
                isApproved: _reviewPmForm.IsApproved!.Value,
                remark: _reviewPmForm.Remark ?? string.Empty);

        await result.Match(
            onSuccess: async _ =>
            {
                var status = _reviewPmForm.ApprovalStatus;
                var remark = _reviewPmForm.Remark;

                var pm = _currentGridData
                    .SelectMany(t => t.PmSections)
                    .FirstOrDefault(x => x.Id == _selectedPm.Id);

                if (pm is not null)
                {
                    pm.ApprovalStatus = status;
                    pm.ApprovalRemark = remark;
                }

                _selectedPm.ApprovalStatus = status;
                _selectedPm.ApprovalRemark = remark;

                if (_grid is not null)
                    await _grid.RefreshDataAsync();

                if (_gridPm is not null)
                    await _gridPm.RefreshDataAsync();

                if (_modalDetailPm is not null)
                    await _modalDetailPm.HideAsync();

                await InvokeAsync(StateHasChanged);
            },
            onError: _ =>
            {
                HxMessenger.AddError("Failed", "PM Review cannot be submitted");
                return Task.CompletedTask;
            }
        );
    }

    private async Task GetSiteAsync()
    {
        Either<IError, IReadOnlyList<SiteSnippetDto>> result = await SiteHandler.GetSiteSnippetsAsync();

        result.Match(
            onSuccess: siteIds => { _siteSnippets = siteIds; },
            onError: _ => { });
    }

    private async Task<AutosuggestDataProviderResult<SiteSnippetDto>> ProvideSuggestions(
        AutosuggestDataProviderRequest request)
    {
        IEnumerable<SiteSnippetDto> Suggestion;
        if (request.UserInput?.Length > 0)
        {
            Suggestion = _siteSnippets
                .Where(site =>
                site.SiteName.Contains(
                    request.UserInput,
                    StringComparison.OrdinalIgnoreCase))
                .ToArray();

            return new AutosuggestDataProviderResult<SiteSnippetDto> { Data = Suggestion };
        }

        Suggestion = _siteSnippets
            .Take(10)
            .ToArray();

        return new AutosuggestDataProviderResult<SiteSnippetDto>() { Data = Suggestion };
    }

    private async Task OnFilterDateRangeChangedAsync(DateTimeRange value)
    {
        if (_grid is null)
            return;

        _filterForm.CreatedAtRange = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterPriorityChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterForm.Priority = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterIdTaskChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterForm.IdTask = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterSiteNameChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterForm.SiteName = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterSiteIdChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterForm.SiteId = value;
        await _grid.RefreshDataAsync();
    }

    private Task<SiteSnippetDto?> ResolveSiteNameFromValue(string value)
    {
        SiteSnippetDto? result = _siteSnippets
            .FirstOrDefault(x => x.SiteName == value);

        return Task.FromResult(result);
    }

    private async Task ResetFilterAsync()
    {
        _filterForm = new TaskFormFilter
        {
            CreatedAtRange = new DateTimeRange()
        };

        AccordionFilterState.SetSpv(null);

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task SetLast3Days()
    {
        DateTimeOffset today = DateTimeOffset.UtcNow.JakartaToday();

        _filterForm.CreatedAtRange = new DateTimeRange
        {
            StartDate = today.AddDays(-2).DateTime,
            EndDate = today.DateTime
        };

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task SetThisWeek()
    {
        DateTimeOffset today = DateTimeOffset.UtcNow.JakartaToday();
        int weekOffset = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;

        DateTime startOfWeek = today.AddDays(-weekOffset).DateTime;
        DateTime endOfWeek = startOfWeek.AddDays(6);

        _filterForm.CreatedAtRange = new DateTimeRange
        {
            StartDate = startOfWeek,
            EndDate = endOfWeek
        };

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task SetLast30Days()
    {
        DateTimeOffset today = DateTimeOffset.UtcNow.JakartaToday();

        _filterForm.CreatedAtRange = new DateTimeRange
        {
            StartDate = today.AddDays(-29).DateTime,
            EndDate = today.DateTime
        };

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task CloseTaskAsync()
    {
        if (_selectedTaskDetail is null)
            return;

        var selectedId = _selectedTaskDetail.Id;

        await TaskHandler.CompleteTaskAsync(selectedId);

        var task = _currentGridData.FirstOrDefault(x => x.Id == selectedId);
        if (task is not null)
        {
            task.Status = "completed";
        }

        _selectedTaskDetail = task;

        if (_grid is not null)
            await _grid.RefreshDataAsync();

        await InvokeAsync(StateHasChanged);
    }

    private async Task ReopenTaskAsync()
    {
        if (_selectedTaskDetail is null)
            return;

        var selectedId = _selectedTaskDetail.Id;

        await TaskHandler.ReopenTaskAsync(selectedId);

        var task = _currentGridData.FirstOrDefault(x => x.Id == selectedId);
        if (task is not null)
        {
            task.Status = "in_progress";
        }

        _selectedTaskDetail = task;

        if (_grid is not null)
            await _grid.RefreshDataAsync();

        await InvokeAsync(StateHasChanged);
    }
}