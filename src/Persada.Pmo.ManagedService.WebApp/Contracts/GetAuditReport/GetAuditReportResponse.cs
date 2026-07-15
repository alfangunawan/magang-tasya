namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetAuditReport;

public record GetAuditReportResponse(
    byte[] FileContent,
    string FileName,
    string ContentType);