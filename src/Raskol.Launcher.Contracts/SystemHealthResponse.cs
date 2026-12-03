namespace Raskol.Launcher.Contracts;

public sealed record SystemHealthResponse(
    string Status,
    string ApiVersion,
    DateTimeOffset TimestampUtc);
