// Fixed version of task 12. Tests: dotnet test --filter "FullyQualifiedName~ReaderTests"
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Text;

namespace Shop.Protocol.Fixed;

public sealed class MessageReader(Stream stream)
{
    private const int MaxLength = 64 * 1024;

    public async Task<ReadOnlyMemory<byte>?> ReadAsync(CancellationToken ct = default)
    {
        var header = new byte[4];
        var read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);

        if (read == 0)
        {
            return null;
        }

        if (read < header.Length)
        {
            throw new EndOfStreamException("The stream ended inside a header");
        }

        var length = BinaryPrimitives.ReadInt32BigEndian(header);

        // Checked before any memory is allocated: the other side chooses this number.
        if (length is < 0 or > MaxLength)
        {
            throw new InvalidDataException($"Invalid message length: {length}");
        }

        // The caller may keep the result, so the array is its own and not a pooled one.
        var body = new byte[length];
        await stream.ReadExactlyAsync(body, ct);

        return body;
    }

    public async IAsyncEnumerable<string> ReadTextsAsync(
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        while (await ReadAsync(ct) is { } message)
        {
            yield return Encoding.UTF8.GetString(message.Span);
        }
    }
}
