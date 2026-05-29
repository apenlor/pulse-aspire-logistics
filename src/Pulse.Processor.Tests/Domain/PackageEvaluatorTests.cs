using Pulse.Processor.Domain;

namespace Pulse.Processor.Tests.Domain;

public class PackageEvaluatorTests
{
    [Theory]
    [InlineData("Madrid", 10.0, 36.0, PackageGrade.HazardHeat)]
    [InlineData("Madrid", 51.0, 20.0, PackageGrade.HeavyFreight)]
    [InlineData("RegionA", 10.0, 20.0, PackageGrade.SecurityCheck)]
    [InlineData("UnknownRegion", 10.0, 20.0, PackageGrade.Standard)]
    public void EvaluateReturnsExpectedGrade(string origin, double weight, double temperature, PackageGrade expected)
    {
        var telemetry = CreateTelemetry(origin, weight, temperature);

        var result = PackageEvaluator.Evaluate(telemetry);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(35.0, PackageGrade.Standard)]
    [InlineData(35.1, PackageGrade.HazardHeat)]
    public void EvaluateHandlesTemperatureThreshold(double temperature, PackageGrade expected)
    {
        var telemetry = CreateTelemetry("Madrid", 10.0, temperature);

        var result = PackageEvaluator.Evaluate(telemetry);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(50.0, PackageGrade.Standard)]
    [InlineData(50.1, PackageGrade.HeavyFreight)]
    public void EvaluateHandlesWeightThreshold(double weight, PackageGrade expected)
    {
        var telemetry = CreateTelemetry("Madrid", weight, 20.0);

        var result = PackageEvaluator.Evaluate(telemetry);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void EvaluateUsesCaseSensitiveRegionMatching()
    {
        var telemetry = CreateTelemetry("regiona", 10.0, 20.0);

        var result = PackageEvaluator.Evaluate(telemetry);

        Assert.Equal(PackageGrade.Standard, result);
    }

    [Fact]
    public void EvaluatePrioritizesHazardHeatOverOtherRules()
    {
        var telemetry = CreateTelemetry("RegionA", 99.0, 40.0);

        var result = PackageEvaluator.Evaluate(telemetry);

        Assert.Equal(PackageGrade.HazardHeat, result);
    }

    [Fact]
    public void EvaluatePrioritizesHeavyFreightOverSecurityCheck()
    {
        var telemetry = CreateTelemetry("RegionA", 99.0, 20.0);

        var result = PackageEvaluator.Evaluate(telemetry);

        Assert.Equal(PackageGrade.HeavyFreight, result);
    }

    private static TelemetryData CreateTelemetry(string origin, double weight, double temperature)
    {
        return new TelemetryData(
            Guid.NewGuid(),
            origin,
            weight,
            temperature,
            DateTimeOffset.UtcNow);
    }
}