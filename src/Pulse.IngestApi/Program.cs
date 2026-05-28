using MassTransit;

using Pulse.IngestApi.Domain;

using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Applies shared OpenTelemetry, health checks, and resilience (like a shared Spring @Configuration).
builder.AddServiceDefaults();

// Registers the Redis IConnectionMultiplexer using the "cache" resource from the AppHost.
builder.AddRedisClient("cache");

// Registers the RabbitMQ IConnectionMultiplexer using the "messaging" resource from the AppHost.
builder.AddRabbitMQClient("messaging");

// Configures MassTransit and registers IPublishEndpoint. MassTransit uses the Aspire RabbitMQ connection under the hood.
builder.Services.AddMassTransit(x => x.UsingRabbitMq((context, cfg) =>
    {
        var configuration = context.GetRequiredService<IConfiguration>();
        var connectionString = configuration.GetConnectionString("messaging");
        cfg.Host(connectionString);
    }));

var app = builder.Build();

// Minimal API definition. Parameters are automatically resolved from the HTTP Body (data) and Dependency Injection (redis, publishEndpoint).
app.MapPost("/telemetry", async (
    TelemetryData data,
    IConnectionMultiplexer redis,
    IPublishEndpoint publishEndpoint) =>
{
    var db = redis.GetDatabase();
    var key = $"dedup:{data.PackageId}";

    // Attempt to set the key ONLY if it doesn't already exist.
    // This is an atomic operation in Redis (SETNX).
    bool isNew = await db.StringSetAsync(key, "1", TimeSpan.FromMinutes(10), When.NotExists);
    if (!isNew)
    {
        // The key was already there. Another request beat us to it.
        return Results.Ok();
    }
    // We successfully claimed the key, so we are the sole publisher.
    await publishEndpoint.Publish(data);
    return Results.Accepted();
});

app.MapDefaultEndpoints();
app.Run();