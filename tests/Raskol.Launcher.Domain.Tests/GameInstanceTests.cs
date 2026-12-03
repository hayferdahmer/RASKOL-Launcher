using Raskol.Launcher.Domain.GameInstances;
using Xunit;

namespace Raskol.Launcher.Domain.Tests;

public sealed class GameInstanceTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 12, 3, 10, 0, 0, TimeSpan.Zero);

    private static GameInstance CreateInstance() =>
        GameInstance.Create(Guid.NewGuid(), "  Main profile  ", "1.21.11", "Fabric", "0.18.4", 21, CreatedAt);

    [Fact]
    public void Create_NormalizesFields_AndStartsCreated()
    {
        var instance = CreateInstance();
        Assert.Equal("Main profile", instance.Name);
        Assert.Equal("fabric", instance.LoaderId);
        Assert.Equal(GameInstanceStatus.Created, instance.Status);
        Assert.True(instance.ProcessTerminationConfirmed);
        Assert.Null(instance.FailureCode);
    }

    [Fact]
    public void Create_RejectsEmptyId() =>
        Assert.Throws<ArgumentException>(() => GameInstance.Create(Guid.Empty, "Profile", "1.21.11", "vanilla", null, 21, CreatedAt));

    [Fact]
    public void Create_RejectsMissingRequiredText() =>
        Assert.Throws<ArgumentException>(() => GameInstance.Create(Guid.NewGuid(), " ", "1.21.11", "vanilla", null, 21, CreatedAt));

    [Fact]
    public void Create_RejectsInvalidJavaRequirement() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => GameInstance.Create(Guid.NewGuid(), "Profile", "1.21.11", "vanilla", null, 7, CreatedAt));

    [Fact]
    public void Create_RequiresVersionForNonVanillaLoader() =>
        Assert.Throws<ArgumentException>(() => GameInstance.Create(Guid.NewGuid(), "Profile", "1.21.11", "fabric", null, 21, CreatedAt));

    [Fact]
    public void Create_RejectsLoaderVersionForVanilla() =>
        Assert.Throws<ArgumentException>(() => GameInstance.Create(Guid.NewGuid(), "Profile", "1.21.11", "vanilla", "1.0", 21, CreatedAt));

    [Fact]
    public void Lifecycle_CanValidateLaunchRunStopAndReturnToReady()
    {
        var instance = CreateInstance();
        instance.MarkReady();
        instance.BeginLaunch();
        Assert.False(instance.ProcessTerminationConfirmed);
        instance.MarkRunning();
        instance.BeginStop();
        instance.CompleteStop();
        Assert.True(instance.ProcessTerminationConfirmed);
        Assert.Equal(GameInstanceStatus.Ready, instance.Status);
    }

    [Fact]
    public void BeginLaunch_RequiresReadyInstance()
    {
        var instance = CreateInstance();
        Assert.Throws<InvalidOperationException>(instance.BeginLaunch);
    }

    [Fact]
    public void MarkRunning_RequiresLaunchInProgress()
    {
        var instance = CreateInstance();
        instance.MarkReady();
        Assert.Throws<InvalidOperationException>(instance.MarkRunning);
    }

    [Fact]
    public void BeginStop_RequiresRunningInstance()
    {
        var instance = CreateInstance();
        instance.MarkReady();
        Assert.Throws<InvalidOperationException>(instance.BeginStop);
    }

    [Fact]
    public void Delete_RejectsActiveInstance()
    {
        var instance = CreateInstance();
        instance.MarkReady();
        instance.BeginLaunch();
        instance.MarkRunning();
        Assert.Throws<InvalidOperationException>(instance.MarkDeleted);
    }

    [Fact]
    public void RuntimeFailure_MustConfirmProcessStoppedBeforeDeleteOrRetry()
    {
        var instance = CreateInstance();
        instance.MarkReady();
        instance.BeginLaunch();
        instance.MarkRunning();
        instance.MarkFailed("PROCESS_EXIT_UNKNOWN");

        Assert.False(instance.ProcessTerminationConfirmed);
        Assert.Throws<InvalidOperationException>(instance.MarkDeleted);
        Assert.Throws<InvalidOperationException>(instance.MarkReady);

        instance.ConfirmProcessStopped();
        instance.MarkReady();
        Assert.Equal(GameInstanceStatus.Ready, instance.Status);
    }

    [Fact]
    public void FailureBeforeLaunchCanBeRetriedWithoutProcessConfirmation()
    {
        var instance = CreateInstance();
        instance.MarkFailed("METADATA_INVALID");
        instance.MarkReady();
        Assert.True(instance.ProcessTerminationConfirmed);
    }

    [Fact]
    public void DeletedInstance_IsTerminal()
    {
        var instance = CreateInstance();
        instance.MarkDeleted();
        Assert.Throws<InvalidOperationException>(instance.MarkReady);
        Assert.Throws<InvalidOperationException>(() => instance.MarkFailed("ERROR"));
    }

    [Fact]
    public void MarkFailed_RequiresDiagnosticCode()
    {
        var instance = CreateInstance();
        Assert.Throws<ArgumentException>(() => instance.MarkFailed(" "));
    }
}
