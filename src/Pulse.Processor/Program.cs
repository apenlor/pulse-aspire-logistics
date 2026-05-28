using MassTransit;

using Microsoft.EntityFrameworkCore;

using Pulse.Processor.Consumers;
using Pulse.Processor.Data;

// Initializes the Dependency Injection (DI) container, loads configuration 
// (from appsettings.json or environment variables), and sets up basic logging.
HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
// Injects our custom shared logic (OpenTelemetry tracing, health endpoints, 
// and Polly resilience patterns) into the DI container.
builder.AddServiceDefaults();

// 1 - Database Registration
// This Aspire extension method automatically configures Npgsql with connection pooling,
// looks up the "logisticsdb" connection string, and wires up OpenTelemetry for SQL queries.
builder.AddNpgsqlDbContext<LogisticsDbContext>("logisticsdb");

// 2 - Messaging Registration
// We register MassTransit, which acts as our message broker abstraction.
builder.AddRabbitMQClient("messaging");
builder.Services.AddMassTransit(x =>
{
    // Register our consumer. This is exactly like marking a class with @RabbitListener.
    // MassTransit will automatically create a scoped lifetime for it per message.
    _ = x.AddConsumer<TelemetryConsumer>();
    // This tells MassTransit to scan all registered consumers and automatically
    // create the queues and exchanges in RabbitMQ using standard naming conventions.
    x.UsingRabbitMq((context, cfg) =>
    {
        //Fetch the IConfiguration from the DI context
        var configuration = context.GetRequiredService<IConfiguration>();
        //Read the connection string that Aspire injected dynamically
        var connectionString = configuration.GetConnectionString("messaging");

        //Tell MassTransit to connect to that exact Aspire endpoint
        cfg.Host(connectionString);
        cfg.ConfigureEndpoints(context);
    });
});

IHost host = builder.Build();
// 3 - Database Migrations
// In a real production environment, you might run migrations through a CI/CD pipeline or a dedicated tool.
// For local development with Aspire (which spins up fresh containers), we want to automatically 
// apply any pending EF Core migrations to ensure our tables exist before the consumer starts processing.
using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LogisticsDbContext>();
    var strategy = db.Database.CreateExecutionStrategy();
    await strategy.ExecuteAsync(async () => await db.Database.MigrateAsync());
}
// 4 - Run the Application (Equivalent to a Spring Boot app staying alive to process events)
// This blocks the main thread, keeping the worker process alive indefinitely 
// so the MassTransit background service can listen to RabbitMQ.
host.Run();