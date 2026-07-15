using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web.Bootstrap;
using Microsoft.AspNetCore.Components;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.WebApp.Security;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.Permit;

public partial class PermitApprovalsPage : ComponentBase
{
    [Inject] WhoIAm WhoIAm { get; init; } = default!;
    [Inject] SitePermitHandler PermitHandler { get; init; } = default!;

    private HxGrid<SitePermitDetailDto>? _grid;
    private int _pageSize = 5;

    private SitePermitDetailDto? _selectedPermit;

    private Guid UserId = Guid.Empty;

    protected override async Task OnInitializedAsync()
    {
        UserId = await WhoIAm.GetUserAccountIdAsync();
    }

    private async Task<GridDataProviderResult<SitePermitDetailDto>> GetGridData(
        GridDataProviderRequest<SitePermitDetailDto> request)
    {
        Either<IError, PagedResult<SitePermitDetailDto>> result = await PermitHandler
            .GetSitePermitOnWaitingApprovalsAsync(
                approverUserId: UserId,
                skip: request.StartIndex,
                take: request.Count ?? 0
            );

        return result.Match(
            onSuccess: pagedResult => new GridDataProviderResult<SitePermitDetailDto>
            {
                Data = pagedResult.Items,
                TotalCount = pagedResult.TotalCount
            },
            onError: _ => new GridDataProviderResult<SitePermitDetailDto>
            {
                Data = [],
                TotalCount = 0
            });
    }

    private async Task OnSelectedPermitAsync(SitePermitDetailDto value)
    {
        _selectedPermit = value;
    }

    private async Task RefreshGridAsync()
    {
        _selectedPermit = null;

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }
}