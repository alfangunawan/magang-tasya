using System.ComponentModel.DataAnnotations;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class SiteTeamForm
{
    [Required(ErrorMessage = "Manager is required")]
    public Guid SiteManager { get; set; }
    public string? SiteManagerName { get; set; }

    public Guid? OpsLeader  { get; set; }
    public string? OpsLeaderName { get; set; }

    public Guid? Spv  { get; set; }
    public string? SpvName  { get; set; }

    public Guid? Fm1  { get; set; }
    public string? Fm1Name  { get; set; }

    public Guid? Fm2  { get; set; }
    public string? Fm2Name  { get; set; }

    public string SiteId  { get; set; } = default!;
}