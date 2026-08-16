using Velox.Api.Models;
using Velox.Api.Models.Requests;
using Velox.Api.Services.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Velox.Api.Controllers;

[ApiController]
[Route("api/database/items")]
public class DatabaseController(IDatabaseService service, IOutputCacheStore cacheStore) : ControllerBase
{
    private const string DefaultCacheTag = "default";

    [HttpGet]
    [OutputCache(PolicyName = "default", Tags = [DefaultCacheTag])]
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
        
        await cacheStore.EvictByTagAsync(DefaultCacheTag, cancellationToken);
        return Created($"api/database/items/{item.Id}", item);
    }
}