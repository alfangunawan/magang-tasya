using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web;
using Havit.Blazor.Components.Web.Bootstrap;
using NetTopologySuite.Geometries;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.PreventiveMaintenance.Components;

public partial class CreateSite : ComponentBase
{
    [Parameter] public IReadOnlyList<Cluster> ClusterOptions { get; set; } = [];

    [Inject] SiteHandler SiteHandler { get; set; } = default!;
    [Inject] IHxMessengerService HxMessenger { get; set; } = default!;

    private EditContext _editContext = default!;
    private SiteForm _siteForm = default!;

    protected override async Task OnInitializedAsync()
    {
        ResetForm();
    }

    private void ResetForm()
    {
        _siteForm = new SiteForm();
        _editContext = new EditContext(_siteForm);
    }

    private async Task CreateSiteAsync()
    {
        Site site = new Site
        {
            Id = _siteForm.Id,
            Name = _siteForm.Name,
            SiteCategory = _siteForm.SiteCategory,
            SiteType = _siteForm.SiteType,
            Status = "online",
            TlpId = _siteForm.TlpId,
            TlpName = _siteForm.TlpName,
            DaopKai = _siteForm.DaopKai,
            Address = _siteForm.Address,
            ExactCoordinate = new Point(
                (double)_siteForm.Longitude,
                (double)_siteForm.Latitude)
                { SRID = 4326 },
            ClusterId = _siteForm.ClusterId
        };

        Either<IError, Success> result = await SiteHandler
            .AddSiteAsync(site);

        result.Match(
            onSuccess: _ =>
            {
                HxMessenger.AddInformation("Success", "Site added");
                ResetForm();

                _modalConfirmation?.HideAsync();
            },
            onError: _ =>
            {
                HxMessenger.AddError("Failed", "Site cannot be added");
            });
    }

    private async Task<AutosuggestDataProviderResult<Cluster>> ProvideSuggestions(AutosuggestDataProviderRequest request)
	{
        IEnumerable<Cluster> Suggestion;
		if (request.UserInput?.Length > 0)
		{
			Suggestion = ClusterOptions
                .Where(c =>
                c.Name.Contains(
                    request.UserInput,
                    StringComparison.OrdinalIgnoreCase))
                .ToArray();

			return new AutosuggestDataProviderResult<Cluster> { Data = Suggestion };
		}

        Suggestion = ClusterOptions
            .Take(10)
            .ToArray();
		return new AutosuggestDataProviderResult<Cluster>() { Data = Suggestion };
	}

	private Task<Cluster?> ResolveClusterFromValue(string value)
    {
        Cluster? result = ClusterOptions
            .FirstOrDefault(x => x.Id == value);

        return Task.FromResult(result);
    }
}