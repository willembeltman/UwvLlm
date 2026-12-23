using gAPI.Generated;
using gAPI.Storage.Server.Extensions;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using gAPI.Storage.Server.Data;

var invariantCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentCulture = invariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = invariantCulture;

var builder = WebApplication.CreateBuilder(args);
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true);
}
builder.Configuration.AddEnvironmentVariables();

var path = Path.GetFullPath(builder.Configuration["StorageDatabasePath"] ?? "Database/storage.sqlite", builder.Environment.ContentRootPath);
Directory.CreateDirectory(Path.GetDirectoryName(path)!);
builder.Services.AddStorageServer(builder.Configuration, options => options.UseSqlite(new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder { DataSource = path }.ToString()));
builder.Services.AddAutoBus(builder.Configuration);

var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
    await using var db = await factory.CreateDbContextAsync();
    await db.Database.EnsureCreatedAsync();
}
app.MapStorageServer();
app.Run();