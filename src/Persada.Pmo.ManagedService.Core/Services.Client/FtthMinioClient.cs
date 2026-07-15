using Microsoft.Extensions.Options;
using Minio;
using Persada.Pmo.ManagedService.Core.Options;

namespace Persada.Pmo.ManagedService.Core.Services.Client;

public sealed class FtthMinioClient
{
    public IMinioClient Client { get; }

    public FtthMinioClient(IOptions<S3Options> options)
    {
        S3BucketOptions option = options.Value.Ftth!;

        Client = new MinioClient()
            .WithEndpoint(option.Endpoint!)
            .WithCredentials(option.AccessKey!, option.SecretKey!)
            .WithSSL()
            .Build();
    }
}