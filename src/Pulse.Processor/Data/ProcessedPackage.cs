using Pulse.Processor.Domain;
namespace Pulse.Processor.Data;

public class ProcessedPackage
{
    // EF Core assumes by convention that a property named 'Id' or '<ClassName>Id' is the Primary Key of the table.
    // The 'init' keyword means that this property can only be assigned during the object's creation.
    public Guid Id { get; init; }
    public Guid OriginalPackageId { get; init; }
    public PackageGrade Grade { get; init; }
    public DateTimeOffset ProcessedAt { get; init; }
}