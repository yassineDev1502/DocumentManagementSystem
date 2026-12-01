
using Microsoft.AspNetCore.Mvc;
using DocumentManagement.API.Services;

namespace DocumentManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly BlobStorageService _blobStorageService;

    public DocumentsController(
        BlobStorageService blobStorageService)
    {
        _blobStorageService = blobStorageService;
    }

    [HttpGet]
    public IActionResult GetDocuments()
    {
        return Ok(new
        {
            message = "Document Management API is running"
        });
    }

    [HttpGet("storage-test")]
    public async Task<IActionResult> TestStorage()
    {
        var exists =
            await _blobStorageService.ContainerExistsAsync();

        return Ok(new
        {
            containerExists = exists
        });
    }
}