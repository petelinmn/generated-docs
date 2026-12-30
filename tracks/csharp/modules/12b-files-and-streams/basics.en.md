---
title: "Files and streams: basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 12b-files-and-streams
part: 2
tags: [files,streams,file-io,encoding,compression]
versions: ".NET 11, C# 15 (code verified by running on .NET 10 SDK, C# 14)"
status: verified
updated: 2026-12-30
---

# Files and streams: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [async/await](../10-async-await/basics.en.md), [`IDisposable` and `using`](../12-memory-and-gc/basics.en.md) · **Time:** ~1.5 h

## What this module is about

Almost every program reads configuration, writes a log, accepts an uploaded file or parses data from the network. All of this is input/output (I/O): exchanging bytes with the outside world. .NET offers three levels of tools for it, and the main skill is picking the right one: read a small file in one line, avoid loading a gigabyte log into memory, and read from the network without mistakes.

Two ideas from earlier modules are needed: [async/await](../10-async-await/basics.en.md) (an I/O operation does not block a thread while it waits for the disk or the network) and [`IDisposable` and `using`](../12-memory-and-gc/basics.en.md) (an operating-system resource is released explicitly, not by the garbage collector at some point).

By the end of the module the reader can:

- choose between `File.ReadAllTextAsync`, `File.ReadLinesAsync` and `Stream`;
- explain stream position and buffering, and why data "did not reach" the file;
- read a stream that delivers data in pieces correctly;
- build paths and stay inside an allowed folder.

## Three levels of API

An analogy: plumbing. One can carry a whole bucket of water (a small file read in one call), hold a glass under the tap and drink sip by sip (line-by-line reading), or work with the flow itself, controlling the pressure and taking whatever arrives (`Stream`). The bucket is simpler, but it cannot move a lake.

```mermaid
flowchart LR
    A["File.ReadAllTextAsync<br/>whole file in memory"] --> D[(file on disk)]
    B["File.ReadLinesAsync<br/>one line at a time"] --> D
    C["Stream<br/>bytes in chunks"] --> D
```

| Task | API | In memory |
|---|---|---|
| read or write a small file as a whole | `File.ReadAllTextAsync`, `File.WriteAllTextAsync`, `File.ReadAllBytesAsync` | the whole file |
| process a large text line by line | `File.ReadLinesAsync`, `StreamReader` | one line |
| work with bytes, network, large volumes | `Stream` | a buffer of the chosen size |

A **stream** is a sequence of bytes that is read or written in order, with a current **position** (how many bytes have been passed). There are many kinds: `FileStream` (a file), `MemoryStream` (an array in memory), `NetworkStream` (a network connection), `GZipStream` (compression on top of another stream). They share one interface, so code written for `Stream` works with any source. `StreamReader` and `StreamWriter` are layers that turn bytes into text and back using an **encoding**: the rule mapping characters to bytes, UTF-8 by default.

## Whole file and line by line

`File.ReadAllTextAsync` reads the whole file into one string. This is convenient for configuration and small data, but a gigabyte log means a gigabyte in memory. `File.ReadLinesAsync` yields lines one by one through `await foreach`: only the current line is in memory at any moment.

```csharp
// Example: whole-file helpers versus reading line by line.
// Module: csharp/12b-files-and-streams (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Lines"
namespace Examples;

#region lines
public static class Lines
{
    // ReadLinesAsync keeps one line in memory, ReadAllLinesAsync keeps the whole file.
    public static async Task<int> CountMatchingAsync(string path, string text, CancellationToken token = default)
    {
        var count = 0;
        await foreach (var line in File.ReadLinesAsync(path, token))
            if (line.Contains(text, StringComparison.Ordinal)) count++;
        return count;
    }
}
#endregion
```

The method counts log lines that contain the given text. `StringComparison.Ordinal` compares code units without culture rules: faster and free of surprises.

The file is shown in full; `Program.cs` below includes it as is. The output is explained after the runnable example.

