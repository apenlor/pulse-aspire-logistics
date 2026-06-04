using MassTransit;

using Pulse.IngestApi.Domain;
using Pulse.IngestApi.Consumers;
using Pulse.IngestApi.Streaming;

using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Applies shared OpenTelemetry, health checks, and resilience (like a shared Spring @Configuration).
builder.AddServiceDefaults();

// Registers the Redis IConnectionMultiplexer using the "cache" resource from the AppHost.
builder.AddRedisClient("cache");

// Registers the RabbitMQ IConnectionMultiplexer using the "messaging" resource from the AppHost.
builder.AddRabbitMQClient("messaging");

// Register our SSE Broadcaster as a Singleton (lives for the lifetime of the application)
builder.Services.AddSingleton<TelemetryStreamBroadcaster>();

// Configures MassTransit and registers IPublishEndpoint. MassTransit uses the Aspire RabbitMQ connection under the hood.
builder.Services.AddMassTransit(x =>
{
    // Register the consumer
    _ = x.AddConsumer<ProcessedPackageEventConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        var configuration = context.GetRequiredService<IConfiguration>();
        var connectionString = configuration.GetConnectionString("messaging");
        cfg.Host(connectionString);

        // Configure the endpoint for the consumer
        cfg.ReceiveEndpoint("processed-package-events-api", e => e.ConfigureConsumer<ProcessedPackageEventConsumer>(context));
    });
});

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

// SSE Endpoint
app.MapGet("/stream", async (HttpContext context, TelemetryStreamBroadcaster broadcaster) =>
{
    // Set headers for Server-Sent Events
    context.Response.Headers.Append("Content-Type", "text/event-stream");
    context.Response.Headers.Append("Cache-Control", "no-cache");
    context.Response.Headers.Append("Connection", "keep-alive");

    var clientId = Guid.NewGuid();
    broadcaster.AddClient(clientId, context.Response);

    try
    {
        // Keeps the connection open indefinitely until the client disconnects or the server shuts down.
        // Task.Delay(-1) is the equivalent of a blocking wait, but it's asynchronous so it yields the thread.
        await Task.Delay(-1, context.RequestAborted);
    }
    catch (TaskCanceledException)
    {
        // Expected when the browser navigates away or closes the connection.
    }
    finally
    {
        // Always clean up the client from the dictionary when the connection ends to avoid memory leaks.
        broadcaster.RemoveClient(clientId);
    }
});

app.MapDefaultEndpoints();
app.Run();