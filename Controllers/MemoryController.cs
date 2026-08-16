using Velox.Api.Models;
using Velox.Api.Services.InMemory;
using Microsoft.AspNetCore.Mvc;

namespace Velox.Api.Controllers;

[ApiController]
[Route("api/memory/items")]
public class MemoryController(IMemoryService service) : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var items = service.Get();
        return Ok(items);
    }

    [HttpGet("raw")]
    public IActionResult GetRaw()
    {
        var bytes = service.GetRaw();
        return File(bytes, "application/json");
    }
}