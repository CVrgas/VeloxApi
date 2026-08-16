using Velox.Api.Models;
using Velox.Api.Models.Requests;
using Velox.Api.Services.Database;
using Microsoft.AspNetCore.Mvc;

namespace Velox.Api.Controllers;

[ApiController]
[Route("api/database/items")]
public class DatabaseController(IDatabaseService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAsync()
    {
        var items = await service.GetAsync();
        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateItemRequest request, CancellationToken cancellationToken = default)
    {
        var item = await service.CreateAsync(request.Name, request.Price, cancellationToken);
        if (item is null) return BadRequest("Could not create item");
        
        return Created($"api/database/items/{item.Id}", item);
    }
}