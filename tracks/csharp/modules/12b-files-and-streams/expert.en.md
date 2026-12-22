---
title: "Files and streams: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 12b-files-and-streams
part: 2
tags: [files,streams,file-io,encoding,compression]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Files and streams: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Several buffers sit between code and disk: `StreamWriter`, `FileStream` and the operating system cache. `Flush()` empties the stream buffer into the system but does not guarantee the data is on the medium. `Flush(flushToDisk: true)` writes all intermediate buffers to disk too, which costs noticeably more.

Since .NET 6 `FileStream` is a wrapper over a **strategy**. Verified through reflection on Windows: an ordinary `new FileStream(path, FileMode.Create)` holds a `BufferedFileStreamStrategy` with a 4096-byte buffer over a `SyncWindowsFileStreamStrategy`; with `bufferSize: 0` (or 1) the buffering layer disappears and the stream works directly with the OS. `FileOptions.Asynchronous` makes `IsAsync` `True` and replaces the inner strategy with `AsyncWindowsFileStreamStrategy` (verified the same way); the buffering layer stays. The class names are given for Windows: other systems have their own inner strategies.

While a file is open with `FileShare.None`, a second `FileStream` over it gets an `IOException` (on Windows `HResult` `0x80070020`, "the file is used by another process"). `FileOptions.DeleteOnClose` deletes the file when the last handle is closed (verified: the file exists while the stream is open and disappears after `Dispose`).

### Encodings and the BOM

`StreamReader` and `File.ReadAllText` determine the encoding from the byte order mark (BOM) when they read for the first time; without a BOM they use UTF-8. Verified: a file written with `Encoding.Unicode` (bytes `FF-FE-…`) is read back correctly, while the same UTF-16 bytes without a BOM turn `"Hi"` into 4 characters with zeros. `CurrentEncoding` changes only after the first read:

```csharp
File.WriteAllText(path, "x", Encoding.Unicode);       // UTF-16 LE with BOM FF-FE
using var r = new StreamReader(path);
Console.WriteLine(r.CurrentEncoding.WebName);           // utf-8: nothing has been read yet
r.Peek();
Console.WriteLine(r.CurrentEncoding.WebName);           // utf-16: detected from the BOM
```

On writing the default is UTF-8 without a BOM (`StreamWriter.Encoding.GetPreamble().Length` is 0); `Encoding.UTF8` passed explicitly writes a BOM (3 bytes).

### Replacing a file safely

Writing straight into the target file leaves it half-written if the process fails. The usual pattern is to write a temporary file next to it and move it over the target:

```csharp
var tmp = target + ".tmp";
File.WriteAllText(tmp, "new");
File.Move(tmp, target, overwrite: true);   // on Windows it can fail while a reader has the target open
```

Verified on Windows with a second thread that read the target in a loop while it was replaced 300 times: the reader never saw half-written content, but 286 of the 300 moves failed with `UnauthorizedAccessException` (at that moment the target was open for reading), and 16 of the reader's opens failed with `IOException`. So on Windows the move needs a retry, and readers must tolerate a short failure to open the file. [`File.Replace`](#filereplace) additionally keeps a backup copy.

### `FileSystemWatcher`

Notifications are collected in a buffer of `InternalBufferSize` bytes (8192 by default, verified). If changes arrive faster than they are handled, the buffer overflows: the `Error` event fires with an `InternalBufferOverflowException`, and some changes are lost. Verified: with `InternalBufferSize = 4096`, a slow `Created` handler and 3000 new files, only 123 `Created` events arrived and `Error` fired 4 times. Keep handlers short, filter with `NotifyFilter` and `Filter`, and after an `Error` rescan the folder.

## Reference

| `FileMode` | File exists | File is missing |
|---|---|---|
| `CreateNew` | `IOException` | create |
| `Create` | overwrite | create |
| `Open` | open | `FileNotFoundException` |
| `OpenOrCreate` | open | create |
| `Truncate` | empty it | `FileNotFoundException` |
| `Append` | write at the end | create |

