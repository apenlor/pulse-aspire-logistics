// Host is the equivalent of SpringApplication. It prepares the ApplicationContext (DI, Configuration, Logging).
HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

// Applies shared OpenTelemetry, health checks, and resilience
builder.AddServiceDefaults();


IHost host = builder.Build();
host.Run();