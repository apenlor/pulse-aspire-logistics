var builder = DistributedApplication.CreateBuilder(args);

// 1. Define the infrastructure resources (Aspire will spin up containers for these)
var redis = builder.AddRedis("cache");
var rabbit = builder.AddRabbitMQ("messaging");

// 2. Add our Ingestion API project and inject the infrastructure connections.
// WithReference automatically passes connection strings to the target project via environment variables.
builder.AddProject<Projects.Pulse_IngestApi>("api")
       .WithReference(redis)
       .WithReference(rabbit);

builder.Build().Run();