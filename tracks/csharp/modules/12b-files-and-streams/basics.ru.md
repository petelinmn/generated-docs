---
title: "Файлы и потоки: базовая теория"
lang: ru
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

# Файлы и потоки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [async/await](../10-async-await/basics.ru.md), [`IDisposable` и `using`](../12-memory-and-gc/basics.ru.md) · **Время:** ~1,5 ч

## Три уровня API

| Задача | API |
|---|---|
| прочитать или записать маленький файл целиком | `File.ReadAllTextAsync`, `File.WriteAllTextAsync`, `ReadAllBytesAsync` |
| обработать большой текст по строкам | `File.ReadLinesAsync`, `StreamReader` |
| работать с байтами, сетью, большими объёмами | `Stream` |

`Stream` — последовательность байтов с позицией. Наследники: `FileStream`, `MemoryStream`, `NetworkStream`, `GZipStream`. `StreamReader`/`StreamWriter` превращают байты в текст по кодировке.

## По строкам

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

## Чтение потока

`Read` может вернуть **меньше**, чем запрошено, даже если данные ещё будут. Ноль означает конец. Когда нужно ровно N байт, используйте `ReadExactlyAsync`:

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

## Обязательные привычки

- `using` / `await using` для каждого потока.
- После записи в `MemoryStream` установите `Position = 0` перед чтением.
- `StreamWriter` буферизует: без `Flush` или освобождения данные не дойдут до потока.
- Пути собирайте `Path.Combine`/`Path.Join`, а не склейкой строк.
- Освобождение `StreamReader`/`StreamWriter` закрывает и нижний поток, если не задан `leaveOpen`.

## Ошибки новичка

- ❌ `ReadAllText` для гигабайтного файла.
- ❌ Один вызов `Read` и предположение, что буфер заполнен.
- ❌ `File.Exists`, а затем открытие: файл может исчезнуть между вызовами. ✅ Открывайте и обрабатывайте исключение.

## Связанные материалы

- [Память и GC](../12-memory-and-gc/overview.ru.md)

## Источники

- [File and stream I/O](https://learn.microsoft.com/dotnet/standard/io/)
- [Stream.ReadExactly](https://learn.microsoft.com/dotnet/api/system.io.stream.readexactly)
