namespace Persada.Pmo.ManagedService.Core.Options;

public sealed class S3BucketOptions
{
    public string Endpoint { get; set; } = default!;
    public string CDN { get; set; } = default!;
    public string AccessKey { get; set; } = default!;
    public string SecretKey { get; set; } = default!;
    public string Bucket { get; set; } = default!;
}

public sealed class S3Options
{
    public S3BucketOptions ManagedService { get; set; } = default!;
    public S3BucketOptions IspAcquisition { get; set; } = default!;
    public S3BucketOptions Ftth { get; set; } = default!;
}