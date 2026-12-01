// Example: reading a stream correctly - one Read may return fewer bytes than requested.
// Module: csharp/12b-files-and-streams (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Frame"
using System.Buffers.Binary;

namespace Examples;

#region frame
public static class Frames
{
    public static async Task WriteAsync(Stream stream, ReadOnlyMemory<byte> payload, CancellationToken token = default)
    {
        var header = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(header, payload.Length);
        await stream.WriteAsync(header, token);
        await stream.WriteAsync(payload, token);
    }

    public static async Task<byte[]> ReadAsync(Stream stream, int maxLength, CancellationToken token = default)
    {
        var header = new byte[4];
        await stream.ReadExactlyAsync(header, token);          // loops until filled, or throws

        var length = BinaryPrimitives.ReadInt32BigEndian(header);
        if (length < 0 || length > maxLength) throw new InvalidDataException($"Bad length {length}");

        var payload = new byte[length];
        await stream.ReadExactlyAsync(payload, token);
        return payload;
    }
}
#endregion
