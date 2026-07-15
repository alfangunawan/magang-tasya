namespace Persada.Pmo.ManagedService.WebApp.Contracts.ObjectStorage;

public record ObjectMetadataResponse(
    string BucketName,
    string FileName,
    long FileSize,
    string ContentType,
    DateTimeOffset UploadedAt,
    string? AdditionalMetadata = null);
