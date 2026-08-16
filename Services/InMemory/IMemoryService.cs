using Velox.Api.Models;

namespace Velox.Api.Services.InMemory;

public interface IMemoryService
{
    IReadOnlyList<Item> Get();
    byte[] GetRaw();
}