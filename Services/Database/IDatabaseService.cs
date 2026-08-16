using Velox.Api.Models;

namespace Velox.Api.Services.Database;

public interface IDatabaseService
{
    Task<IReadOnlyList<Item>> GetAsync();
    Task<Item?> CreateAsync(string name, decimal price, CancellationToken cancellationToken = default);
}