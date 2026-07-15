using System.Text.Json;

namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class SiteKeyCheckoutDetailDto
{
    public string? PermitNumber { get; init; } = default!;

    public Guid Id { get; init; } = default!;
    public string FullName { get; init; } = default!;
    public string PhoneNumber { get; init; } = default!;
    public string CompanyName { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string KtpPhoto { get; init; } = default!;
    public string Nik { get; init; } = default!;

    public string PurposeVisit { get; init; } = default!;
    public string SiteId { get; init; } = default!;
    public string SiteName { get; init; } = default!;
    public string SiteCategory { get; init; } = default!;
    public string SiteType { get; init; } = default!;
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public string ClusterName { get; init; } = default!;
    public string ClusterRegion { get; init; } = default!;
    public string CheckoutNumber { get; init; } = default!;
    public string Status { get; set; } = default!;
    public DateTimeOffset RequestedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; set; }

    public DateTimeOffset EstCheckoutDate { get; init; }
    public DateTimeOffset EstReturnDate { get; init; }
    public DateTimeOffset? ActCheckoutDate { get; init; }
    public DateTimeOffset? ActReturnDate { get; init; }
    public List<UserDto> SiteCoordinators { get; set; } = [];
    public JsonElement? CheckoutDetails { get; init; }
    public JsonElement? ReturnDetails { get; init; }

    public string GetPermitNumber()
    {
        return PermitNumber is null
            ? string.Empty
            : PermitNumber;
    }

    public string GetEstimationDate()
    {
        return $"{EstCheckoutDate:dd MMM yyyy} - {EstReturnDate:dd MMM yyyy}";
    }

    public string GetActualDate()
    {
        var checkout = ActCheckoutDate?.ToString("dd MMM yyyy") ?? "Pending Checkout";
        if (ActCheckoutDate is null)
            return checkout;

        var returnDate = ActReturnDate?.ToString("dd MMM yyyy") ?? "Pending Return";

        return $"{checkout} - {returnDate}";
    }

    public string GetCheckoutDate()
    {
        var checkout = ActCheckoutDate ?? EstCheckoutDate;
        var returnDate = ActReturnDate ?? EstReturnDate;

        return $"{checkout:dd MMM yyyy} - {returnDate:dd MMM yyyy}";
    }
}