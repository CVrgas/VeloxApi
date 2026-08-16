using Velox.Api.Services.InMemory;

namespace Velox.Api.Endpoints;

public static class InMemoryEndpoint
{
    public static void AddInMemoryEndpoint(this WebApplication app)
    {
        app.MapGet("api/memory/items/fast", (IMemoryService memoryService) => 
            Results.Bytes(memoryService.GetRaw(), "application/json"));
    }
}