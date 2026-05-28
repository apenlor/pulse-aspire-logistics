using System.Collections.Frozen;
namespace Pulse.Processor.Domain;

// In Java, you might use @Service or @Component. In .NET, we just write the class 
// and will register it in the DI container later in Program.cs.
public static class PackageEvaluator
{
    // FrozenSet is highly optimized for read-heavy operations. 
    private static readonly FrozenSet<string> RiskRegions = new[]
    {
        "RegionA",
        "RegionB",
        "RegionC"
    }.ToFrozenSet();

    public static PackageGrade Evaluate(TelemetryData data)
    {
        // This is a C# Switch Expression using Property Patterns.
        // Instead of if-else chains or a traditional switch statement, 
        // we declare exactly what the properties should look like.
        return data switch
        {
            // If the Temperature property is > 35.0, return Hazard_Heat
            { Temperature: > 35.0 } => PackageGrade.HazardHeat,

            // If the Weight property is > 50.0, return Heavy_Freight
            { Weight: > 50.0 } => PackageGrade.HeavyFreight,

            // We extract the 'Origin' property into a variable 'city', 
            // then use a 'when' clause to check our high-performance FrozenSet.
            { Origin: var city } when RiskRegions.Contains(city) => PackageGrade.SecurityCheck,

            // The underscore (_) is the default discard, exactly like 'default:' in Java.
            _ => PackageGrade.Standard
        };
    }
}