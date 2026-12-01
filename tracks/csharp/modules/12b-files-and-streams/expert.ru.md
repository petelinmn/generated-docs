---
title: "Файлы и потоки: экспертная теория"
lang: ru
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

# Файлы и потоки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Между кодом и диском несколько буферов: `StreamWriter`, `FileStream` и кэш операционной системы. `Flush()` сбрасывает буфер потока в систему, но не гарантирует, что данные на носителе. `Flush(flushToDisk: true)` записывает на диск и все промежуточные буферы — это заметно дороже.

## Справочник

| `FileMode` | Файл есть | Файла нет |
|---|---|---|
| `CreateNew` | `IOException` | создать |
| `Create` | перезаписать | создать |
| `Open` | открыть | `FileNotFoundException` |
| `OpenOrCreate` | открыть | создать |
| `Truncate` | очистить | `FileNotFoundException` |
| `Append` | писать в конец | создать |

| Тип | Для чего |
|---|---|
| `File`, `Directory` | статические операции |
| `FileInfo`, `DirectoryInfo` | объект с метаданными |
| `FileSystemWatcher` | уведомления об изменениях; события могут теряться или повторяться |
| `BinaryReader`/`BinaryWriter` | примитивы в двоичном виде |
| `BinaryPrimitives` | числа с явным порядком байтов |
| `BufferedStream` | буфер поверх потока без своего |
| `ZipFile`, `ZipArchive`, `GZipStream`, `BrotliStream` | архивы и сжатие |

Свойства потока `CanRead`, `CanWrite`, `CanSeek` говорят, что можно делать: сетевой поток не поддерживает `Length` и `Seek`.

`Directory.EnumerateFiles` отдаёт результаты по мере обхода, `GetFiles` — собирает массив целиком.

| `FileShare` | Что разрешено другим |
|---|---|
| `None` | ничего |
| `Read` | читать (по умолчанию для большинства конструкторов) |
| `Write`, `ReadWrite` | писать; читать и писать |
| `Delete` | удалять |

| `FileStreamOptions` | Назначение |
|---|---|
| `Mode`, `Access`, `Share` | режим, доступ, совместное использование |
| `Options` | `Asynchronous`, `SequentialScan`, `RandomAccess`, `DeleteOnClose`, `WriteThrough` |
| `BufferSize` | размер буфера |
| `PreallocationSize` | заранее выделить место |
| `UnixCreateMode` | права нового файла на Unix |

| `Path` | Назначение |
|---|---|
| `Combine`, `Join` | склеить части; `Join` не отбрасывает начало |
| `GetFullPath` | абсолютный путь, раскрывает `..` |
| `GetFileName`, `GetExtension`, `GetDirectoryName` | части пути |
| `GetTempPath`, `GetRandomFileName` | временные файлы |

## Подвохи

- Один `Read` вернул часть данных (есть тест с потоком, отдающим по байту).
- После записи позиция в конце: чтение вернёт «конец».
- `Path.Combine` с абсолютной второй частью отбрасывает первую.
- `StreamWriter` без `Flush` — длина потока 0.
- `File.WriteAllText` по умолчанию пишет UTF-8 **без BOM**.
- `File.Delete` отсутствующего файла не бросает исключение.

### Неочевидные результаты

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

`OpenOrCreate` не очищает файл — для замены нужен `Create`. `Append` совместим только с доступом на запись. Проверено тестами [ReferenceFactsTests](code/Tests/Tests.cs).

## RandomAccess

Чтение по смещению через дескриптор, без общей позиции потока:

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

Как и `Stream.Read`, `RandomAccess.Read` может вернуть меньше запрошенного, поэтому нужен цикл.

## Отображение в память

Файл отображается в адресное пространство, и вы обращаетесь к нему по смещению:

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

Полезно для больших файлов с произвольным доступом. Для обычного последовательного чтения потоки проще.

## ZIP-архивы

Упаковать и распаковать каталог целиком:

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

Распаковка бросает `IOException`, если запись оказалась бы вне целевой папки, а без разрешения на перезапись — и если файл уже есть. От zip-бомбы это не защищает: проверяйте размеры. Объявленный в архиве размер тоже не гарантия для враждебного входа, поэтому ограничивайте и фактически записанный объём.

## File.Replace

Заменить файл другим и сохранить прежнее содержимое:

```csharp
public static class Replacement
{
    // The previous content of the target ends up in the backup file.
    public static void Swap(string newFile, string target, string backup) =>
        File.Replace(newFile, target, backup);
}
```

[Ex06_Other.cs](code/Examples/Ex06_Other.cs)

