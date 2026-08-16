using Velox.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Velox.Api.Context;

public class MyAppContext(DbContextOptions<MyAppContext> options) : DbContext(options)
{
    public DbSet<Item> Items { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Item>(i =>
        {
            i.ToTable("items");
            i.HasKey(item => item.Id);
            i.Property(item => item.Price).HasColumnType("decimal(18,2)");
        });
    }
}