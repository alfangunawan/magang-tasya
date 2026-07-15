using System.Text.Json;

namespace Persada.Pmo.ManagedService.Core.Models.Entities;

public sealed class SiteKeyCheckout
{
    public Guid Id { get; set; }
    public required string FullName { get; set; }
    public required string PhoneNumber { get; set; }
    public required string CompanyName { get; set; }
    public required string Email { get; set; }
    public required string KtpPhoto { get; set; }
    public required string Nik { get; set; }
    public required string PurposeVisit { get; set; }
    public required string SiteId { get; set; }
    public string CheckoutNumber { get; set; } = default!;
    public string Status { get; set; } = "pending";
    public DateTimeOffset RequestedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset EstCheckoutDate { get; set; }
    public DateTimeOffset EstReturnDate { get; set; }
    public DateTimeOffset? ActCheckoutDate { get; set; }
    public DateTimeOffset? ActReturnDate { get; set; }
    public Guid[] SiteCoordinators { get; set; } = [];
    public JsonElement? CheckoutDetails { get; set; }
    public JsonElement? ReturnDetails { get; set; }

    public Guid? PermitId { get; set; }
}