В отличие от `File.Move` с перезаписью, остаётся резервная копия, а целевой файл должен существовать.

## Обход каталогов, атрибуты и ссылки

`EnumerationOptions` управляет обходом:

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

По умолчанию `RecurseSubdirectories` — `false`, `IgnoreInaccessible` — `true`, `AttributesToSkip` — `Hidden | System`. `File.CreateSymbolicLink` создаёт ссылку; на Windows для этого могут требоваться права, поэтому пример её не создаёт. Для чужих путей помните, что ссылка может вести за пределы папки.

## ReadAtLeastAsync

Когда нужен минимум, а лишнее можно забрать сразу:

```csharp
public static class Chunks
{
    // Waits for a minimum but may take more if the buffer has room.
    public static async Task<int> ReadHeaderAsync(Stream stream, Memory<byte> buffer, int minimum, CancellationToken token = default) =>
        await stream.ReadAtLeastAsync(buffer, minimum, throwOnEndOfStream: true, token);
}
```

[Ex06_Other.cs](code/Examples/Ex06_Other.cs)

В отличие от `ReadExactlyAsync`, может прочитать больше минимума: лишние байты надо учесть.

## Свободное место и стандартный ввод

Сведения о диске и двоичный стандартный ввод:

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

Проверка свободного места не гарантирует успех записи: обрабатывайте `IOException`. `CopyStdinAsync` не покрыт тестом, так как зависит от окружения запуска.

## Компромиссы и альтернативы

| Задача | Лучше |
|---|---|
| структурированные данные с обновлениями | база данных (SQLite и др.) |
| файлы в веб-приложении с несколькими экземплярами | объектное хранилище |
| очень большой файл с произвольным доступом | `MemoryMappedFile` |

## Вопросы с собеседований

**1. Подвох: заполняет ли `Read` весь буфер?**

<details><summary>Ответ</summary>

Не обязательно.

</details>

**2. `ReadAllLines` против `ReadLines`?**

<details><summary>Ответ</summary>

Первый загружает всё, второй отдаёт по мере чтения.

</details>

**3. Гарантирует ли `Flush()` запись на диск?**

<details><summary>Ответ</summary>

Нет, нужен `Flush(true)`.

</details>

**4. Как заменить файл без «половинного» состояния?**

<details><summary>Ответ</summary>

Временный файл рядом и `File.Move` с `overwrite`.

</details>

**5. Что такое path traversal?**

<details><summary>Ответ</summary>

Выход за разрешённую папку через присланный путь.

</details>

**6. Зачем `leaveOpen`?**

<details><summary>Ответ</summary>

Чтобы обёртка не закрыла нижний поток.

</details>

**7. Почему `File.Exists` не защищает от ошибки?**

<details><summary>Ответ</summary>

Между проверкой и открытием состояние может измениться.

</details>

**8. Как посчитать хеш большого файла?**

<details><summary>Ответ</summary>

`SHA256.HashDataAsync` от потока.

</details>

**9. Чем `CreateNew` отличается от `Create`?**

<details><summary>Ответ</summary>

Первый отказывается от существующего файла.

</details>

**10. Почему кодировку задают явно?**

<details><summary>Ответ</summary>

Байты без договорённости о кодировке не превращаются в правильный текст.

</details>

## Шпаргалка

- `await using` для потоков.
- Ровно N байт — `ReadExactlyAsync`.
- Перекачка — `CopyToAsync`.
- Чужие имена файлов не использовать как пути.
- Ограничивать размер входа.

## Связанные материалы

- [Файловое хранилище: проектирование](../../../system-design/recipes/file-storage/overview.ru.md)

## Источники

- [FileMode](https://learn.microsoft.com/dotnet/api/system.io.filemode)
- [FileStream.Flush](https://learn.microsoft.com/dotnet/api/system.io.filestream.flush)
- [FileSystemWatcher](https://learn.microsoft.com/dotnet/api/system.io.filesystemwatcher)
- [RandomAccess.Read](https://learn.microsoft.com/dotnet/api/system.io.randomaccess.read)
- [ZipFile.ExtractToDirectory](https://learn.microsoft.com/dotnet/api/system.io.compression.zipfile.extracttodirectory)
- [EnumerationOptions.AttributesToSkip](https://learn.microsoft.com/dotnet/api/system.io.enumerationoptions.attributestoskip)
- [File.Replace](https://learn.microsoft.com/dotnet/api/system.io.file.replace)
- [MemoryMappedFile](https://learn.microsoft.com/dotnet/api/system.io.memorymappedfiles.memorymappedfile)