| Type | Purpose |
|---|---|
| `File`, `Directory` | static operations |
| `FileInfo`, `DirectoryInfo` | an object with metadata |
| `FileSystemWatcher` | change notifications; events may be lost or repeated |
| `BinaryReader`/`BinaryWriter` | primitives in binary form |
| `BinaryPrimitives` | numbers with explicit byte order |
| `BufferedStream` | a buffer over a stream without one |
| `ZipFile`, `ZipArchive`, `GZipStream`, `BrotliStream` | archives and compression |

The `CanRead`, `CanWrite`, `CanSeek` properties say what is possible: a network stream supports neither `Length` nor `Seek`.

`Directory.EnumerateFiles` yields results as it walks, `GetFiles` builds the whole array.

| `FileShare` | What others may do |
|---|---|
| `None` | nothing |
| `Read` | read (the default of most constructors) |
| `Write`, `ReadWrite` | write; read and write |
| `Delete` | delete |

| `FileStreamOptions` | Purpose |
|---|---|
| `Mode`, `Access`, `Share` | mode, access, sharing |
| `Options` | `Asynchronous`, `SequentialScan`, `RandomAccess`, `DeleteOnClose`, `WriteThrough` |
| `BufferSize` | buffer size |
| `PreallocationSize` | reserve space up front |
| `UnixCreateMode` | permissions of a new file on Unix |

| `Path` | Purpose |
|---|---|
| `Combine`, `Join` | glue parts; `Join` does not drop the beginning |
| `GetFullPath` | absolute path, resolves `..` |
| `GetFileName`, `GetExtension`, `GetDirectoryName` | parts of a path |
| `GetTempPath`, `GetRandomFileName` | temporary files |

## Gotchas

- One `Read` returned part of the data (there is a test with a stream giving one byte at a time).
- After writing, the position is at the end: reading reports "end".
- `Path.Combine` with an absolute second part drops the first.
- `StreamWriter` without `Flush`: stream length 0.
- `File.WriteAllText` writes UTF-8 **without BOM** by default.
- `File.Delete` of a missing file does not throw.

### Non-obvious results

```csharp
// the file contains "abcdef"
using (var s = new FileStream(path, FileMode.OpenOrCreate)) s.Write("X"u8);
File.ReadAllText(path);                       // "Xbcdef" - the old tail stays

File.Delete("missing.txt");                   // no error
File.Delete("no-such-dir/missing.txt");       // DirectoryNotFoundException

new FileStream(path, FileMode.Append, FileAccess.ReadWrite);   // ArgumentException
File.Move(source, existingTarget);            // IOException without overwrite: true
File.WriteAllText(path, "a", Encoding.UTF8);  // 4 bytes: a BOM is written
Path.GetExtension("x.tar.gz");                // ".gz"
```

`OpenOrCreate` does not empty the file; use `Create` to replace. `Append` works only with write access. Verified by [ReferenceFactsTests](code/Tests/Tests.cs).

## RandomAccess

Reading at an offset through a handle, without a shared stream position:

```csharp
public static class Records
{
    // No shared Position: the offset travels with every call.
    public static int ReadAt(SafeFileHandle handle, long index)
    {
        Span<byte> buffer = stackalloc byte[sizeof(int)];
        var total = 0;
        while (total < buffer.Length)
        {
            var read = RandomAccess.Read(handle, buffer[total..], index * sizeof(int) + total);
            if (read == 0) throw new EndOfStreamException();
            total += read;
        }
        return BitConverter.ToInt32(buffer);
    }
}
```

[Ex06_Other.cs](code/Examples/Ex06_Other.cs)

Like `Stream.Read`, `RandomAccess.Read` may return less than requested, hence the loop.

## Memory-mapped files

The file is mapped into the address space and accessed by offset:

