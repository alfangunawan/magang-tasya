namespace Persada.Pmo.ManagedService.WebApp.Contracts.SubmitSmartlockTokenCheckout;

public record SubmitSmartlockTokenCheckoutRequest(
    Guid PermitId,
    string FullName,
    string Email,
    string PhoneNumber,
    string Nik,
    string KtpPhoto,
    string CompanyName,
    string SiteId,
    string OnSiteSelfiePhoto,
    string PurposeVisit);