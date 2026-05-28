using Pulse.Processor;

// Host is the equivalent of SpringApplication. It prepares the ApplicationContext (DI, Configuration, Logging).
var builder = Host.CreateApplicationBuilder(args);

// Applies shared OpenTelemetry, health checks, and resilience
builder.AddServiceDefaults();

// Registers the Worker as a background service
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
