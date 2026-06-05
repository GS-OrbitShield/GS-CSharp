using Shield.Worker.Sync;
using Shield.Application.Ingestion;
using Shield.Domain.Catalog;
using Shield.Infrastructure.CelesTrak;
using Shield.Infrastructure.Persistence;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<TleSyncOptions>(builder.Configuration.GetSection("TleSync"));

builder.Services.AddSingleton(new DatabaseOptions
{
    ConnectionString = $"Data Source={Path.Combine(FindProjectRoot(), "data", "shield.db")}"
});
builder.Services.AddSingleton<SqliteConnectionFactory>();
builder.Services.AddSingleton<SqliteDatabaseInitializer>();
builder.Services.AddSingleton<ITleRepository, TleRepository>();
builder.Services.AddSingleton<IGroupSyncRepository, GroupSyncRepository>();
builder.Services.AddSingleton<ICelesTrakClient>(_ => new CelesTrakClient(new HttpClient
{
    Timeout = TimeSpan.FromSeconds(15)
}));
builder.Services.AddSingleton<SyncTleGroupsUseCase>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
await host.Services.GetRequiredService<SqliteDatabaseInitializer>().InitializeAsync(CancellationToken.None);
await host.RunAsync();

static string FindProjectRoot()
{
    var directory = new DirectoryInfo(Directory.GetCurrentDirectory());

    while (directory is not null)
    {
        if (File.Exists(Path.Combine(directory.FullName, "Shield.slnx")))
        {
            return directory.FullName;
        }

        directory = directory.Parent;
    }

    return Directory.GetCurrentDirectory();
}
