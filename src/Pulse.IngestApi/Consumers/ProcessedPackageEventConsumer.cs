using MassTransit;

using Pulse.IngestApi.Domain;
using Pulse.IngestApi.Streaming;

namespace Pulse.IngestApi.Consumers;

/// <summary>
/// This consumer listens for ProcessedPackageEvent from RabbitMQ.
/// In Java/Spring: Equivalent to an @RabbitListener listening to an exchange.
/// </summary>
public sealed class ProcessedPackageEventConsumer(TelemetryStreamBroadcaster broadcaster) : IConsumer<ProcessedPackageEvent>
{
    public async Task Consume(ConsumeContext<ProcessedPackageEvent> context)
    {
        // When we receive an event, we push it to all connected SSE clients.
        await broadcaster.BroadcastAsync(context.Message, context.CancellationToken);
    }
}