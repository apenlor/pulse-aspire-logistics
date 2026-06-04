using Pulse.Simulator;

var builder = Host.CreateApplicationBuilder(args);

// Add service defaults (OpenTelemetry, HealthChecks, etc)
builder.AddServiceDefaults();

builder.Services.AddHostedService<Worker>();

// Register an HttpClient that points to the "api" service using Aspire service discovery
builder.Services.AddHttpClient("api", client =>
    // The base address will be dynamically resolved by Aspire
    client.BaseAddress = new Uri("http://api"));

var host = builder.Build();
host.Run();