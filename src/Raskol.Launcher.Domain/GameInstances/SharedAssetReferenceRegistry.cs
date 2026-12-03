namespace Raskol.Launcher.Domain.GameInstances;

/// <summary>
/// In-memory domain model of ownership references to immutable shared assets.
/// A reference owner may be an installed game instance or an in-flight operation.
/// Persistence and atomic concurrency control belong to Infrastructure/Application.
/// </summary>
public sealed class SharedAssetReferenceRegistry
{
    private readonly Dictionary<string, HashSet<Guid>> _ownersByHash = new(StringComparer.Ordinal);

    public void Acquire(string sha256, Guid ownerId)
    {
        var normalizedHash = NormalizeHash(sha256);
        if (ownerId == Guid.Empty)
            throw new ArgumentException("Reference owner ID must not be empty.", nameof(ownerId));

        if (!_ownersByHash.TryGetValue(normalizedHash, out var owners))
        {
            owners = [];
            _ownersByHash.Add(normalizedHash, owners);
        }

        owners.Add(ownerId);
    }

    /// <summary>Returns true only when an existing owner reference was removed.</summary>
    public bool Release(string sha256, Guid ownerId)
    {
        var normalizedHash = NormalizeHash(sha256);
        if (ownerId == Guid.Empty)
            throw new ArgumentException("Reference owner ID must not be empty.", nameof(ownerId));

        if (!_ownersByHash.TryGetValue(normalizedHash, out var owners) || !owners.Remove(ownerId))
            return false;

        if (owners.Count == 0)
            _ownersByHash.Remove(normalizedHash);

        return true;
    }

    public int GetReferenceCount(string sha256)
    {
        var normalizedHash = NormalizeHash(sha256);
        return _ownersByHash.TryGetValue(normalizedHash, out var owners) ? owners.Count : 0;
    }

    /// <summary>An asset is eligible for garbage collection only when no instance or unfinished operation owns it.</summary>
    public bool CanDelete(string sha256) => GetReferenceCount(sha256) == 0;

    private static string NormalizeHash(string sha256)
    {
        if (string.IsNullOrWhiteSpace(sha256))
            throw new ArgumentException("SHA-256 hash must not be empty.", nameof(sha256));

        var normalized = sha256.Trim().ToLowerInvariant();
        if (normalized.Length != 64 || normalized.Any(character => !Uri.IsHexDigit(character)))
            throw new ArgumentException("A SHA-256 hash must contain exactly 64 hexadecimal characters.", nameof(sha256));

        return normalized;
    }
}
