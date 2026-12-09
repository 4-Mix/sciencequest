var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => Results.Ok(new
{
    application = "ScienceQuest AI",
    description = "Adaptive Science Learning Platform",
    version = "0.1.0"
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
    backendVersion = "0.1.0",
    environment = app.Environment.EnvironmentName
}));

app.Run();