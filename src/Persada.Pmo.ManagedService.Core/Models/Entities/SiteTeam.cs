namespace Persada.Pmo.ManagedService.Core.Models.Entities;

public sealed class SiteTeam
{
    public Guid Id { get; set; }
    public required string SiteId { get; set; } = default!;

    public required Guid SiteManager { get; set; }
    public Guid? OpsLeader { get; set; }
    public Guid? Spv { get; set; }
    public Guid? Fm1 { get; set; }
    public Guid? Fm2 { get; set; }

    public Guid GetManagerId() => SiteManager;
    public Guid? GetOpsLeaderId() => OpsLeader == Guid.Empty ? null : OpsLeader;
    public Guid? GetSpvId() => Spv == Guid.Empty ? null : Spv;
    public Guid? GetFm1Id() => Fm1 == Guid.Empty ? null : Fm1;
    public Guid? GetFm2Id() => Fm2 == Guid.Empty ? null : Fm2;
}