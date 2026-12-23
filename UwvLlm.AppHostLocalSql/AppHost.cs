var builder = DistributedApplication.CreateBuilder(args);

var rabbit = builder.AddRabbitMQ("ServiceBusConnection")
    .WithManagementPlugin();

var fabric = builder.AddDotnetProject("fabric", "../UwvLlm.Fabric/UwvLlm.Fabric.csproj")
    .WithEnvironment("Port", "9494")
    .WithEnvironment("BusPort", "9696");

// Storage API
var storage = builder.AddDotnetProject("storage", "../UwvLlm.Storage/UwvLlm.Storage.csproj")
    .WithReference(rabbit)
    .WaitFor(rabbit)
    .WithEnvironment("QueueName", "Standard")
    .WithEnvironment("BaseUrl", "https://localhost:7099")
    .WithExternalHttpEndpoints();

// Llm (console app)
var llmproxy = builder.AddDotnetProject("llmproxy", "../UwvLlm.LlmProxy/UwvLlm.LlmProxy.csproj")
    .WithReference(rabbit)
    .WaitFor(rabbit)
    .WithEnvironment("QueueName", "Standard");

// Core API
var api = builder.AddDotnetProject("api", "../UwvLlm.Api/UwvLlm.Api.csproj")
    .WithReference(storage)
    .WithReference(fabric)
    .WithReference(llmproxy)
    .WaitFor(fabric)
    .WithReference(rabbit)
    .WaitFor(rabbit)
    .WithEnvironment("CreateDatabase", "false")
    .WithEnvironment("UseMemoryDatabase", "false")
    .WithEnvironment("QueueName", "Standard")
    .WithEnvironment("ConnectionStrings__FabricConnection", "Server=localhost;Port=9494;")
    .WithExternalHttpEndpoints();

builder.Build().Run();
