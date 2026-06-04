using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pulse.IngestApi.Streaming;

/// <summary>
/// A singleton service that acts like a thread-safe registry of connected SSE clients.
/// In Spring, this is analogous to a global @Service that holds a Map of Flux sinks
/// or ResponseBodyEmitters to push data downstream.
/// </summary>
public sealed class TelemetryStreamBroadcaster
{
    // A thread-safe collection
    // We use a Guid as the connection ID, and store the HttpResponse stream.
    private readonly ConcurrentDictionary<Guid, HttpResponse> _clients = new();

    // Configure JSON options to format Enum as string
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    public void AddClient(Guid clientId, HttpResponse sseResponse)
    {
        _ = _clients.TryAdd(clientId, sseResponse);
    }

    public void RemoveClient(Guid clientId)
    {
        _ = _clients.TryRemove(clientId, out _);
    }

    /// <summary>
    /// Broadcasts an event to all connected clients as a Server-Sent Event (SSE).
    /// </summary>
    public async Task BroadcastAsync<T>(T data, CancellationToken cancellationToken = default)
    {
        if (_clients.IsEmpty)
        {
            return;
        }

        var json = JsonSerializer.Serialize(data, _jsonOptions);
        // SSE format requires "data: {json}\n\n"
        var ssePayload = $"data: {json}\n\n";

        // Create a copy of the values to avoid modifying the collection while enumerating
        foreach (var client in _clients.Values)
        {
            try
            {
                await client.WriteAsync(ssePayload, cancellationToken);
                await client.Body.FlushAsync(cancellationToken);
            }
            catch
            {
                // If a client disconnects unexpectedly, writing will throw an exception.
                // We ignore it here; the request lifecycle will eventually call RemoveClient.
            }
        }
    }
}
