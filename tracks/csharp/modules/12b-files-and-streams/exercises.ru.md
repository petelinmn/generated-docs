---
title: "Упражнения: файлы и потоки"
lang: ru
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

# Упражнения: файлы и потоки

🌐 **Русский** · [English](exercises.en.md)

> Решения и тесты: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solution"`.

## 1. 🟢 Хеш файла

**Задача:** SHA-256 без загрузки файла в память.

<details><summary>Подсказка</summary>

Есть перегрузка хеширования, принимающая поток.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Последние строки

**Задача:** верните последние `n` строк, храня не больше `n`.

<details><summary>Подсказка</summary>

Очередь фиксированной длины. `n` положительное.

</details>

<details><summary>Решение</summary>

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

## 3. 🟡 Копирование с лимитом

**Задача:** скопируйте поток, но упадите, если он длиннее лимита.

<details><summary>Подсказка</summary>

Считайте байты и проверяйте лимит до записи очередной порции.

</details>

<details><summary>Решение</summary>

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
