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

## Other features

| API | Purpose |
|---|---|
| `RandomAccess` | read and write at an offset without a shared position |
| `MemoryMappedFile.CreateFromFile` | a memory-mapped file |
| `ZipFile.CreateFromDirectory`, `ExtractToDirectory` | whole archives |
| `File.Replace` | replace a file with another keeping a backup |
| `File.GetAttributes`, `CreateSymbolicLink`, `ResolveLinkTarget` | attributes and links |
| `EnumerationOptions` | recursion and filters for directory walks |
| `Stream.ReadAtLeastAsync` | read at least the given number of bytes |
| `DriveInfo.AvailableFreeSpace` | free space |
| `Console.OpenStandardInput` | standard input as a stream |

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
