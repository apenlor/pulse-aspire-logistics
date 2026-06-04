using System.Net.Http.Json;

#pragma warning disable CA1848 // Use LoggerMessage delegates
#pragma warning disable CA1873 // Evaluation of argument may be expensive

namespace Pulse.Simulator;

public record TelemetryPayload(Guid PackageId, string Origin, double Weight, double Temperature, DateTimeOffset Timestamp);

public class Worker(ILogger<Worker> logger, IHttpClientFactory httpClientFactory) : BackgroundService
{
    private readonly string[] _origins = ["Coruna-HUB-01", "Lugo-HUB-02", "Santiago-HUB-03", "Pontevedra-HUB-04", "Vigo-HUB-05"];
    private readonly Random _random = new();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Pulse Simulator starting up...");

        // Small delay to allow the API to boot up fully
        await Task.Delay(5000, stoppingToken);

        using var client = httpClientFactory.CreateClient("api");

        while (!stoppingToken.IsCancellationRequested)
        {
            var payload = GenerateRandomPayload();

            try
            {
                var response = await client.PostAsJsonAsync("/telemetry", payload, stoppingToken);

                if (response.IsSuccessStatusCode)
                {
                    logger.LogInformation("Sent package {PackageId} from {Origin} (Temp: {Temperature:F1}°C)",
                        payload.PackageId, payload.Origin, payload.Temperature);
                }
                else
                {
                    logger.LogWarning("Failed to send package {PackageId}. Status code: {StatusCode}",
                        payload.PackageId, response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while sending telemetry to API.");
            }

            // Wait 1 second before sending the next one
            await Task.Delay(1000, stoppingToken);
        }
    }

    private TelemetryPayload GenerateRandomPayload()
    {
        // 90% chance of normal temp, 5% chance of heat spike, 5% chance of freezing
        double temp = _random.NextDouble();
        double actualTemp = temp switch
        {
            > 0.95 => (_random.NextDouble() * 15) + 40, // 40°C to 55°C (HazardHeat)
            < 0.05 => (_random.NextDouble() * 10) - 20, // -20°C to -10°C (Extreme Cold)
            _ => (_random.NextDouble() * 30) + 5        // 5°C to 35°C (Normal)
        };

        // 10% chance of high weight (>25kg)
        double weight = _random.NextDouble() > 0.90
            ? (_random.NextDouble() * 30) + 25
            : (_random.NextDouble() * 24) + 1;

        return new TelemetryPayload(
            Guid.NewGuid(),
            _origins[_random.Next(_origins.Length)],
            weight,
            actualTemp,
            DateTimeOffset.UtcNow
        );
    }
}