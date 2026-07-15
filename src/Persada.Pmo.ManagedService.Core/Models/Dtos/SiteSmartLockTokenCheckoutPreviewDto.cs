namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class SiteSmartLockTokenCheckoutPreviewDto
{
    public Guid Id { get; init; } = default!;
    public string FullName { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string SiteId { get; init; } = default!;
    public string SiteName { get; init; } = default!;
    public string CheckoutNumber { get; init; } = default!;
    public string Status { get; set; } = default!;
}