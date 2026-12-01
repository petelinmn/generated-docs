---
title: "Files and streams: advanced"
lang: en
track: csharp
kind: module
doc: advanced
slug: 12b-files-and-streams
part: 2
tags: [files,streams,file-io,encoding,compression]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Files and streams: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Replacing a file safely

Writing over an existing file leaves half the data after a failure. The technique: write a temporary file next to it and rename:

```csharp
public static class AtomicFile
{
    public static async Task WriteAsync(string path, Func<Stream, Task> write, CancellationToken token = default)
    {
        // The temporary file sits next to the target: a move within one volume is a rename.
        var temp = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            await using (var stream = new FileStream(temp, new FileStreamOptions
            {
                Mode = FileMode.CreateNew,
                Access = FileAccess.Write,
                Options = FileOptions.Asynchronous,
            }))
            {
                await write(stream);
                stream.Flush(flushToDisk: true);
            }
            File.Move(temp, path, overwrite: true);
        }
        finally
        {
            File.Delete(temp);                                  // no error if it is already gone
        }
    }
}
```

[Ex03_SafeWrite.cs](code/Examples/Ex03_SafeWrite.cs)

The `File.Move` documentation promises no atomicity. In practice a rename within one volume replaces the file as a whole, but guarantees depend on the OS and file system; a move between volumes is a copy and a delete. Critical data belongs in a database.

## Paths from users

A file name from a request may contain `..` or be absolute. `Path.Combine("root", "/etc/passwd")` **drops** `root`.

```csharp
public static class SafePaths
{
    public static string Resolve(string root, string userPath)
    {
        var fullRoot = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root)) + Path.DirectorySeparatorChar;
        var full = Path.GetFullPath(userPath, fullRoot);        // resolves ".." segments

        // Note: this check is textual and does not follow symbolic links.
        if (!full.StartsWith(fullRoot, StringComparison.Ordinal))
            throw new UnauthorizedAccessException("Path escapes the root");
        return full;
    }
}
```

[Ex04_Paths.cs](code/Examples/Ex04_Paths.cs)

Safer still is not to use the supplied name at all: generate your own and keep the original as metadata, see [file upload](../../recipes/file-upload/overview.en.md). Remember that file systems differ in case sensitivity.

## Composing streams

Streams wrap each other: text → compression → file or network.

```csharp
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
```

[Ex05_Compression.cs](code/Examples/Ex05_Compression.cs)

Disposal order matters: `GZipStream` writes its trailer on `Dispose`, so the result can be read only after that.

## Performance

- `CopyToAsync` to pump data without loading it all.
- For asynchronous I/O open `FileStream` with `FileOptions.Asynchronous`.
- `SequentialScan` is a hint for sequential reading.
- For random access from several threads use `RandomAccess` with an offset instead of a shared `Position`.
- Parsing protocols without copies: [`System.IO.Pipelines`](../12a-span-and-memory/overview.en.md).

## Sharing access

`FileShare` says what others may do while the file is open. A conflict raises `IOException`. Behaviour depends on the OS: test on the target. Range locking with `FileStream.Lock` is not supported on macOS.

## Common mistakes

- ❌ One `FileStream` used by several threads without synchronization.
- ❌ No size limit on input: a zip bomb or a huge upload fills the disk.

## Related materials

- [Span and Memory](../12a-span-and-memory/overview.en.md)

## Sources

- [FileStream](https://learn.microsoft.com/dotnet/api/system.io.filestream)
- [Path.Combine](https://learn.microsoft.com/dotnet/api/system.io.path.combine)
- [GZipStream](https://learn.microsoft.com/dotnet/api/system.io.compression.gzipstream)
