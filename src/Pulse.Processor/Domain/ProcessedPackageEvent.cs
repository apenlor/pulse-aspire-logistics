using MassTransit;

namespace Pulse.Processor.Domain;

/// <summary>
/// Event emitted after a package has been evaluated and stored.
/// </summary>
[EntityName("processed-package-events")]
[MessageUrn("processed-package-event")]
public sealed record ProcessedPackageEvent(
    Guid PackageId,
    string Origin,
    double Weight,
    double Temperature,
    PackageGrade Grade,
    DateTimeOffset ProcessedAt);