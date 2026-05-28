using MassTransit;

namespace Pulse.IngestApi.Domain;

/// <summary>
/// Represents the incoming telemetry payload.
/// </summary>
// 'sealed' prevents inheritance.
// 'record' is a reference type with value-based equality, ideal for immutable DTOs.
[EntityName("telemetry-events")]
[MessageUrn("telemetry-data")]
public sealed record TelemetryData(
    Guid PackageId,
    string Origin,
    double Weight,
    double Temperature,
    // DateTimeOffset is preferred over DateTime in distributed systems because it stores the UTC offset.
    DateTimeOffset Timestamp);