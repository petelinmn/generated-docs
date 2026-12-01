---
title: "Файлы и потоки: продвинутая теория"
lang: ru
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

# Файлы и потоки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Безопасная замена файла

Запись поверх существующего файла при сбое оставляет половину данных. Приём: писать во временный файл рядом и переименовать:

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

Документация `File.Move` не обещает атомарности. Переименование в пределах тома на практике заменяет файл целиком, но гарантии зависят от ОС и файловой системы; перемещение между томами — это копирование и удаление. Для критичных данных нужна база данных.

## Пути от пользователя

Имя файла из запроса может содержать `..` или быть абсолютным. `Path.Combine("root", "/etc/passwd")` **отбросит** `root`.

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

Надёжнее вообще не использовать присланное имя: генерируйте своё, а исходное храните как метаданные — см. [загрузку файлов](../../recipes/file-upload/overview.ru.md). Учтите, что файловые системы различаются чувствительностью к регистру.

## Композиция потоков

Потоки оборачивают друг друга: текст → сжатие → файл или сеть.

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

Порядок освобождения важен: `GZipStream` дописывает концовку при `Dispose`, поэтому читать результат можно только после него.

## Производительность

- `CopyToAsync` для перекачки, без загрузки всего в память.
- Для асинхронного ввода-вывода открывайте `FileStream` с `FileOptions.Asynchronous`.
- `SequentialScan` — подсказка при последовательном чтении.
- Произвольный доступ из нескольких потоков — `RandomAccess` со смещением вместо общей `Position`.
- Разбор протоколов без копирований — [`System.IO.Pipelines`](../12a-span-and-memory/overview.ru.md).

## Совместный доступ

`FileShare` определяет, что разрешено другим, пока файл открыт. Конфликт приводит к `IOException`. Поведение зависит от ОС: проверяйте на целевой. Блокировка диапазона `FileStream.Lock` на macOS не поддерживается.

## Частые ошибки

- ❌ Один `FileStream` из нескольких потоков без синхронизации.
- ❌ Ограничения на размер входных данных нет — zip-бомба или огромная загрузка забьют диск.

## Связанные материалы

- [Span и Memory](../12a-span-and-memory/overview.ru.md)

## Источники

- [FileStream](https://learn.microsoft.com/dotnet/api/system.io.filestream)
- [Path.Combine](https://learn.microsoft.com/dotnet/api/system.io.path.combine)
- [GZipStream](https://learn.microsoft.com/dotnet/api/system.io.compression.gzipstream)