```csharp
public static class Mapped
{
    public static void WriteByte(string path, long offset, byte value)
    {
        using var map = MemoryMappedFile.CreateFromFile(path, FileMode.Open);
        using var view = map.CreateViewAccessor();
        view.Write(offset, value);
    }
}
```

[Ex06_Other.cs](code/Examples/Ex06_Other.cs)

Useful for large files with random access. For ordinary sequential reading streams are simpler.

## ZIP archives

Pack and unpack a whole directory:

```csharp
public static class Archives
{
    public static void Pack(string sourceDirectory, string zipPath) =>
        ZipFile.CreateFromDirectory(sourceDirectory, zipPath);

    public static void Unpack(string zipPath, string targetDirectory) =>
        ZipFile.ExtractToDirectory(zipPath, targetDirectory);

    // For untrusted archives check the declared total size before extracting.
    public static long DeclaredSize(string zipPath)
    {
        using var archive = ZipFile.OpenRead(zipPath);
        return archive.Entries.Sum(entry => entry.Length);
    }
}
```

[Ex06_Other.cs](code/Examples/Ex06_Other.cs)

Extraction throws `IOException` if an entry would land outside the target folder and, unless overwriting is allowed, if a file already exists. That does not protect against a zip bomb: check sizes. The size declared in an archive is no guarantee for hostile input either, so limit the bytes actually written too.

## File.Replace

Replace a file with another and keep the previous content:

```csharp
public static class Replacement
{
    // The previous content of the target ends up in the backup file.
    public static void Swap(string newFile, string target, string backup) =>
        File.Replace(newFile, target, backup);
}
```

[Ex06_Other.cs](code/Examples/Ex06_Other.cs)

Unlike an overwriting `File.Move`, a backup remains, and the target must already exist.

## Directory walks, attributes and links

`EnumerationOptions` controls the walk:

```csharp
public static class Walk
{
    public static IEnumerable<string> Logs(string root) => Directory.EnumerateFiles(root, "*.log", new EnumerationOptions
    {
        RecurseSubdirectories = true,
        IgnoreInaccessible = true,
        AttributesToSkip = FileAttributes.Hidden | FileAttributes.System,
    });

    public static bool IsDirectory(string path) => File.GetAttributes(path).HasFlag(FileAttributes.Directory);

    // Returns null when the path is not a link.
    public static string? LinkTarget(string path) =>
        File.ResolveLinkTarget(path, returnFinalTarget: true)?.FullName;
}
```

[Ex06_Other.cs](code/Examples/Ex06_Other.cs)

By default `RecurseSubdirectories` is `false`, `IgnoreInaccessible` is `true`, `AttributesToSkip` is `Hidden | System`. `File.CreateSymbolicLink` creates a link; on Windows that may require privileges, so the example does not create one. With foreign paths remember that a link may lead outside the folder.

## ReadAtLeastAsync

When you need a minimum and may take the surplus at once:

```csharp
public static class Chunks
{
    // Waits for a minimum but may take more if the buffer has room.
    public static async Task<int> ReadHeaderAsync(Stream stream, Memory<byte> buffer, int minimum, CancellationToken token = default) =>
        await stream.ReadAtLeastAsync(buffer, minimum, throwOnEndOfStream: true, token);
}
```

[Ex06_Other.cs](code/Examples/Ex06_Other.cs)

Unlike `ReadExactlyAsync` it may read past the minimum: account for the extra bytes.

## Free space and standard input

Drive information and binary standard input:

```csharp
public static class Host
{
    public static long FreeBytes(string path) => new DriveInfo(Path.GetPathRoot(Path.GetFullPath(path))!).AvailableFreeSpace;

    // Binary-safe copy of standard input, without text decoding.
    public static async Task CopyStdinAsync(Stream destination, CancellationToken token = default)
    {
        await using var input = Console.OpenStandardInput();
        await input.CopyToAsync(destination, token);
    }
}
```

