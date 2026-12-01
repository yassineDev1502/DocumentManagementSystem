using Microsoft.AspNetCore.Mvc;
using DocumentManagement.API.Services;

namespace DocumentManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly BlobStorageService _blobStorageService;

    public DocumentsController(BlobStorageService blobStorageService)
    {
        _blobStorageService = blobStorageService;
    }

    [HttpGet]
    public IActionResult GetDocuments()
    {
        return Ok(new { message = "Document Management API is running" });
    }

    [HttpGet("storage-test")]
    public async Task<IActionResult> TestStorage()
    {
        var exists = await _blobStorageService.ContainerExistsAsync();

        return Ok(new { containerExists = exists });
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadDocument(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("File is required.");
        }

        if (file.Length > 10 * 1024 * 1024)
        {
            return BadRequest("Maximum file size is 10 MB.");
        }

        await using var stream = file.OpenReadStream();

        var blobName = await _blobStorageService.UploadAsync(
            stream,
            file.FileName,
            file.ContentType,
            cancellationToken);

        return Ok(new
        {
            message = "Document uploaded successfully",
            fileName = file.FileName,
            blobName = blobName,
            contentType = file.ContentType,
            sizeInBytes = file.Length
        });
    }
}
