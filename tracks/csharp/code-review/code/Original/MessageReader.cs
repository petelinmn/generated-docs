using System.Buffers;
using System.Buffers.Binary;
using System.Text;

namespace Shop.Protocol;

public sealed class MessageReader(Stream stream)
{
    private const int MaxLength = 64 * 1024;

    public async Task<ReadOnlyMemory<byte>?> ReadAsync(CancellationToken ct = default)
    {
        var header = new byte[4];
        var read = await stream.ReadAsync(header, ct);

        if (read == 0)
        {
            return null;
        }

        var length = BinaryPrimitives.ReadInt32BigEndian(header);
        var buffer = ArrayPool<byte>.Shared.Rent(length);

        await stream.ReadAsync(buffer.AsMemory(0, length), ct);
        ArrayPool<byte>.Shared.Return(buffer);

        return buffer.AsMemory(0, length);
    }

    public async IAsyncEnumerable<string> ReadTextsAsync(CancellationToken ct = default)
    {
        while (await ReadAsync(ct) is { } message)
        {
            yield return Encoding.ASCII.GetString(message.Span);
        }
    }
}
