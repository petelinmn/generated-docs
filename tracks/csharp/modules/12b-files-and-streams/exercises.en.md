---
title: "Exercises: files and streams"
lang: en
track: csharp
kind: module
doc: exercises
slug: 12b-files-and-streams
part: 2
tags: [files,streams,file-io,encoding,compression]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Exercises: files and streams

🌐 [Русский](exercises.ru.md) · **English**

> Solutions and tests: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solution"`.

## 1. 🟢 Hash a file

**Task:** SHA-256 without loading the file into memory.

<details><summary>Hint</summary>

There is a hashing overload that takes a stream.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 1: SHA-256 of a file without loading it into memory.
public static class Hashing
{
    public static async Task<string> Sha256Async(string path, CancellationToken token = default)
    {
        await using var stream = File.OpenRead(path);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream, token));
    }
}
```

[Solutions.cs](code/Solutions/Solutions.cs)

</details>

## 2. 🟡 Last lines

**Task:** return the last `n` lines keeping no more than `n`.

<details><summary>Hint</summary>

A fixed-length queue. `n` is positive.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 2: the last n lines of a text file.
public static class Tail
{
    public static IReadOnlyList<string> Last(string path, int count)
    {
        var queue = new Queue<string>(count);
        foreach (var line in File.ReadLines(path))
        {
            if (queue.Count == count) queue.Dequeue();
            queue.Enqueue(line);
        }
        return [.. queue];
    }
}
```

[Solutions.cs](code/Solutions/Solutions.cs)

</details>

## 3. 🟡 Copy with a limit

**Task:** copy a stream but fail if it is longer than the limit.

<details><summary>Hint</summary>

Count bytes and check the limit before writing each chunk.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 3: copy at most maxBytes, fail if the source is longer.
public static class Limited
{
    public static async Task<long> CopyAsync(Stream source, Stream destination, long maxBytes, CancellationToken token = default)
    {
        var buffer = new byte[81920];
        long total = 0;
        int read;
        while ((read = await source.ReadAsync(buffer, token)) > 0)
        {
            total += read;
            if (total > maxBytes) throw new InvalidDataException("Source is too large");
            await destination.WriteAsync(buffer.AsMemory(0, read), token);
        }
        return total;
    }
}
```

[Solutions.cs](code/Solutions/Solutions.cs)

</details>