## Reading a stream: chunks and position

The first non-obvious property of a stream: **`Read` may return fewer bytes than requested**, even if more data will come. A file on disk usually returns everything at once, while the network delivers pieces as packets arrive. A result of `0` means the end of the stream, not "empty for now". When exactly N bytes are needed, call `ReadExactlyAsync`: it repeats the read until the buffer is full and throws `EndOfStreamException` if the stream ends first.

A typical task is message **framing**: each message is preceded by 4 bytes holding its length, because a byte stream does not know where one message ends and the next begins. The length is written in **big-endian** order, most significant byte first, as network protocols do. The reader must validate the length: otherwise a foreign or corrupted header makes it allocate a 2 GB array.

```csharp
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
```

The second property is **position**. After writing to a `MemoryStream` the position is at the end, and reading from it returns "end of data". Before reading, move the position back to the start: `Position = 0`.

The third is **buffering**. `StreamWriter` accumulates text in memory and writes to disk in chunks. Until `Flush` or `Dispose` is called, the file may be empty. Disposing a `StreamReader`/`StreamWriter` also closes the underlying stream unless `leaveOpen: true` is passed.

## Paths

A path is data too, and it must not be built by concatenating strings: the separator is `\` on Windows and `/` on Linux, and an extra or missing slash breaks the result. `Path.Combine` and `Path.Join` insert the separator themselves. They differ for an absolute second argument: `Combine` treats it as a new start and drops everything on the left, while `Join` simply concatenates. For paths that come from a user it is therefore safer to use `Join` plus a check that the final path stays inside the root (the "path traversal" attack: `../../etc/passwd`). That check and safe writing through a temporary file are covered at the [advanced level](advanced.en.md).

## Runnable example

The example combines everything: a temporary folder, line-by-line reading, `MemoryStream`, the `StreamWriter` buffer, a `TrickleStream` that returns at most three bytes per call (like a network), frames, and paths. `Ex01_Basics.cs` and `Ex02_Streams.cs` are added to the project as they are.

```csharp
using System.Text;
using Examples;

