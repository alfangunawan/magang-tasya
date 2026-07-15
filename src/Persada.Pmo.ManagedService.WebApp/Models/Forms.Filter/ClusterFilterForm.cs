namespace Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

public sealed class ClusterFilterForm
{
    public string[] RegionOptions = [
        "EAST JAVA",
        "CENTRAL JAVA",
        "WEST JAVA"
    ];

    public string? Id { get; set; }
    public string? Name { get; set; }
    public string? Region { get; set; }
}