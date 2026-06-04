var builder = DistributedApplication.CreateBuilder(args);

// 1. Define the infrastructure resources (Aspire will spin up containers for these)
var redis = builder.AddRedis("cache");
var rabbit = builder.AddRabbitMQ("messaging");

var postgres = builder.AddPostgres("postgres").AddDatabase("logisticsdb");

// 2. Add our Ingestion API project and inject the infrastructure connections.
var api = builder.AddProject<Projects.Pulse_IngestApi>("api")
       .WithReference(redis)
       .WithReference(rabbit)
       .WaitFor(redis)
       .WaitFor(rabbit);

// 3. Add our Processor worker project and inject its required dependencies.
builder.AddProject<Projects.Pulse_Processor>("processor")
       .WithReference(rabbit)
       .WithReference(postgres)
       .WaitFor(rabbit)
       .WaitFor(postgres);

// 4. Add the Nuxt Frontend and inject the API reference
builder.AddNpmApp("dash", "../Pulse.Dash", "dev")
       .WithReference(api)
       .WaitFor(api)
       .WithEnvironment("VITE_NODE_IPC", "false") // macOS socket crash workaround
       .WithHttpEndpoint(env: "PORT")
       .WithExternalHttpEndpoints();

builder.Build().Run();