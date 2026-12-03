namespace Raskol.Launcher.Domain.GameInstances;

/// <summary>
/// Domain aggregate for one isolated Minecraft installation.
/// Filesystem operations and process control are deliberately handled by application ports.
/// </summary>
public sealed class GameInstance
{
    private GameInstance(Guid id, string name, string minecraftVersion, string loaderId, string? loaderVersion, int minimumJavaMajor, DateTimeOffset createdAt)
    {
        Id = id;
        Name = name;
        MinecraftVersion = minecraftVersion;
        LoaderId = loaderId;
        LoaderVersion = loaderVersion;
        MinimumJavaMajor = minimumJavaMajor;
        CreatedAt = createdAt;
        Status = GameInstanceStatus.Created;
        ProcessTerminationConfirmed = true;
    }

    public Guid Id { get; }
    public string Name { get; }
    public string MinecraftVersion { get; }
    public string LoaderId { get; }
    public string? LoaderVersion { get; }
    public int MinimumJavaMajor { get; }
    public DateTimeOffset CreatedAt { get; }
    public GameInstanceStatus Status { get; private set; }

    /// <summary>
    /// False from launch initiation until the application confirms that no game
    /// process remains. A failure state alone is not proof that the process exited.
    /// </summary>
    public bool ProcessTerminationConfirmed { get; private set; }

    /// <summary>A non-sensitive diagnostic code. Detailed exception text and secrets do not belong in this aggregate.</summary>
    public string? FailureCode { get; private set; }

    public static GameInstance Create(Guid id, string name, string minecraftVersion, string loaderId, string? loaderVersion, int minimumJavaMajor, DateTimeOffset createdAt)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Instance ID must not be empty.", nameof(id));

        var normalizedName = RequireText(name, nameof(name), 64);
        var normalizedMinecraftVersion = RequireText(minecraftVersion, nameof(minecraftVersion), 32);
        var normalizedLoaderId = RequireText(loaderId, nameof(loaderId), 32).ToLowerInvariant();

        if (minimumJavaMajor < 8)
            throw new ArgumentOutOfRangeException(nameof(minimumJavaMajor), "Minimum Java major version must be at least 8.");

        var normalizedLoaderVersion = string.IsNullOrWhiteSpace(loaderVersion)
            ? null
            : RequireText(loaderVersion, nameof(loaderVersion), 32);

        if (normalizedLoaderId == "vanilla" && normalizedLoaderVersion is not null)
            throw new ArgumentException("Vanilla instances must not specify a loader version.", nameof(loaderVersion));

        if (normalizedLoaderId != "vanilla" && normalizedLoaderVersion is null)
            throw new ArgumentException("A non-Vanilla loader requires an explicit loader version.", nameof(loaderVersion));

        return new GameInstance(id, normalizedName, normalizedMinecraftVersion, normalizedLoaderId, normalizedLoaderVersion, minimumJavaMajor, createdAt);
    }

    /// <summary>Marks metadata and prerequisites as validated by an application-level validator.</summary>
    public void MarkReady()
    {
        EnsureStatus(nameof(MarkReady), GameInstanceStatus.Created, GameInstanceStatus.Failed);
        EnsureProcessTerminationConfirmed(nameof(MarkReady));
        Status = GameInstanceStatus.Ready;
        FailureCode = null;
    }

    public void BeginLaunch()
    {
        EnsureStatus(nameof(BeginLaunch), GameInstanceStatus.Ready);
        Status = GameInstanceStatus.Launching;
        ProcessTerminationConfirmed = false;
    }

    public void MarkRunning()
    {
        EnsureStatus(nameof(MarkRunning), GameInstanceStatus.Launching);
        Status = GameInstanceStatus.Running;
    }

    public void BeginStop()
    {
        EnsureStatus(nameof(BeginStop), GameInstanceStatus.Running);
        Status = GameInstanceStatus.Stopping;
    }

    public void CompleteStop()
    {
        EnsureStatus(nameof(CompleteStop), GameInstanceStatus.Stopping);
        Status = GameInstanceStatus.Ready;
        ProcessTerminationConfirmed = true;
    }

    public void MarkFailed(string failureCode)
    {
        EnsureNotDeleted(nameof(MarkFailed));
        FailureCode = RequireText(failureCode, nameof(failureCode), 64);
        Status = GameInstanceStatus.Failed;
    }

    /// <summary>
    /// Explicit confirmation from the process-control adapter that the game process
    /// is no longer alive. Required before retrying or deleting after a runtime failure.
    /// </summary>
    public void ConfirmProcessStopped()
    {
        EnsureStatus(nameof(ConfirmProcessStopped), GameInstanceStatus.Failed);
        ProcessTerminationConfirmed = true;
    }

    /// <summary>Logical deletion only; file removal and reference release belong to a transactional application workflow.</summary>
    public void MarkDeleted()
    {
        EnsureStatus(nameof(MarkDeleted), GameInstanceStatus.Created, GameInstanceStatus.Ready, GameInstanceStatus.Failed);
        EnsureProcessTerminationConfirmed(nameof(MarkDeleted));
        Status = GameInstanceStatus.Deleted;
        FailureCode = null;
    }

    private void EnsureNotDeleted(string operation)
    {
        if (Status == GameInstanceStatus.Deleted)
            throw new InvalidOperationException($"{operation} is not allowed for a deleted instance.");
    }

    private void EnsureProcessTerminationConfirmed(string operation)
    {
        if (!ProcessTerminationConfirmed)
            throw new InvalidOperationException($"{operation} requires confirmation that the game process has stopped.");
    }

    private void EnsureStatus(string operation, params GameInstanceStatus[] allowedStatuses)
    {
        if (!allowedStatuses.Contains(Status))
        {
            var allowed = string.Join(", ", allowedStatuses);
            throw new InvalidOperationException($"{operation} is not allowed while the instance is {Status}. Allowed: {allowed}.");
        }
    }

    private static string RequireText(string value, string parameterName, int maximumLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Value must not be empty.", parameterName);

        var normalized = value.Trim();
        if (normalized.Length > maximumLength)
            throw new ArgumentException($"Value must not exceed {maximumLength} characters.", parameterName);

        return normalized;
    }
}
