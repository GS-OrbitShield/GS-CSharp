using Shield.Application.AnalysisTargets;
using Shield.Application.OrbitalAnalysis;
using Shield.Application.Propagation;
using Shield.Application.Webhooks;
using Shield.Domain.Analysis;
using Shield.Domain.Webhooks;
using Shield.Infrastructure.Persistence;
using Shield.Infrastructure.Propagation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddOpenApi();
builder.Services.AddSingleton(new DatabaseOptions
{
    ConnectionString = $"Data Source={Path.Combine(FindProjectRoot(), "data", "shield.db")}"
});
builder.Services.AddSingleton<SqliteConnectionFactory>();
builder.Services.AddSingleton<SqliteDatabaseInitializer>();
builder.Services.AddSingleton<IAnalysisTargetRepository, AnalysisTargetRepository>();
builder.Services.AddSingleton<IAnalysisAlertRepository, AnalysisAlertRepository>();
builder.Services.AddSingleton<IAnalysisAlertSimulationRepository, AnalysisAlertSimulationRepository>();
builder.Services.AddSingleton<IWebhookRepository, WebhookRepository>();
builder.Services.AddSingleton<IOrbitPropagationService, Sgp4OrbitPropagationService>();
builder.Services.AddSingleton<SyntheticTleFactory>();
builder.Services.AddSingleton<CreateAnalysisTargetUseCase>();
builder.Services.AddSingleton<ListAnalysisTargetsUseCase>();
builder.Services.AddSingleton<DeleteAnalysisTargetUseCase>();
builder.Services.AddSingleton<CreateWebhookUseCase>();
builder.Services.AddSingleton<ListWebhooksUseCase>();
builder.Services.AddSingleton<DeleteWebhookUseCase>();

var app = builder.Build();

await app.Services.GetRequiredService<SqliteDatabaseInitializer>().InitializeAsync(CancellationToken.None);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthorization();

app.MapControllers();

app.Run();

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
