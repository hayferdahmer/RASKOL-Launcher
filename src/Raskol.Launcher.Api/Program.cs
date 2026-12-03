using Raskol.Launcher.Contracts;
using Raskol.Launcher.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSignalR();
builder.Services.AddHealthChecks();
builder.Services.AddLauncherInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health/live");

app.MapGet("/api/v1/system/health", () =>
    Results.Ok(new SystemHealthResponse(
        Status: "healthy",
        ApiVersion: "v1",
        TimestampUtc: DateTimeOffset.UtcNow)))
    .WithName("GetSystemHealth")
    .WithTags("System");

app.Run();

public partial class Program
{
}
