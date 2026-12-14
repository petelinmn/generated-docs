using System.Collections.Concurrent;

namespace Shop.Profiles;

public sealed class Profile
{
    public required int Id { get; init; }

    public required string Name { get; set; }
}

public interface IProfileStore
{
    Task<Profile> LoadAsync(int id, CancellationToken ct);

    Task SaveNameAsync(int id, string name, CancellationToken ct);
}

public sealed class ProfileCache(IProfileStore store)
{
    private readonly ConcurrentDictionary<int, Task<Profile>> _cache = new();

    public Task<Profile> GetAsync(int id, CancellationToken ct = default) =>
        _cache.GetOrAdd(id, key => store.LoadAsync(key, ct));

    public async Task<Profile> GetForBadgeAsync(int id, CancellationToken ct = default)
    {
        var profile = await GetAsync(id, ct);
        profile.Name = profile.Name.ToUpperInvariant();
        return profile;
    }

    public async Task RenameAsync(int id, string name, CancellationToken ct = default)
    {
        _cache.TryRemove(id, out _);
        await store.SaveNameAsync(id, name, ct);
    }
}
