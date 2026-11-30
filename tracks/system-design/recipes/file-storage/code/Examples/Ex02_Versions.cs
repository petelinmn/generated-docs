// Example: file metadata with versions - a commit names the version it was based on.
//
// Module: system-design/recipes/file-storage (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Version"
namespace Storage.Examples;

public sealed record FileVersion(int Number, IReadOnlyList<string> Chunks);

#region versions
public sealed class Metadata(ChunkStore store)
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, List<FileVersion>> _files = [];

    public enum Outcome { Committed, Conflict, MissingChunks }

    public Outcome Commit(string path, int baseVersion, IReadOnlyList<string> chunks)
    {
        if (store.Missing(chunks).Count > 0) return Outcome.MissingChunks;   // upload first, then commit
        lock (_gate)
        {
            if (!_files.TryGetValue(path, out var versions)) _files[path] = versions = [];
            if (versions.Count != baseVersion) return Outcome.Conflict;      // someone else was first
            versions.Add(new FileVersion(versions.Count + 1, chunks.ToList()));
            return Outcome.Committed;
        }
    }

    public FileVersion? Latest(string path) => _files.GetValueOrDefault(path)?.LastOrDefault();

    // Keep only the newest versions of a file.
    public void Prune(string path, int keep)
    {
        lock (_gate)
        {
            var versions = _files[path];
            for (var i = 0; i < versions.Count - keep; i++)
                versions[i] = versions[i] with { Chunks = [] };
        }
    }

    // Garbage collection: delete chunks that no version refers to.
    // A real system also skips recently uploaded chunks, whose commit may be on its way.
    public int CollectGarbage()
    {
        lock (_gate)
        {
            var used = _files.Values.SelectMany(v => v).SelectMany(v => v.Chunks).ToHashSet();
            var unused = store.Hashes.Where(h => !used.Contains(h)).ToList();
            foreach (var hash in unused) store.Remove(hash);
            return unused.Count;
        }
    }
}
#endregion
