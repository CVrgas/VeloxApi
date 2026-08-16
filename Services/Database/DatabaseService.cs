using Velox.Api.Context;
using Velox.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Velox.Api.Services.Database;

public class DatabaseService(MyAppContext context, ILogger<DatabaseService> logger) : IDatabaseService
{
    public async Task<IReadOnlyList<Item>> GetAsync()
    {
        return await context.Items.AsNoTracking().ToListAsync();
    }

    public async Task<Item?> CreateAsync(string name, decimal price, CancellationToken cancellationToken = default)
    {
        try
        {
            var item = new Item(Guid.NewGuid(), name, price);
            await context.Items.AddAsync(item, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            return item;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create item: {Name}", name);
            return null;
        }
    }
}