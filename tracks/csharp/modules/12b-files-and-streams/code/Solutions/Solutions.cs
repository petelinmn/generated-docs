// Solutions to the exercises.
// Module: csharp/12b-files-and-streams (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using System.Security.Cryptography;

namespace Solutions;

#region hash
// Exercise 1: SHA-256 of a file without loading it into memory.
public static class Hashing
{
    public static async Task<string> Sha256Async(string path, CancellationToken token = default)
    {
        await using var stream = File.OpenRead(path);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream, token));
    }
}
#endregion

#region tail
// Exercise 2: the last n lines of a text file.
public static class Tail
{
    public static IReadOnlyList<string> Last(string path, int count)
    {
        var queue = new Queue<string>(count);
        foreach (var line in File.ReadLines(path))
        {
            if (queue.Count == count) queue.Dequeue();
            queue.Enqueue(line);
        }
        return [.. queue];
    }
}
#endregion

#region limit
// Exercise 3: copy at most maxBytes, fail if the source is longer.
public static class Limited
{
    public static async Task<long> CopyAsync(Stream source, Stream destination, long maxBytes, CancellationToken token = default)
    {
        var buffer = new byte[81920];
        long total = 0;
        int read;
        while ((read = await source.ReadAsync(buffer, token)) > 0)
        {
            total += read;
            if (total > maxBytes) throw new InvalidDataException("Source is too large");
            await destination.WriteAsync(buffer.AsMemory(0, read), token);
        }
        return total;
    }
}
#endregion
