// Example: streams compose - text, then gzip, then the underlying stream.
// Module: csharp/12b-files-and-streams (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Gzip"
using System.IO.Compression;
using System.Text;

namespace Examples;

#region gzip
public static class Gzip
{
    public static async Task CompressAsync(string text, Stream destination)
    {
        // leaveOpen keeps the destination usable; disposing still flushes the gzip trailer.
        await using var gzip = new GZipStream(destination, CompressionLevel.Optimal, leaveOpen: true);
        await using var writer = new StreamWriter(gzip, new UTF8Encoding(false));
        await writer.WriteAsync(text);
    }

    public static async Task<string> DecompressAsync(Stream source, CancellationToken token = default)
    {
        await using var gzip = new GZipStream(source, CompressionMode.Decompress, leaveOpen: true);
        using var reader = new StreamReader(gzip, Encoding.UTF8);
        return await reader.ReadToEndAsync(token);
    }
}
#endregion
