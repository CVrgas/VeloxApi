using Velox.Api.Context;
using Velox.Api.Endpoints;
using Velox.Api.Serialization;
using Velox.Api.Services.Database;
using Velox.Api.Services.InMemory;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if(string.IsNullOrEmpty(connectionString)) throw  new InvalidOperationException("CRITICAL: Connection string 'DefaultConnection' was not found or is empty.");
builder.Services.AddDbContext<MyAppContext>(options => 
    options.UseSqlServer(
        connectionString, 
        sqlOptions => sqlOptions.EnableRetryOnFailure()));

// Add services to the container.
builder.Services.AddSingleton<IMemoryService, MemoryService>();
builder.Services.AddScoped<IDatabaseService, DatabaseService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
    });

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseOutputCache();

app.UseAuthorization();

app.MapControllers();

app.Run();