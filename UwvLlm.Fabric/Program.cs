using Microsoft.Extensions.Hosting;
using gAPI.Fabric.Server.Extensions;
var builder = Host.CreateApplicationBuilder(args);
builder.AddFabric("UwvLlm Fabric");
await builder.Build().RunAsync();
