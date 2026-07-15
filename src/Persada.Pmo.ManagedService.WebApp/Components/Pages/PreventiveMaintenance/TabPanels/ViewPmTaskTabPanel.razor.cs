using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using AliasTopan.EitherPattern;
using Havit;
using Havit.Blazor.Components.Web.Bootstrap;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Helpers;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.WebApp.Extensions;
using Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.PreventiveMaintenance.TabPanels;

public partial class ViewPmTaskTabPanel : ComponentBase
{
    [Inject] IConfiguration Configuration { get; init; } = default!;
    [Inject] IJSRuntime JS { get; set; } = default!;
    [Inject] ILogger<ViewPmTaskTabPanel> Logger { get; set; } = default!;
    [Inject] TaskHandler TaskHandler { get; init; } = default!;
    [Inject] SiteHandler SiteHandler { get; set; } = default!;
    [Inject] PreventiveMaintenanceHandler PmHandler { get; init; } = default!;
    [Inject] PreventiveMaintenanceXlsxReportService ReportService { get; set; } = default!;
    [Inject] PreventiveMaintenancePdfReportService PdfReportService { get; set; } = default!;

    private int _pageSize = 5;
    private readonly List<int> _pageSizes = [5, 10, 25];

    private TaskFormFilter _taskFormFilter = new TaskFormFilter();
    private HxGrid<TaskDetailDto>? _grid;
    private IReadOnlyList<TaskDetailDto> _currentGridData = [];
    private TaskDetailDto? _selectedTaskDetail = default!;
    private IReadOnlyList<PmSectionDto> _pmSections = [];
    private Dictionary<string, PmChecklistDto[]> _pmChecklists = [];
    private int _countGridData = 0;

    private IReadOnlyList<SiteSnippetDto> _siteSnippets = [];
    private Dictionary<Guid, string> _siteMembers = [];

    protected override async Task OnInitializedAsync()
    {
        await GetPmChecklistsAsync();
        await GetSiteMembersAsync();

        Either<IError, IReadOnlyList<SiteSnippetDto>> result = await SiteHandler.GetSiteSnippetsAsync();

        result.Match(
            onSuccess: siteIds => { _siteSnippets = siteIds; },
            onError: _ => { });
    }

