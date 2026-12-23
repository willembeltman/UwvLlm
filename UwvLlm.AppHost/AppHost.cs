var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
    .AddDatabase("DefaultConnection");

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
    .WithReference(sql)
    .WithReference(storage)
    .WithReference(fabric)
    .WithReference(llmproxy)
    .WaitFor(fabric)
    .WaitFor(sql)
    .WithReference(rabbit)
    .WaitFor(rabbit)
    .WithEnvironment("CreateDatabase", "true")
    .WithEnvironment("UseMemoryDatabase", "false")
    .WithEnvironment("QueueName", "Standard")
    .WithEnvironment("ConnectionStrings__FabricConnection", "Server=localhost;Port=9494;")
    .WithExternalHttpEndpoints();

// Console app that behaves like a client and runs the app integration flow.
builder.AddDotnetProject("app-integration-test", "../UwvLlm.App.Core.IntegrationTest/UwvLlm.App.Core.IntegrationTest.csproj")
    .WithReference(api)
    .WaitFor(api)
    .WaitFor(llmproxy)
    .WithEnvironment("ApiBackendUrl", api.GetEndpoint("https"));

builder.Build().Run();
