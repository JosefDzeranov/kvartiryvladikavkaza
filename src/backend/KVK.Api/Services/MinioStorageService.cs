using Minio;
using Minio.DataModel.Args;
using KVK.Api.Configuration;

namespace KVK.Api.Services;

public interface IStorageService
{
    Task<string> UploadPropertyMediaAsync(IFormFile file, CancellationToken cancellationToken = default);
}

public class MinioStorageService(IMinioClient minioClient, IConfiguration configuration) : IStorageService
{
    private static readonly SemaphoreSlim BucketSemaphore = new(1, 1);
    private static bool _bucketInitialized;

    private readonly StorageOptions _options = configuration
        .GetSection(StorageOptions.SectionName)
        .Get<StorageOptions>() ?? new StorageOptions();

    public async Task<string> UploadPropertyMediaAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        await EnsureBucketExistsAsync(cancellationToken);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var objectName = $"properties/{DateTime.UtcNow:yyyy/MM}/{Guid.NewGuid():N}{extension}";

        await using var stream = file.OpenReadStream();

        var putObjectArgs = new PutObjectArgs()
            .WithBucket(_options.Bucket)
            .WithObject(objectName)
            .WithStreamData(stream)
            .WithObjectSize(file.Length)
            .WithContentType(string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType);

        await minioClient.PutObjectAsync(putObjectArgs, cancellationToken);

        var baseUrl = string.IsNullOrWhiteSpace(_options.PublicBaseUrl)
            ? BuildDefaultBaseUrl(_options.Endpoint)
            : _options.PublicBaseUrl.TrimEnd('/');

        return $"{baseUrl}/{_options.Bucket}/{objectName}";
    }

    private async Task EnsureBucketExistsAsync(CancellationToken cancellationToken)
    {
        if (_bucketInitialized)
        {
            return;
        }

        await BucketSemaphore.WaitAsync(cancellationToken);
        try
        {
            if (_bucketInitialized)
            {
                return;
            }

            var exists = await minioClient.BucketExistsAsync(new BucketExistsArgs().WithBucket(_options.Bucket), cancellationToken);
            if (!exists)
            {
                await minioClient.MakeBucketAsync(new MakeBucketArgs().WithBucket(_options.Bucket), cancellationToken);
            }

            _bucketInitialized = true;
        }
        finally
        {
            BucketSemaphore.Release();
        }
    }

    private static string BuildDefaultBaseUrl(string endpoint)
    {
        if (endpoint.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || endpoint.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return endpoint.TrimEnd('/');
        }

        return $"http://{endpoint.TrimEnd('/')}";
    }
}
