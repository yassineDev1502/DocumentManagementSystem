using Microsoft.AspNetCore.Mvc;

namespace DocumentManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetDocuments()
    {
        return Ok(new { message = "Document Management API is running" });
    }
}
