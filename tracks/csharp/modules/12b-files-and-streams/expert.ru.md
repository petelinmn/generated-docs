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

## Остальные возможности

| API | Назначение |
|---|---|
| `RandomAccess` | чтение и запись по смещению без общей позиции |
| `MemoryMappedFile.CreateFromFile` | файл, отображённый в память |
| `ZipFile.CreateFromDirectory`, `ExtractToDirectory` | архивы целиком |
| `File.Replace` | заменить файл другим с резервной копией |
| `File.GetAttributes`, `CreateSymbolicLink`, `ResolveLinkTarget` | атрибуты и ссылки |
| `EnumerationOptions` | рекурсия и фильтры обхода каталогов |
| `Stream.ReadAtLeastAsync` | прочитать не меньше заданного числа байт |
| `DriveInfo.AvailableFreeSpace` | свободное место |
| `Console.OpenStandardInput` | стандартный ввод как поток |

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
