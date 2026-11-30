// Example: split a file into chunks and store each chunk under the hash of its content.
//
// Module: system-design/recipes/file-storage (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Chunk"
using System.Security.Cryptography;

namespace Storage.Examples;

#region chunks
public sealed class ChunkStore
{
    private readonly Dictionary<string, byte[]> _chunks = [];

    public int Count => _chunks.Count;

    public static string Hash(ReadOnlySpan<byte> data) => Convert.ToHexStringLower(SHA256.HashData(data));

    public static IEnumerable<byte[]> Split(byte[] file, int chunkSize) => file.Chunk(chunkSize);

    // The client sends hashes first and uploads only what the server does not have.
    public IReadOnlyList<string> Missing(IEnumerable<string> hashes) =>
        hashes.Distinct().Where(h => !_chunks.ContainsKey(h)).ToList();

    // The server computes the hash itself: a client must not name other people's content.
    public string Put(byte[] chunk)
    {
        var hash = Hash(chunk);
        _chunks.TryAdd(hash, chunk.ToArray());
        return hash;
    }

    public byte[] Assemble(IEnumerable<string> manifest) =>
        manifest.SelectMany(hash => _chunks[hash]).ToArray();

    public bool Remove(string hash) => _chunks.Remove(hash);

    public IReadOnlyCollection<string> Hashes => _chunks.Keys;
}
#endregion
