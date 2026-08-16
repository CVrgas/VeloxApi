using System.Text.Json;
using Velox.Api.Models;

namespace Velox.Api.Services.InMemory;

public class MemoryService : IMemoryService
{
    public MemoryService(IWebHostEnvironment env)
    {
        var path = env.ContentRootPath;
        var jsonPath = Path.Combine(path, "Data", "Items.json");
        var json = File.ReadAllText(jsonPath);
        
        var jsonItems = JsonSerializer.Deserialize<JsonItems>(json);
        Items = jsonItems?.Items ?? throw new InvalidOperationException("Failed to deserialize items from json payload.");
        
        RawBytes = JsonSerializer.SerializeToUtf8Bytes(Items);
    }
    
    private IReadOnlyList<Item> Items { get; }
    private byte[] RawBytes { get; }

    public IReadOnlyList<Item> Get() => Items;
    
    public byte[] GetRaw() => RawBytes;
}