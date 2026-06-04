using MassTransit;

using Pulse.Processor.Data;
using Pulse.Processor.Domain;
namespace Pulse.Processor.Consumers;

// In Java/Spring: This class is the equivalent to a class with @RabbitListener methods.
public class TelemetryConsumer(LogisticsDbContext dbContext) : IConsumer<TelemetryData>
{
    // This method is automatically invoked by MassTransit whenever a message 
    // arrives in the RabbitMQ queue.
    // The 'ConsumeContext' wraps the message (Message) and provides metadata.
    public async Task Consume(ConsumeContext<TelemetryData> context)
    {
        var data = context.Message;
        // 1. CORE LOGIC
        // We evaluate the package using our immutable, in-memory rules.
        // Because PackageEvaluator is static, we call its method directly.
        var grade = PackageEvaluator.Evaluate(data);
        // 2. ENTITY MAPPING
        // We create the object that Entity Framework will save to the table.
        var entity = new ProcessedPackage
        {
            // The Id will be auto-generated, but we map the rest of the properties
            OriginalPackageId = data.PackageId,
            Grade = grade,
            ProcessedAt = DateTimeOffset.UtcNow
        };
        // 3. PERSISTENCE
        // We add the entity to the DbContext and save the changes.
        // This executes asynchronously (Non-Blocking I/O).
        _ = dbContext.Packages.Add(entity);
        _ = await dbContext.SaveChangesAsync();

        // 4. PUBLISH DOMAIN EVENT
        // After processing and saving, we emit an event so other services (like our SSE dashboard)
        // can react to this state change.
        var processedEvent = new ProcessedPackageEvent(
            data.PackageId,
            data.Origin,
            data.Weight,
            data.Temperature,
            grade,
            entity.ProcessedAt
        );

        await context.Publish(processedEvent);
    }
}