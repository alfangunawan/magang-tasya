using System.ComponentModel.DataAnnotations;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class ClusterForm
{
    public string[] RegionOptions =
    [
        "EAST JAVA",
        "CENTRAL JAVA",
        "WEST JAVA",
        "JABODETABEK",
        "BALI",
        "OTHER"
    ];

    [Required(ErrorMessage = "Cluster Id is required.")]
    public string Id { get; set; } = default!;

    [Required(ErrorMessage = "Cluster Name is required.")]
    public string Name { get; set; } = default!;

    [Required(ErrorMessage = "Region is required.")]
    public string Region { get; set; } = default!;
}