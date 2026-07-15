namespace Persada.Pmo.ManagedService.WebApp.Contracts.SubmitPermitRequest;

public record SubmitPermitRequestRequest(
    string UserScope,
    string FullName,
    string Email,
    string PhoneNumber,
    string Nik,
    string KtpPhoto,
    string CompanyName,
    string CompanyIdCardPhoto,
    string PurposeVisit,
    string PermitCategory,
    Guid[] ApprovalLine,
    string SiteId,
    DateTime ValidFrom,
    DateTime ValidTo);