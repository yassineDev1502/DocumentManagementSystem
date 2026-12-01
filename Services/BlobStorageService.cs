
using Azure.Storage.Blobs;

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
}