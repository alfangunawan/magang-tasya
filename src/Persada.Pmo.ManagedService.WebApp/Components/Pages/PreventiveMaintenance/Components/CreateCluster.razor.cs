using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web;
using Havit.Blazor.Components.Web.Bootstrap;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.PreventiveMaintenance.Components;

public partial class CreateCluster : ComponentBase
{
    [Inject] SiteHandler SiteHandler { get; set; } = default!;
    [Inject] IHxMessengerService HxMessenger { get; set; } = default!;

    private EditContext _editContext = default!;
    private ClusterForm _clusterForm = default!;

    protected override async Task OnInitializedAsync()
    {
        ResetForm();
    }

    private void ResetForm()
    {
        _clusterForm = new ClusterForm();
        _editContext = new EditContext(_clusterForm);
    }

    private async Task CreateClusterAsync()
    {
        Cluster cluster = new Cluster{
            Id = _clusterForm.Id,
            Name = _clusterForm.Name,
            Region = _clusterForm.Region
        };

        Either<IError, Success> result = await SiteHandler
            .AddClusterAsync(cluster);

        result.Match(
            onSuccess: _ =>
            {
                HxMessenger.AddInformation("Success", "Cluster added");
                ResetForm();

                _modalConfirmation?.HideAsync();
            },
            onError: _ =>
            {
                HxMessenger.AddError("Failed", "Cluster cannot be added");
            });
    }
}