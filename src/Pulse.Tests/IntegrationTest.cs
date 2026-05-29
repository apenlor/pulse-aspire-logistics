using System.Net;
using System.Net.Http.Json;

using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
namespace Pulse.Tests;

// xUnit runs each [Fact] or [Theory] method in a new instance of the class.
public class IntegrationTest
{
    // [Fact] is the exact equivalent to @Test in JUnit.
    [Fact]
    public async Task IngestionFlowSavesTelemetryToDatabase()
    {
        // Arrange: Environment setup (AppHost)
        // This is similar to spinning up a full @SpringBootTest context.
        // Aspire reads the AppHost topology and starts Redis, RabbitMQ, Postgres,
        // the API, and the Processor in containers.
        var (appInstance, httpClient) = await InitializeApp();
        // "await using" ensures resources are disposed even if the test fails.
        await using var app = appInstance;

        // Open a direct SQL connection for assertions.
        var connectionString = await app.GetConnectionStringAsync("logisticsdb");
        Assert.False(string.IsNullOrWhiteSpace(connectionString));
        await using var dataSource = Npgsql.NpgsqlDataSource.Create(connectionString);

        // Ensure schema readiness before publishing any message.
        await WaitForProcessedPackagesTableAsync(dataSource);

        // Act: Execute the action (Make the POST request to the API)
        var payload = new
        {
            packageId = Guid.NewGuid(),
            origin = "Madrid-HUB-01",
            weight = 15.5,
            temperature = -2.5,
            timestamp = DateTimeOffset.UtcNow
        };
        // Send the POST. We use PostAsJsonAsync which automatically serializes using System.Text.Json
        var response = await httpClient.PostAsJsonAsync("/telemetry", payload);

        // Assert: Validate the results (HTTP response and database state)
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        await WaitForRecordAsync(dataSource, payload.packageId);
    }

    private static async Task<(Aspire.Hosting.DistributedApplication app, HttpClient httpClient)> InitializeApp()
    {
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.Pulse_AppHost>();
        // We start the distributed application asynchronously.
        var app = await appHost.BuildAsync();
        await app.StartAsync();

        // Wait for API readiness before sending HTTP requests.
        using (var apiCts = new CancellationTokenSource(TimeSpan.FromSeconds(30)))
        {
            _ = await app.ResourceNotifications.WaitForResourceHealthyAsync("api", apiCts.Token);
        }

        // Wait for the worker process to be running before publishing messages.
        using (var processorCts = new CancellationTokenSource(TimeSpan.FromSeconds(30)))
        {
            await app.ResourceNotifications.WaitForResourceAsync("processor", KnownResourceStates.Running, processorCts.Token);
        }

        // We create an HttpClient magically configured by Aspire to point
        // to the dynamic port assigned to the "api" project.
        // Similar to Spring's TestRestTemplate or WebTestClient,
        // but resolving service discovery automatically.
        var httpClient = app.CreateHttpClient("api");
        return (app, httpClient);
    }

    // The Infrastructure Race Condition:
    // Aspire returns control as soon as the Postgres container is running.
    // However, the Pulse.Processor worker needs time to boot up and run EF Core migrations
    // (db.Database.MigrateAsync()) to create the tables.
    // If we query the table immediately, we might get a "relation does not exist" error.
    // This loop acts as a readiness probe, waiting for the schema to be fully created.
    private static async Task WaitForProcessedPackagesTableAsync(Npgsql.NpgsqlDataSource dataSource)
    {
        const int maxAttempts = 20;
        bool tableExists = false;
        // During startup, the Processor may still be applying EF Core migrations.
        for (int i = 0; i < maxAttempts; i++)
        {
            await using var command = dataSource.CreateCommand(
                "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'ProcessedPackages'");
            var count = (long)(await command.ExecuteScalarAsync() ?? 0);
            if (count > 0)
            {
                tableExists = true;
                break;
            }
            await Task.Delay(500);
        }
        Assert.True(tableExists, "The ProcessedPackages table was not created in time.");
    }

    // The Business Race Condition:
    // The Ingest API returns 202 Accepted immediately after publishing to RabbitMQ.
    // The message is now traveling through RabbitMQ to the TelemetryConsumer,
    // where it will be evaluated and saved asynchronously.
    // This loop acts as a simple Awaitility equivalent, polling until the
    // eventually consistent business operation completes.
    private static async Task WaitForRecordAsync(Npgsql.NpgsqlDataSource dataSource, Guid packageId)
    {
        const int maxAttempts = 60;
        bool recordFound = false;
        // Polling loop: We give RabbitMQ and the Worker time to process the message.
        for (int i = 0; i < maxAttempts; i++)
        {
            // Execute a direct SQL query against the ProcessedPackages table.
            // Note: EF Core pluralizes table names by default, and requires quotes for casing in Postgres.
            await using var command = dataSource.CreateCommand("SELECT COUNT(*) FROM \"ProcessedPackages\" WHERE \"OriginalPackageId\" = $1");

            // Pass the parameter securely. Npgsql uses $1, $2 for parameterized queries.
            _ = command.Parameters.AddWithValue(packageId);
            var count = (long)(await command.ExecuteScalarAsync() ?? 0);

            if (count > 0)
            {
                recordFound = true;
                break; // Found it! Exit the loop.
            }
            // Wait 500ms before checking again.
            await Task.Delay(500);
        }
        // Final assertion: Verify that the telemetry record was actually saved.
        Assert.True(recordFound, "The telemetry record was not saved to the database in time.");
    }
}