    public async Task ReloadGridDataAsync()
    {
        if (_grid != null)
            await _grid.RefreshDataAsync();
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

    private async Task GetSiteMembersAsync()
    {
        Either<IError, IReadOnlyList<SiteMemberDto>> result = await SiteHandler
                .GetSiteMembersAsync(new SiteMemberFilter([]));

        result.Match(
            onSuccess: members =>
            {
                foreach (SiteMemberDto member in members)
                {
                    if (member.Id is null)
                        continue;

                    _siteMembers[member.Id!.Value] = member.FullName;
                }
            },
            onError: _ => { });
    }

    private async Task OnSelectedTaskDetail(TaskDetailDto taskDetail)
    {
        _selectedTaskDetail = taskDetail;

        if (_selectedTaskDetail is null)
            return;

        _pmSections = _selectedTaskDetail.PmSections;
    }

    private async Task<GridDataProviderResult<TaskDetailDto>> GetGridData(
        GridDataProviderRequest<TaskDetailDto> request)
    {
        TaskFilter filter = _taskFormFilter.GetTaskFilter(
            FilterTaskType.PreventiveMaintenance
        );

        Either<IError, PagedResult<TaskDetailDto>> result =
            await TaskHandler.GetTaskDetailsAsync(
                filter: filter,
                skip: request.StartIndex,
                take: request.Count ?? 0);

        return result.Match(
            onSuccess: pagedResult =>
            {
                _currentGridData = pagedResult.Items;
                _countGridData = pagedResult.TotalCount;

                InvokeAsync(StateHasChanged);

                return new GridDataProviderResult<TaskDetailDto>
                {
                    Data = pagedResult.Items,
                    TotalCount = pagedResult.TotalCount
                };
            },
            onError: _ => new GridDataProviderResult<TaskDetailDto>
            {
                Data = [],
                TotalCount = 0
            });
    }

    private async Task GenerateXlsxReportAsync()
    {
        if (_selectedTaskDetail is null)
            return;

        byte[] report = ReportService.GeneratePmReport(_selectedTaskDetail, _pmSections);
        string filename = $"PM Report Site {_selectedTaskDetail.SiteId} ({_selectedTaskDetail.SiteName})";

        await JS.DownloadExcelAsync(report, $"{filename}.xlsx");
    }

    private async Task GeneratePdfReportAsync()
    {
        if (_selectedTaskDetail is null || _pmSections.Count == 0)
            return;

        try
        {
            byte[] report = await PdfReportService.GeneratePmPdfReportAsync(_selectedTaskDetail, _pmSections);

            string? siteId = _selectedTaskDetail.SiteId;
            string? siteName = _selectedTaskDetail.SiteName;
            string? assignedAt = _selectedTaskDetail.CreatedAt.ToJakartaTimeFormatted("dd MMM yyyy");
            string filename = $"PM Report Site {siteId} ({siteName}) Assigned At {assignedAt}";

            await JS.DownloadPdfAsync(report, $"{filename}.pdf");

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating PDF: {ex.Message}");
        }
    }

    private async Task CloseTaskAsync()
    {
        if (_selectedTaskDetail is null)
            return;

        await TaskHandler.CompleteTaskAsync(_selectedTaskDetail.Id);

        if (_grid != null)
        {
            Guid? selectedId = _selectedTaskDetail?.Id;

            await _grid.RefreshDataAsync();

            _selectedTaskDetail = _currentGridData
                .FirstOrDefault(x => x.Id == selectedId);
        }

        _selectedTaskDetail = null;
    }

    private async Task ReopenTaskAsync()
    {
        if (_selectedTaskDetail is null)
            return;

        await TaskHandler.ReopenTaskAsync(_selectedTaskDetail.Id);

        if (_grid != null)
        {
            Guid? selectedId = _selectedTaskDetail?.Id;

            await _grid.RefreshDataAsync();

            _selectedTaskDetail = _currentGridData
                .FirstOrDefault(x => x.Id == selectedId);
        }

        _selectedTaskDetail = null;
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

    private async Task OnFilterCreatedAtRangeChangedAsync(DateTimeRange value)
    {
        if (_grid is null)
            return;

        _taskFormFilter.CreatedAtRange = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterStatusChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _taskFormFilter.Status = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterPriorityChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _taskFormFilter.Priority = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterIdTaskChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _taskFormFilter.IdTask = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterSiteNameChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _taskFormFilter.SiteName = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterSiteIdChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _taskFormFilter.SiteId = value;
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
        _taskFormFilter = new TaskFormFilter
        {
            CreatedAtRange = new DateTimeRange()
        };

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task SetCreatedAtFilterLast3Days()
    {
        DateTimeOffset today = DateTimeOffset.UtcNow.JakartaToday();

        _taskFormFilter.CreatedAtRange = new DateTimeRange
        {
            StartDate = today.AddDays(-2).DateTime,
            EndDate = today.DateTime
        };

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task SetCreatedAtFilterThisWeek()
    {
        DateTimeOffset today = DateTimeOffset.UtcNow.JakartaToday();
        int weekOffset = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;

        DateTime startOfWeek = today.AddDays(-weekOffset).DateTime;
        DateTime endOfWeek = startOfWeek.AddDays(6);

        _taskFormFilter.CreatedAtRange = new DateTimeRange
        {
            StartDate = startOfWeek,
            EndDate = endOfWeek
        };

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task SetCreatedAtLastFilter30Days()
    {
        DateTimeOffset today = DateTimeOffset.UtcNow.JakartaToday();

        _taskFormFilter.CreatedAtRange = new DateTimeRange
        {
            StartDate = today.AddDays(-29).DateTime,
            EndDate = today.DateTime
        };

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }
}