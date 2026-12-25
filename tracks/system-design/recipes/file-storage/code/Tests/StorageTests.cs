using Storage.Examples;
using Storage.Solutions;

namespace Storage.Tests;

internal static class Upload
{
    public static List<string> All(ChunkStore store, byte[] file, int size = 4) =>
        ChunkStore.Split(file, size).Select(store.Put).ToList();
}

public class ChunkTests
{
    [Fact]
    public void Equal_chunks_are_stored_once_and_the_file_is_restored()
    {
        var store = new ChunkStore();
        byte[] file = [1, 2, 3, 4, 1, 2, 3, 4, 9];

        var manifest = Upload.All(store, file);

        Assert.Equal(3, manifest.Count);
        Assert.Equal(2, store.Count);
        Assert.Equal(file, store.Assemble(manifest));
    }

    [Fact]
    public void Only_missing_chunks_need_uploading()
    {
        var store = new ChunkStore();
        var known = store.Put([1, 2, 3, 4]);
        var unknown = ChunkStore.Hash([5, 6]);

        Assert.Equal([unknown], store.Missing([known, unknown, unknown]));
    }
}

public class VersionTests
{
    [Fact]
    public void A_stale_commit_is_a_conflict()
    {
        var store = new ChunkStore();
        var metadata = new Metadata(store);
        var chunks = Upload.All(store, [1, 2]);

        Assert.Equal(Metadata.Outcome.Committed, metadata.Commit("a.txt", 0, chunks));
        Assert.Equal(Metadata.Outcome.Conflict, metadata.Commit("a.txt", 0, chunks));
        Assert.Equal(1, metadata.Latest("a.txt")!.Number);
    }

    [Fact]
    public void A_commit_before_the_upload_is_refused()
    {
        var metadata = new Metadata(new ChunkStore());

        Assert.Equal(Metadata.Outcome.MissingChunks, metadata.Commit("a", 0, ["nothing"]));
    }

    [Fact]
    public void Unreferenced_chunks_are_collected()
    {
        var store = new ChunkStore();
        var metadata = new Metadata(store);
        metadata.Commit("a", 0, Upload.All(store, [1, 1, 1, 1]));
        metadata.Commit("a", 1, Upload.All(store, [2, 2, 2, 2]));

        Assert.Equal(0, metadata.CollectGarbage());
        metadata.Prune("a", keep: 1);
        Assert.Equal(1, metadata.CollectGarbage());
        Assert.Equal(1, store.Count);
    }
}

public class SolutionsTests
{
    [Fact]
    public void Estimate() => Assert.Equal(1_050, Exercises.Petabytes(50_000_000, 10, 3, 0.3), 3);

    [Fact]
    public void Insertion_at_the_start_shifts_every_fixed_chunk()
    {
        var before = Enumerable.Range(0, 40).Select(i => (byte)i).ToArray();

        Assert.Equal(1, Exercises.NewChunks(before, [.. before, 99], 4));
        Assert.Equal(11, Exercises.NewChunks(before, [99, .. before], 4));
    }

    [Fact]
    public void A_signed_link_expires_and_is_bound_to_the_path()
    {
        byte[] key = [1, 2, 3];
        var expires = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var signature = Exercises.Sign(key, "/a", expires);

        Assert.True(Exercises.Verify(key, "/a", expires, signature, expires));
        Assert.False(Exercises.Verify(key, "/b", expires, signature, expires));
        Assert.False(Exercises.Verify(key, "/a", expires, signature, expires.AddSeconds(1)));
    }
}

public class ContentDefinedTests
{
    private static byte[] File()
    {
        var bytes = new byte[100_000];
        new Random(1).NextBytes(bytes);
        return bytes;
    }

    private static int Changed(IEnumerable<byte[]> before, IEnumerable<byte[]> after)
    {
        var known = before.Select(c => ChunkStore.Hash(c)).ToHashSet();
        return after.Count(c => !known.Contains(ChunkStore.Hash(c)));
    }

    [Fact]
    public void The_chunks_restore_the_file_and_respect_the_limits()
    {
        var file = File();

        var chunks = ContentDefinedChunker.Split(file);

        Assert.Equal(file, chunks.SelectMany(c => c).ToArray());
        Assert.All(chunks.SkipLast(1), c => Assert.InRange(c.Length, 64, 1024));
    }

    [Fact]
    public void A_byte_inserted_at_the_start_changes_only_the_first_chunks()
    {
        var file = File();
        byte[] edited = [7, .. file];

        var fixedSize = Changed(ChunkStore.Split(file, 256), ChunkStore.Split(edited, 256));
        var contentDefined = Changed(ContentDefinedChunker.Split(file), ContentDefinedChunker.Split(edited));

        Assert.Equal(391, fixedSize);             // every fixed chunk is new
        Assert.InRange(contentDefined, 1, 3);
    }
}
