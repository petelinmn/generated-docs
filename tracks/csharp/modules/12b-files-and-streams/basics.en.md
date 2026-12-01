---
title: "Files and streams: basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 12b-files-and-streams
part: 2
tags: [files,streams,file-io,encoding,compression]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Files and streams: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [async/await](../10-async-await/basics.en.md), [`IDisposable` and `using`](../12-memory-and-gc/basics.en.md) · **Time:** ~1.5 h

## Three levels of API

| Task | API |
|---|---|
| read or write a small file at once | `File.ReadAllTextAsync`, `File.WriteAllTextAsync`, `ReadAllBytesAsync` |
| process a large text line by line | `File.ReadLinesAsync`, `StreamReader` |
| work with bytes, network, large volumes | `Stream` |

A `Stream` is a sequence of bytes with a position. Descendants include `FileStream`, `MemoryStream`, `NetworkStream`, `GZipStream`. `StreamReader`/`StreamWriter` turn bytes into text through an encoding.

## Line by line

```csharp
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
```

[Ex01_Basics.cs](code/Examples/Ex01_Basics.cs)

## Reading a stream

`Read` may return **fewer** bytes than requested even though more will come. Zero means the end. When you need exactly N bytes use `ReadExactlyAsync`:

```csharp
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
```

[Ex02_Streams.cs](code/Examples/Ex02_Streams.cs)

## Habits you need

- `using` / `await using` for every stream.
- After writing to a `MemoryStream`, set `Position = 0` before reading.
- `StreamWriter` buffers: without `Flush` or disposal the data does not reach the stream.
- Build paths with `Path.Combine`/`Path.Join`, not string concatenation.
- Disposing a `StreamReader`/`StreamWriter` closes the underlying stream too unless `leaveOpen` is set.

## Beginner mistakes

- ❌ `ReadAllText` on a gigabyte file.
- ❌ One `Read` call assuming the buffer is full.
- ❌ `File.Exists` then open: the file may disappear in between. ✅ Open and handle the exception.

## Related materials

- [Memory and GC](../12-memory-and-gc/overview.en.md)

## Sources

- [File and stream I/O](https://learn.microsoft.com/dotnet/standard/io/)
- [Stream.ReadExactly](https://learn.microsoft.com/dotnet/api/system.io.stream.readexactly)
