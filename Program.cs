using Velox.Api.Context;
using Velox.Api.Endpoints;
using Velox.Api.Services.Database;
using Velox.Api.Services.InMemory;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<MyAppContext>(options => 
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"), 
        sqlOptions => sqlOptions.EnableRetryOnFailure()));

builder.Services.AddSingleton<IMemoryService, MemoryService>();
builder.Services.AddScoped<IDatabaseService, DatabaseService>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddOutputCache(opts =>
{
    opts.AddPolicy("default", policy =>
    {
        policy.Tag("default");
        policy.SetLocking(true); 
        policy.Expire(TimeSpan.FromHours(1));
    });
});

builder.Services.Configure<RouteOptions>(options => options.LowercaseUrls = true);
    
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MyAppContext>();
    dbContext.Database.EnsureCreated();
}

app.AddInMemoryEndpoint();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseOutputCache();
app.UseAuthorization();

app.MapControllers();

app.Run();