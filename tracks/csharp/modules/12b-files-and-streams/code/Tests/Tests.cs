using System.Text;
using Examples;
using Solutions;

namespace Tests;

file sealed class TempDir : IDisposable
{
    public string Path { get; } = Directory.CreateTempSubdirectory("learn-").FullName;
    public string File(string name) => System.IO.Path.Combine(Path, name);
    public void Dispose() => Directory.Delete(Path, recursive: true);
}

// Returns at most one byte per read, as a network stream may.
file sealed class Trickle(byte[] data) : MemoryStream(data)
{
    public override int Read(Span<byte> buffer) => base.Read(buffer[..Math.Min(1, buffer.Length)]);
    public override int Read(byte[] buffer, int offset, int count) => base.Read(buffer, offset, Math.Min(1, count));
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken token = default) =>
        new(Read(buffer.Span));
}

file static class T
{
    public static CancellationToken Token => TestContext.Current.CancellationToken;
}

public class LinesTests
{
    [Fact]
    public async Task Lines_are_counted()
    {
        using var dir = new TempDir();
        await File.WriteAllLinesAsync(dir.File("log.txt"), ["ok", "ERROR 1", "error 2", "ERROR 3"], T.Token);

        Assert.Equal(2, await Lines.CountMatchingAsync(dir.File("log.txt"), "ERROR", T.Token));
    }

    [Fact]
    public void WriteAllText_writes_utf8_without_bom()
    {
        using var dir = new TempDir();
        File.WriteAllText(dir.File("a.txt"), "é");

        Assert.Equal(new byte[] { 0xC3, 0xA9 }, File.ReadAllBytes(dir.File("a.txt")));
    }
}

public class FrameTests
{
    [Fact]
    public void Frame_a_single_read_may_be_partial()
    {
        using var stream = new Trickle([1, 2, 3]);
        Assert.Equal(1, stream.Read(new byte[3], 0, 3));
    }

    [Fact]
    public async Task Frame_survives_partial_reads()
    {
        var buffer = new MemoryStream();
        await Frames.WriteAsync(buffer, "hello"u8.ToArray(), T.Token);

        var payload = await Frames.ReadAsync(new Trickle(buffer.ToArray()), 100, T.Token);

        Assert.Equal("hello", Encoding.UTF8.GetString(payload));
    }

    [Fact]
    public async Task Frame_truncated_or_oversized_is_rejected()
    {
        await Assert.ThrowsAsync<EndOfStreamException>(() => Frames.ReadAsync(new MemoryStream([0, 0, 0, 5, 1]), 100, T.Token));
        await Assert.ThrowsAsync<InvalidDataException>(() => Frames.ReadAsync(new MemoryStream([0, 0, 1, 0]), 100, T.Token));
    }

    [Fact]
    public void Frame_stream_position_matters()
    {
        var buffer = new MemoryStream();
        buffer.Write("abc"u8);

        Assert.Equal(-1, buffer.ReadByte());   // positioned at the end
        buffer.Position = 0;
        Assert.Equal('a', buffer.ReadByte());
    }

    [Fact]
    public void Frame_unflushed_writer_loses_data()
    {
        var buffer = new MemoryStream();
        var writer = new StreamWriter(buffer);
        writer.Write("abc");

        Assert.Equal(0, buffer.Length);
        writer.Flush();
        Assert.Equal(3, buffer.Length);
    }
}

public class AtomicTests
{
    [Fact]
    public async Task Atomic_failure_keeps_the_old_content()
    {
        using var dir = new TempDir();
        var path = dir.File("data.txt");
        await File.WriteAllTextAsync(path, "old", T.Token);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            AtomicFile.WriteAsync(path, async s => { await s.WriteAsync("ne"u8.ToArray()); throw new InvalidOperationException(); }, T.Token));
        Assert.Equal("old", await File.ReadAllTextAsync(path, T.Token));

        await AtomicFile.WriteAsync(path, async s => await s.WriteAsync("new"u8.ToArray()), T.Token);
        Assert.Equal("new", await File.ReadAllTextAsync(path, T.Token));
        Assert.Single(Directory.GetFiles(dir.Path));
    }

    [Fact]
    public void Atomic_CreateNew_refuses_an_existing_file()
    {
        using var dir = new TempDir();
        File.WriteAllText(dir.File("a"), "x");

        Assert.Throws<IOException>(() => new FileStream(dir.File("a"), FileMode.CreateNew).Dispose());
    }
}

public class PathTests
{
    [Fact]
    public void Path_traversal_is_rejected()
    {
        var root = System.IO.Path.GetTempPath();

        Assert.EndsWith("a.txt", SafePaths.Resolve(root, "a.txt"));
        Assert.Throws<UnauthorizedAccessException>(() => SafePaths.Resolve(root, "../a.txt"));
    }

    [Fact]
    public void Path_Combine_drops_the_root_for_an_absolute_part()
    {
        var absolute = System.IO.Path.GetFullPath("other");
        Assert.Equal(absolute, System.IO.Path.Combine("root", absolute));
    }
}

public class GzipTests
{
    [Fact]
    public async Task Gzip_round_trips()
    {
        var text = new string('a', 10_000);
        var buffer = new MemoryStream();
        await Gzip.CompressAsync(text, buffer);

        Assert.True(buffer.Length < 200);
        buffer.Position = 0;
        Assert.Equal(text, await Gzip.DecompressAsync(buffer, T.Token));
    }
}

public class SolutionTests
{
    [Fact]
    public async Task Hash_matches_the_known_value()
    {
        using var dir = new TempDir();
        await File.WriteAllTextAsync(dir.File("a"), "abc", T.Token);

        Assert.Equal("BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD",
            await Hashing.Sha256Async(dir.File("a"), T.Token));
    }

    [Fact]
    public void Tail_returns_the_last_lines()
    {
        using var dir = new TempDir();
        File.WriteAllLines(dir.File("a"), ["1", "2", "3"]);

        Assert.Equal(["2", "3"], Tail.Last(dir.File("a"), 2));
    }

    [Fact]
    public async Task Copy_stops_at_the_limit()
    {
        Assert.Equal(3, await Limited.CopyAsync(new MemoryStream([1, 2, 3]), new MemoryStream(), 3, T.Token));
        await Assert.ThrowsAsync<InvalidDataException>(() =>
            Limited.CopyAsync(new MemoryStream([1, 2, 3]), new MemoryStream(), 2, T.Token));
    }
}
