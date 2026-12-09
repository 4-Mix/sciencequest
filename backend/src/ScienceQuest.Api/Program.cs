using ScienceQuest.Api.Endpoints;
using ScienceQuest.Application.Abstractions;
using ScienceQuest.Application.StudySessions;
using ScienceQuest.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddSingleton<
    IStudySessionRepository,
    InMemoryStudySessionRepository>();

builder.Services.AddScoped<CreateStudySessionService>();

var app = builder.Build();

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

app.Run();