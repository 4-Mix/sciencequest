using ScienceQuest.Application.LearningPlanning;
using ScienceQuest.Api.Endpoints;
using ScienceQuest.Application.Abstractions;
using ScienceQuest.Application.StudySessions;
using ScienceQuest.Infrastructure.Persistence;
using ScienceQuest.Infrastructure.AI;
using ScienceQuest.Api.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddSingleton<
    IStudySessionRepository,
    InMemoryStudySessionRepository>();

builder.Services.AddScoped<CreateStudySessionService>();
builder.Services.AddSingleton<ILearningPlanRepository, InMemoryLearningPlanRepository>();
builder.Services.AddSingleton<LearningPlanValidator>();
builder.Services.AddSingleton<LearningPlannerService>();

var aiEndpoint = builder.Configuration["AI:Endpoint"];

var aiDeployment = builder.Configuration["AI:DeploymentName"];

if (string.IsNullOrWhiteSpace(aiEndpoint))
{
    throw new InvalidOperationException(
        "AI:Endpoint configuration is missing.");
}

if (string.IsNullOrWhiteSpace(aiDeployment))
{
    throw new InvalidOperationException(
        "AI:DeploymentName configuration is missing.");
}

builder.Services.AddSingleton<ILlmClient>(
    _ => new AzureOpenAiClient(
        aiEndpoint,
        aiDeployment));

var app = builder.Build();

if (args.Contains(
    "ai-test",
    StringComparer.OrdinalIgnoreCase))
{
    using var scope = app.Services.CreateScope();

    var llmClient = scope.ServiceProvider
        .GetRequiredService<ILlmClient>();

    var result = await AiInferenceDiagnostic.RunAsync(
        llmClient);

    Environment.ExitCode = result;
    return;
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => Results.Ok(new
{
    application = "ScienceQuest AI",
    description = "Adaptive Science Learning Platform",
    version = "0.2.0"
}));

app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    service = "ScienceQuest.Api",
    timestamp = DateTimeOffset.UtcNow
}));

app.MapGet("/api/v1/system/info", () => Results.Ok(new
{
    name = "ScienceQuest AI",
    backendVersion = "0.2.0",
    environment = app.Environment.EnvironmentName
}));

app.MapStudySessionEndpoints();
// Disabled unless an existing authentication scheme is configured by the hosting application.
// See DYNAMIC_LEARNING_PLANNER.md for secure activation.
if (builder.Configuration.GetValue<bool>("LearningPlanner:EnableEndpoint"))
{
    app.MapLearningPlanEndpoints();
}

app.Run();