var dir = Path.Combine(Path.GetTempPath(), "files-demo-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(dir);
try
{
    // 1. Whole-file helpers
    var path = Path.Combine(dir, "log.txt");
    await File.WriteAllTextAsync(path, "start\nerror: disk\ninfo: ok\nerror: net\n");
    var text = await File.ReadAllTextAsync(path);
    Console.WriteLine($"chars: {text.Length}, bytes: {new FileInfo(path).Length}");
    Console.WriteLine($"lines with 'error': {await Lines.CountMatchingAsync(path, "error")}");

    // 2. Stream and position
    using var memory = new MemoryStream();
    memory.Write("hello"u8);
    Console.WriteLine($"after write: Position {memory.Position}, Length {memory.Length}");
    Console.WriteLine($"read at end: {memory.ReadByte()}");
    memory.Position = 0;
    Console.WriteLine($"read from start: {(char)memory.ReadByte()}");

    // 3. StreamWriter buffering
    var file2 = Path.Combine(dir, "buffer.txt");
    var writer = new StreamWriter(file2);
    writer.Write("buffered");
    Console.WriteLine($"before Flush: {new FileInfo(file2).Length} bytes");
    writer.Flush();
    Console.WriteLine($"after Flush: {new FileInfo(file2).Length} bytes");
    writer.Dispose();

    // 4. Partial reads
    var data = Encoding.UTF8.GetBytes("0123456789");
    var buffer = new byte[10];
    using var slow = new TrickleStream(data);
    var first = slow.Read(buffer, 0, buffer.Length);
    Console.WriteLine($"one Read returned {first} bytes of 10");
    using var slow2 = new TrickleStream(data);
    await slow2.ReadExactlyAsync(buffer);
    Console.WriteLine($"ReadExactly filled: {Encoding.UTF8.GetString(buffer)}");

    // 5. Frames
    using var wire = new MemoryStream();
    await Frames.WriteAsync(wire, "ping"u8.ToArray());
    await Frames.WriteAsync(wire, "pong!"u8.ToArray());
    Console.WriteLine($"wire bytes: {wire.Length}");
    wire.Position = 0;
    using var trickle = new TrickleStream(wire.ToArray());
    Console.WriteLine(Encoding.UTF8.GetString(await Frames.ReadAsync(trickle, 100)));
    Console.WriteLine(Encoding.UTF8.GetString(await Frames.ReadAsync(trickle, 100)));
    try { using var bad = new MemoryStream(new byte[] { 0x7F, 0xFF, 0xFF, 0xFF }); await Frames.ReadAsync(bad, 100); }
    catch (InvalidDataException e) { Console.WriteLine(e.Message); }
    try { using var cut = new MemoryStream(new byte[] { 0, 0, 0, 5, 1, 2 }); await Frames.ReadAsync(cut, 100); }
    catch (EndOfStreamException e) { Console.WriteLine(e.GetType().Name); }

    // 6. Paths
    Console.WriteLine(Path.Combine("data", "in", "a.txt"));
    Console.WriteLine(Path.Combine("data", "/etc/passwd"));
    Console.WriteLine(Path.Join("data", "/etc/passwd"));
    Console.WriteLine($"{Path.GetFileName("data/in/a.txt")} {Path.GetExtension("a.tar.gz")} {Path.GetFileNameWithoutExtension("a.tar.gz")}");
}
finally { Directory.Delete(dir, true); }

// A stream that returns at most 3 bytes per read, as a network does.
sealed class TrickleStream(byte[] data) : Stream
{
    int _pos;
    public override int Read(byte[] buffer, int offset, int count)
    {
        var n = Math.Min(Math.Min(3, count), data.Length - _pos);
        Array.Copy(data, _pos, buffer, offset, n);
        _pos += n;
        return n;
    }
    public override int Read(Span<byte> buffer)
    {
        var n = Math.Min(Math.Min(3, buffer.Length), data.Length - _pos);
        data.AsSpan(_pos, n).CopyTo(buffer);
        _pos += n;
        return n;
    }
    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
    public override void Flush() { }
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}
```

Output:

```text
chars: 38, bytes: 38
lines with 'error': 2
after write: Position 5, Length 5
read at end: -1
read from start: h
before Flush: 0 bytes
after Flush: 8 bytes
one Read returned 3 bytes of 10
ReadExactly filled: 0123456789
wire bytes: 17
ping
pong!
Bad length 2147483647
EndOfStreamException
data\in\a.txt
/etc/passwd
data/etc/passwd
a.txt .gz a.tar
```

### Walk-through

- `chars: 38, bytes: 38` — the text is ASCII, one character takes one byte in UTF-8. With Cyrillic there would be more bytes than characters.
- `lines with 'error': 2` — `CountMatchingAsync` found two lines out of four.
- `Position 5, Length 5` and `read at end: -1` — after writing, the position is at the end, and `ReadByte` returned `-1` (end). After `Position = 0` the character `h` is read.
- `before Flush: 0 bytes` and `after Flush: 8 bytes` — the data was in the `StreamWriter` buffer, not in the file.
- `one Read returned 3 bytes of 10` — one `Read` gave a chunk, while `ReadExactlyAsync` collected all 10.
- `wire bytes: 17` — two frames: (4 + 4) and (4 + 5) bytes. Both messages are read correctly although the stream delivered three bytes at a time.
- `Bad length 2147483647` — the header `7F FF FF FF` is rejected by the check, no memory is allocated.
- `EndOfStreamException` — the header promised 5 bytes but only 2 arrived: the truncation is detected rather than taken for data.
- `Path.Combine("data", "/etc/passwd")` returned `/etc/passwd`, `Path.Join` returned `data/etc/passwd`. The separator in the first line `data\in\a.txt` depends on the OS (run on Windows).

## When to use

| Situation | Approach |
|---|---|
| configuration, small JSON, an email template | `File.ReadAllTextAsync` / `WriteAllTextAsync` |
| a log or CSV of hundreds of megabytes, processed per line | `File.ReadLinesAsync` |
| a binary format, a protocol, a file uploaded by a client | `Stream` with a buffer and `ReadExactlyAsync` |
| JSON from a file without loading it into memory | stream + [System.Text.Json](../12c-system-text-json/basics.en.md) |
| not suitable: check `File.Exists` and then open | open and handle `FileNotFoundException`: the file may vanish between the calls |

| Criterion | `File.ReadAllText` | `ReadLines` | `Stream` |
|---|---|---|---|
| memory | whole file | one line | the chosen buffer |
| simplicity | highest | high | lower |
| binary data | no | no | yes |
| network and compression | no | no | yes (shared interface) |

Analogues in other languages: [Python `open()` and `with`](../../../python/modules/11-files-and-io/basics.en.md) — the same choice between `read()` as a whole and iterating over lines; `with` corresponds to `using`.

## Try it yourself

1. Replace `ReadExactlyAsync` in `Frames.ReadAsync` with a single `stream.ReadAsync` call and run the read through `TrickleStream`. What happens?
2. Do not call `Flush` on the `StreamWriter` in the example and do not dispose it before checking the size. What does `after Flush` show?
3. Pass `maxLength = 4` to `Frames.ReadAsync` for the frame `ping!`. Which exception type?

<details><summary>Answers</summary>

1. One `ReadAsync` returns three bytes of four; the last header byte stays zero, and the length is read as `0`. The frame is empty with no exception, while the remaining length byte and the payload are taken as the start of the next frame: the stream gets out of sync. The caller must keep reading up to the required size; `ReadExactlyAsync` does that for it.
2. The size stays `0 bytes`: the text sits in the buffer. It reaches the disk on `Flush`, `Dispose` or closing the stream.
3. `InvalidDataException` with the text `Bad length 5`: the length exceeds the allowed maximum, and the check fires before any memory is allocated.

</details>

## Common beginner mistakes

- ❌ `ReadAllText` for a gigabyte file. ✅ `ReadLinesAsync` or a stream.
- ❌ One `Read` call, assuming the buffer is full. ✅ `ReadExactlyAsync` or a loop until the result is `0`.
- ❌ Reading a `MemoryStream` right after writing. ✅ `Position = 0`.
- ❌ `StreamWriter` without `Flush`/`using`: the file is empty or incomplete. ✅ `await using`.
- ❌ A path built by string concatenation. ✅ `Path.Join` and a check that the result is inside the root.
- ❌ `File.Exists`, then open. ✅ Open and handle the exception.

## Summary

- A small file — one `File.*All*` call; a large text — `ReadLinesAsync`; bytes, network, compression — `Stream`.
- A stream has a position; after writing to a `MemoryStream` it must be moved back to zero.
- `Read` returns a chunk; exactly N bytes come from `ReadExactlyAsync`, and zero means the end.
- A length taken from external data is validated before allocating memory.
- `StreamWriter` buffers: `Flush` or disposal is required.
- Paths are built with `Path.Join`/`Path.Combine` and checked against the root boundary.

**Next:** how not to lose a file when a write fails, how to compress data and accept paths safely — at the [advanced level](advanced.en.md); serializing objects to files — in the [System.Text.Json](../12c-system-text-json/basics.en.md) module.

## Related materials

- [Memory and GC](../12-memory-and-gc/overview.en.md)
- [async/await](../10-async-await/basics.en.md)
- [Python: files and I/O](../../../python/modules/11-files-and-io/basics.en.md)

## Sources

- [File and stream I/O](https://learn.microsoft.com/dotnet/standard/io/)
- [Stream.ReadExactly](https://learn.microsoft.com/dotnet/api/system.io.stream.readexactly)
- [Path.Combine and Path.Join](https://learn.microsoft.com/dotnet/api/system.io.path.join)
