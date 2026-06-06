using Shield.Worker.Analysis;
using Shield.Application.OrbitalAnalysis;
using Shield.Application.Propagation;
using Shield.Domain.Analysis;
using Shield.Domain.Catalog;
using Shield.Domain.Webhooks;
using Shield.Infrastructure.Persistence;
using Shield.Infrastructure.Propagation;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<RiskAnalysisOptions>(builder.Configuration.GetSection("RiskAnalysis"));

builder.Services.AddSingleton(new DatabaseOptions
{
    ConnectionString = $"Data Source={Path.Combine(FindProjectRoot(), "data", "shield.db")}"
});
builder.Services.AddSingleton<SqliteConnectionFactory>();
builder.Services.AddSingleton<SqliteDatabaseInitializer>();
builder.Services.AddSingleton<ITleRepository, TleRepository>();
builder.Services.AddSingleton<IGroupSyncRepository, GroupSyncRepository>();
builder.Services.AddSingleton<IAnalysisTargetRepository, AnalysisTargetRepository>();
builder.Services.AddSingleton<IAnalysisAlertRepository, AnalysisAlertRepository>();
builder.Services.AddSingleton<IAnalysisAlertSimulationRepository, AnalysisAlertSimulationRepository>();
builder.Services.AddSingleton<IWebhookRepository, WebhookRepository>();
builder.Services.AddSingleton(_ => new HttpClient
{
    Timeout = TimeSpan.FromSeconds(5)
});
builder.Services.AddSingleton<WebhookDispatcher>();
builder.Services.AddSingleton<CandidateSelector>();
builder.Services.AddSingleton<SyntheticTleFactory>();
builder.Services.AddSingleton<ProximityAnalyzer>();
builder.Services.AddSingleton<IOrbitPropagationService, Sgp4OrbitPropagationService>();
builder.Services.AddSingleton<AnalyzeRiskUseCase>();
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
