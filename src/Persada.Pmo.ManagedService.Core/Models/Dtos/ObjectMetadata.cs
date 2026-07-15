namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public class ObjectMetadata
{
    public string BucketName { get; init; }
    public string FileName { get; init; }
    public long FileSize { get; init; }
    public string ContentType { get; init; }
    public DateTimeOffset UploadedAt { get; init; }

    public ObjectMetadata(string bucketName,
        string fileName,
        long fileSize,
        string contentType,
        DateTimeOffset uploadedAt)
    {
        BucketName = bucketName;
        FileName = fileName;
        FileSize = fileSize;
        ContentType = contentType;
        UploadedAt = uploadedAt;
    }
}
