using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
namespace DocumentManagement.API.Services;

public class BlobStorageService
{
    private readonly BlobContainerClient _containerClient;

    public BlobStorageService(IConfiguration configuration)
    {
        var connectionString =
            configuration["AzureStorage:ConnectionString"]
            ?? throw new InvalidOperationException(
                "Azure Storage ConnectionString is missing.");

        var containerName =
            configuration["AzureStorage:ContainerName"]
            ?? throw new InvalidOperationException(
                "Azure Storage ContainerName is missing.");

        var blobServiceClient =
            new BlobServiceClient(connectionString);

        _containerClient =
            blobServiceClient.GetBlobContainerClient(containerName);
    }

    public async Task<bool> ContainerExistsAsync()
    {
        var response = await _containerClient.ExistsAsync();

        return response.Value;
    }
    


    public async Task<string> UploadAsync(
    Stream stream,
    string fileName,
    string contentType,
    CancellationToken cancellationToken = default)
{
    var blobName = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";

    var blobClient = _containerClient.GetBlobClient(blobName);

    await blobClient.UploadAsync(
        stream,
        new BlobUploadOptions
        {
            HttpHeaders = new BlobHttpHeaders
            {
                ContentType = contentType
            }
        },
        cancellationToken);

    return blobName;
}
}
