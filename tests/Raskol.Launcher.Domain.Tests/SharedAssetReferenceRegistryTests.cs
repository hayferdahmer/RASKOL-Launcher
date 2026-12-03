using Raskol.Launcher.Domain.GameInstances;
using Xunit;

namespace Raskol.Launcher.Domain.Tests;

public sealed class SharedAssetReferenceRegistryTests
{
    private const string AssetHash = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";

    [Fact]
    public void Acquire_TracksDistinctOwners()
    {
        var registry = new SharedAssetReferenceRegistry();
        registry.Acquire(AssetHash, Guid.NewGuid());
        registry.Acquire(AssetHash, Guid.NewGuid());
        Assert.Equal(2, registry.GetReferenceCount(AssetHash));
        Assert.False(registry.CanDelete(AssetHash));
    }

    [Fact]
    public void Acquire_IsIdempotentForSameOwner()
    {
        var registry = new SharedAssetReferenceRegistry();
        var owner = Guid.NewGuid();
        registry.Acquire(AssetHash, owner);
        registry.Acquire(AssetHash.ToUpperInvariant(), owner);
        Assert.Equal(1, registry.GetReferenceCount(AssetHash));
    }

    [Fact]
    public void Release_RemovesOnlyTheRequestedOwner()
    {
        var registry = new SharedAssetReferenceRegistry();
        var firstOwner = Guid.NewGuid();
        var secondOwner = Guid.NewGuid();
        registry.Acquire(AssetHash, firstOwner);
        registry.Acquire(AssetHash, secondOwner);
        Assert.True(registry.Release(AssetHash, firstOwner));
        Assert.Equal(1, registry.GetReferenceCount(AssetHash));
        Assert.False(registry.CanDelete(AssetHash));
    }

    [Fact]
    public void Release_LastOwnerMakesAssetEligibleForDeletion()
    {
        var registry = new SharedAssetReferenceRegistry();
        var owner = Guid.NewGuid();
        registry.Acquire(AssetHash, owner);
        Assert.True(registry.Release(AssetHash, owner));
        Assert.Equal(0, registry.GetReferenceCount(AssetHash));
        Assert.True(registry.CanDelete(AssetHash));
    }

    [Fact]
    public void Release_UnknownOwnerIsSafeAndDoesNotUnderflow()
    {
        var registry = new SharedAssetReferenceRegistry();
        Assert.False(registry.Release(AssetHash, Guid.NewGuid()));
        Assert.Equal(0, registry.GetReferenceCount(AssetHash));
        Assert.True(registry.CanDelete(AssetHash));
    }

    [Fact]
    public void Acquire_RejectsInvalidHash()
    {
        var registry = new SharedAssetReferenceRegistry();
        Assert.Throws<ArgumentException>(() => registry.Acquire("not-a-hash", Guid.NewGuid()));
    }

    [Fact]
    public void Acquire_RejectsEmptyOwner()
    {
        var registry = new SharedAssetReferenceRegistry();
        Assert.Throws<ArgumentException>(() => registry.Acquire(AssetHash, Guid.Empty));
    }
}
