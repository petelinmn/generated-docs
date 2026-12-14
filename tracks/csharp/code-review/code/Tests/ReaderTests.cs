// Task 12: each problem is shown on the original code and checked on the fixed one.
using System.Buffers.Binary;
using System.Text;
using Old = Shop.Protocol;
using New = Shop.Protocol.Fixed;

public class ReaderTests
{
    // A network stream may return fewer bytes than asked for.
    private sealed class Chunked(byte[] data, int chunk) : MemoryStream(data)
    {
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken ct = default) =>
            base.ReadAsync(buffer[..Math.Min(chunk, buffer.Length)], ct);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static byte[] Header(int length)
    {
        var header = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(header, length);
        return header;
    }

    private static byte[] Frames(params string[] texts) =>
        texts.SelectMany(t => Header(Encoding.UTF8.GetByteCount(t)).Concat(Encoding.UTF8.GetBytes(t))).ToArray();

    private static string Text(ReadOnlyMemory<byte>? message) => Encoding.UTF8.GetString(message!.Value.Span);

    [Fact]
    public async Task Header_that_arrives_in_parts()
    {
        var old = new Old.MessageReader(new Chunked(Frames("hello"), 3));
        var fix = new New.MessageReader(new Chunked(Frames("hello"), 3));

        // Three bytes of the header are read, the fourth is still zero: the length is wrong.
        Assert.Equal(0, (await old.ReadAsync(Ct))!.Value.Length);
        Assert.Equal("hello", Text(await fix.ReadAsync(Ct)));
    }

    [Fact]
    public async Task Body_that_arrives_in_parts()
    {
        var old = new Old.MessageReader(new Chunked(Frames("hello world"), 4));
        var fix = new New.MessageReader(new Chunked(Frames("hello world"), 4));

        Assert.NotEqual("hello world", Text(await old.ReadAsync(Ct)));
        Assert.Equal("hello world", Text(await fix.ReadAsync(Ct)));
    }

    [Fact]
    public async Task Length_chosen_by_the_sender()
    {
        var old = new Old.MessageReader(new MemoryStream(Header(1_000_000)));
        var fix = new New.MessageReader(new MemoryStream(Header(1_000_000)));

        Assert.Equal(1_000_000, (await old.ReadAsync(Ct))!.Value.Length);
        await Assert.ThrowsAsync<InvalidDataException>(() => fix.ReadAsync(Ct));
    }

    [Fact]
    public async Task First_message_after_the_second_is_read()
    {
        var old = new Old.MessageReader(new MemoryStream(Frames("first", "other")));
        var fix = new New.MessageReader(new MemoryStream(Frames("first", "other")));

        var oldFirst = await old.ReadAsync(Ct);
        await old.ReadAsync(Ct);
        var newFirst = await fix.ReadAsync(Ct);
        await fix.ReadAsync(Ct);

        Assert.Equal("other", Text(oldFirst));
        Assert.Equal("first", Text(newFirst));
    }

    [Fact]
    public async Task Text_outside_ascii()
    {
        var old = new Old.MessageReader(new MemoryStream(Frames("Зоя")));
        var fix = new New.MessageReader(new MemoryStream(Frames("Зоя")));

        Assert.Equal(["??????"], await old.ReadTextsAsync(Ct).ToListAsync(Ct));
        Assert.Equal(["Зоя"], await fix.ReadTextsAsync(Ct).ToListAsync(Ct));
    }

    [Fact]
    public async Task Token_passed_through_WithCancellation()
    {
        var old = new Old.MessageReader(new MemoryStream(Frames("a")));
        var fix = new New.MessageReader(new MemoryStream(Frames("a")));
        var cancelled = new CancellationToken(canceled: true);
        var oldCount = 0;

        await foreach (var _ in old.ReadTextsAsync().WithCancellation(cancelled))
        {
            oldCount++;
        }

        Assert.Equal(1, oldCount);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
        {
            await foreach (var _ in fix.ReadTextsAsync().WithCancellation(cancelled))
            {
            }
        });
    }
}