[Ex06_Other.cs](code/Examples/Ex06_Other.cs)

Checking free space does not guarantee a write succeeds: handle `IOException`. `CopyStdinAsync` has no test because it depends on the launch environment.

## Code review checklist

- A stream, reader or writer is created without `using`/`await using`; data written through a `StreamWriter` is read before `Flush`/`Dispose`.
- One `Read`/`ReadAsync` call is treated as "read everything": a loop, `ReadExactly` or `ReadAtLeast` is needed.
- Paths are glued with `+` or with `Path.Combine` from untrusted input (an absolute second part drops the first); there is no check that the result stays inside the expected folder.
- The target file is overwritten in place where a temporary file and `File.Move(..., overwrite: true)` with a retry are needed.
- The encoding is implicit where the format requires a specific one (a BOM for a consumer that expects it, or no BOM).
- `File.Exists` before opening is used as a guarantee (the file can disappear in between): handle `IOException` instead.
- Extracting an untrusted archive without size limits; `FileSystemWatcher` without handling `Error`.

## Trade-offs and alternatives

| Task | Better |
|---|---|
| structured data with updates | a database (SQLite etc.) |
| files in a web app with several instances | object storage |
| a very large file with random access | `MemoryMappedFile` |

## Interview questions

**1. Trick: does `Read` fill the whole buffer?**

<details><summary>Answer</summary>

Not necessarily.

</details>

**2. `ReadAllLines` versus `ReadLines`?**

<details><summary>Answer</summary>

The first loads everything, the second yields while reading.

</details>

**3. Does `Flush()` guarantee a disk write?**

<details><summary>Answer</summary>

No, you need `Flush(true)`.

</details>

**4. How do you replace a file without a half-written state?**

<details><summary>Answer</summary>

A temporary file next to it and `File.Move` with `overwrite`.

</details>

**5. What is path traversal?**

<details><summary>Answer</summary>

Escaping the allowed folder through a supplied path.

</details>

**6. Why `leaveOpen`?**

<details><summary>Answer</summary>

So the wrapper does not close the underlying stream.

</details>

**7. Why does `File.Exists` not protect from errors?**

<details><summary>Answer</summary>

The state may change between check and open.

</details>

**8. How do you hash a large file?**

<details><summary>Answer</summary>

`SHA256.HashDataAsync` over a stream.

</details>

**9. `CreateNew` versus `Create`?**

<details><summary>Answer</summary>

The first refuses an existing file.

</details>

**10. Why specify the encoding?**

<details><summary>Answer</summary>

Bytes do not become correct text without agreeing on one.

</details>

## Cheat sheet

- `await using` for streams.
- Exactly N bytes: `ReadExactlyAsync`.
- Pumping: `CopyToAsync`.
- Never use foreign file names as paths.
- Limit input size.

## Related materials

- [File storage design](../../../system-design/recipes/file-storage/overview.en.md)

## Sources

- [FileMode](https://learn.microsoft.com/dotnet/api/system.io.filemode)
- [FileStream.Flush](https://learn.microsoft.com/dotnet/api/system.io.filestream.flush)
- [FileSystemWatcher](https://learn.microsoft.com/dotnet/api/system.io.filesystemwatcher)
- [RandomAccess.Read](https://learn.microsoft.com/dotnet/api/system.io.randomaccess.read)
- [ZipFile.ExtractToDirectory](https://learn.microsoft.com/dotnet/api/system.io.compression.zipfile.extracttodirectory)
- [EnumerationOptions.AttributesToSkip](https://learn.microsoft.com/dotnet/api/system.io.enumerationoptions.attributestoskip)
- [File.Replace](https://learn.microsoft.com/dotnet/api/system.io.file.replace)
- [MemoryMappedFile](https://learn.microsoft.com/dotnet/api/system.io.memorymappedfiles.memorymappedfile)
