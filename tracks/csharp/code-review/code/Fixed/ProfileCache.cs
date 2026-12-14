// Fixed version of task 11. Tests: dotnet test --filter "FullyQualifiedName~ProfileTests"
using System.Collections.Concurrent;

namespace Shop.Profiles.Fixed;

// Immutable: one instance is shared by every reader of the cache.
public sealed record Profile
{
    public required int Id { get; init; }

    public required string Name { get; init; }
}

public interface IProfileStore
{
    Task<Profile> LoadAsync(int id, CancellationToken ct);

    Task SaveNameAsync(int id, string name, CancellationToken ct);
}

public sealed class ProfileCache(IProfileStore store, TimeProvider time)
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);

    // In production HybridCache does all of this; here it is spelled out to show each rule.
    private sealed record Entry(Lazy<Task<Profile>> Load, DateTimeOffset ExpiresAt);

    private readonly ConcurrentDictionary<int, Entry> _cache = new();

    public async Task<Profile> GetAsync(int id, CancellationToken ct = default)
    {
        while (true)
        {
            // GetOrAdd may build several entries, but only the stored one is ever started.
            var entry = _cache.GetOrAdd(id, key => new Entry(
                new Lazy<Task<Profile>>(() => store.LoadAsync(key, CancellationToken.None)),
                time.GetUtcNow() + Lifetime));

            if (time.GetUtcNow() >= entry.ExpiresAt)
            {
                _cache.TryRemove(KeyValuePair.Create(id, entry));
                continue;
            }

            try
            {
                // The load is shared; a caller's token cancels only that caller's waiting.
                return await entry.Load.Value.WaitAsync(ct);
            }
            catch when (!ct.IsCancellationRequested)
            {
                _cache.TryRemove(KeyValuePair.Create(id, entry));
                throw;
            }
        }
    }

    public async Task<Profile> GetForBadgeAsync(int id, CancellationToken ct = default)
    {
        var profile = await GetAsync(id, ct);
        return profile with { Name = profile.Name.ToUpperInvariant() };
    }

    public async Task RenameAsync(int id, string name, CancellationToken ct = default)
    {
        try
        {
            await store.SaveNameAsync(id, name, ct);
        }
        finally
        {
            // After the write, and even if it failed: the store may have been changed.
            _cache.TryRemove(id, out _);
        }
    }
}
