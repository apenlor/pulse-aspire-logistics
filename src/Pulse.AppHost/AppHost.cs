var builder = DistributedApplication.CreateBuilder(args);

// 1. Define the infrastructure resources
var redis = builder.AddRedis("cache");
var rabbit = builder.AddRabbitMQ("messaging");

// 2. Add our Ingestion API project and inject the infrastructure connections
builder.AddProject<Projects.Pulse_IngestApi>("api")
       .WithReference(redis)
       .WithReference(rabbit);
builder.Build().Run();