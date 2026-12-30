---
title: "Файлы и потоки: базовая теория"
lang: ru
track: csharp
kind: module
doc: basics
slug: 12b-files-and-streams
part: 2
tags: [files,streams,file-io,encoding,compression]
versions: ".NET 11, C# 15 (код проверен запуском на .NET 10 SDK, C# 14)"
status: verified
updated: 2026-12-30
---

# Файлы и потоки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [async/await](../10-async-await/basics.ru.md), [`IDisposable` и `using`](../12-memory-and-gc/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Почти любая программа читает конфигурацию, пишет журнал, принимает загруженный файл или разбирает данные из сети. Всё это — ввод-вывод (input/output, I/O): обмен байтами с внешним миром. В .NET для него есть три уровня инструментов, и главный навык — выбрать подходящий: прочитать маленький файл одной строкой кода, не загружать в память гигабайтный журнал и не ошибиться при чтении из сети.

Из прошлых модулей нужны два понятия: [async/await](../10-async-await/basics.ru.md) (операция ввода-вывода не блокирует поток, пока ждёт диск или сеть) и [`IDisposable` и `using`](../12-memory-and-gc/basics.ru.md) (ресурс операционной системы освобождается явно, а не сборщиком мусора когда-нибудь).

К концу модуля читатель умеет:

- выбирать между `File.ReadAllTextAsync`, `File.ReadLinesAsync` и `Stream`;
- понимать, что такое позиция потока, буфер и почему данные «не дошли» до файла;
- правильно читать поток, который отдаёт данные порциями;
- собирать пути и не выходить за пределы разрешённой папки.

## Три уровня API

Аналогия: водопровод. Можно принести ведро воды целиком (маленький файл прочитан одним вызовом), можно подставлять стакан под кран и пить по глотку (чтение по строкам), а можно работать с самим потоком воды, регулируя напор и принимая то, что пришло (`Stream`). Ведро проще, но если нужно перекачать озеро, оно не поможет.

```mermaid
flowchart LR
    A["File.ReadAllTextAsync<br/>весь файл в памяти"] --> D[(файл на диске)]
    B["File.ReadLinesAsync<br/>одна строка за раз"] --> D
    C["Stream<br/>байты порциями"] --> D
```

| Задача | API | Что в памяти |
|---|---|---|
| прочитать или записать маленький файл целиком | `File.ReadAllTextAsync`, `File.WriteAllTextAsync`, `File.ReadAllBytesAsync` | весь файл |
| обработать большой текст по строкам | `File.ReadLinesAsync`, `StreamReader` | одна строка |
| работать с байтами, сетью, большими объёмами | `Stream` | буфер выбранного размера |

**Поток (stream)** — последовательность байтов, которую читают или пишут по порядку, с текущей **позицией** (сколько байтов уже пройдено). Потоки бывают разные: `FileStream` (файл), `MemoryStream` (массив в памяти), `NetworkStream` (сетевое соединение), `GZipStream` (сжатие поверх другого потока). У всех один интерфейс, поэтому код, написанный для `Stream`, работает с любым источником. `StreamReader` и `StreamWriter` — надстройки, которые превращают байты в текст и обратно по **кодировке** (encoding): правилу соответствия символов и байтов, по умолчанию UTF-8.

## Файл целиком и по строкам

Метод `File.ReadAllTextAsync` читает весь файл в одну строку. Это удобно для конфигурации и маленьких данных, но для журнала размером в гигабайт приведёт к гигабайту в памяти. `File.ReadLinesAsync` отдаёт строки по одной через `await foreach`: в памяти в каждый момент только текущая строка.


Метод считает строки журнала, содержащие заданный текст. Сравнение `StringComparison.Ordinal` — побайтовое, без учёта культуры: быстрее и без сюрпризов.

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

Файл показан целиком; в `Program.cs` ниже он подключается как есть. Разбор вывода — после запускаемого примера.

## Чтение потока: порции и позиция

Первое неочевидное свойство потока: **`Read` может вернуть меньше байтов, чем запрошено**, даже если данные ещё будут. Файл на диске обычно отдаёт всё сразу, а сеть — кусками, как пришли пакеты. Результат `0` означает конец потока, а не «пока пусто». Если нужно ровно N байтов, вызывайте `ReadExactlyAsync`: он повторяет чтение, пока буфер не заполнится, и бросает `EndOfStreamException`, если поток закончился раньше.

Типичная задача — протокол «кадров» (framing): перед каждым сообщением идёт 4 байта с его длиной, потому что поток байтов сам не знает, где кончается одно сообщение и начинается другое. Длина записывается в **big-endian** — старший байт первым, так принято в сетевых протоколах. Читатель обязан проверить длину: иначе чужой или повреждённый заголовок заставит выделить массив на 2 ГБ.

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

Второе свойство — **позиция**. После записи в `MemoryStream` позиция стоит в конце, и чтение с неё вернёт «конец данных». Перед чтением позицию нужно вернуть в начало: `Position = 0`.

Третье — **буферизация**. `StreamWriter` копит текст в памяти и пишет на диск порциями. Пока не вызван `Flush` или `Dispose`, файл может быть пустым. Освобождение `StreamReader`/`StreamWriter` закрывает и нижележащий поток, если не передан `leaveOpen: true`.

## Пути

Путь — тоже данные, и собирать его склейкой строк нельзя: разделитель на Windows `\`, на Linux `/`, а лишний или недостающий слеш ломает результат. `Path.Combine` и `Path.Join` сами подставляют разделитель. Разница в абсолютном втором аргументе: `Combine` считает его новым началом пути и отбрасывает всё левое, `Join` просто склеивает. Поэтому для путей, которые пришли от пользователя, безопаснее `Join` плюс проверка, что итоговый путь остался внутри корня (атака «path traversal» — `../../etc/passwd`). Такую проверку и безопасную запись через временный файл разбирает [продвинутый уровень](advanced.ru.md).

## Запускаемый пример

Пример собирает всё вместе: временная папка, чтение по строкам, `MemoryStream`, буфер `StreamWriter`, поток `TrickleStream`, который отдаёт не больше трёх байтов за вызов (как сеть), кадры и пути. Файлы `Ex01_Basics.cs` и `Ex02_Streams.cs` добавлены в проект как есть.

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

Вывод:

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

### Разбор

- `chars: 38, bytes: 38` — текст ASCII, один символ занимает один байт в UTF-8. С кириллицей байтов было бы больше, чем символов.
- `lines with 'error': 2` — `CountMatchingAsync` нашёл две строки из четырёх.
- `Position 5, Length 5` и `read at end: -1` — после записи позиция в конце, `ReadByte` вернул `-1` (конец). После `Position = 0` прочитан символ `h`.
- `before Flush: 0 bytes` и `after Flush: 8 bytes` — данные были в буфере `StreamWriter`, а не в файле.
- `one Read returned 3 bytes of 10` — один `Read` дал порцию, а `ReadExactlyAsync` дочитал все 10.
- `wire bytes: 17` — два кадра: (4 + 4) и (4 + 5) байтов. Оба сообщения прочитаны корректно, хотя поток отдавал по три байта.
- `Bad length 2147483647` — заголовок `7F FF FF FF` отвергнут проверкой, память не выделена.
- `EndOfStreamException` — заголовок обещал 5 байтов, а пришло 2: обрыв обнаружен, а не принят за данные.
- `Path.Combine("data", "/etc/passwd")` вернул `/etc/passwd`, `Path.Join` — `data/etc/passwd`. Разделитель в первой строке `data\in\a.txt` зависит от ОС (запуск на Windows).

## Когда использовать

| Ситуация | Подход |
|---|---|
| конфигурация, маленький JSON, шаблон письма | `File.ReadAllTextAsync` / `WriteAllTextAsync` |
| журнал или CSV в сотни мегабайт, обработка по строке | `File.ReadLinesAsync` |
| бинарный формат, протокол, загрузка файла от клиента | `Stream` с буфером и `ReadExactlyAsync` |
| нужен JSON из файла без загрузки в память | поток + [System.Text.Json](../12c-system-text-json/basics.ru.md) |
| не подходит: проверить `File.Exists` и затем открыть | открыть и обработать `FileNotFoundException`: файл может исчезнуть между вызовами |

| Критерий | `File.ReadAllText` | `ReadLines` | `Stream` |
|---|---|---|---|
| память | весь файл | одна строка | выбранный буфер |
| простота | максимальная | высокая | ниже |
| двоичные данные | нет | нет | да |
| сеть и сжатие | нет | нет | да (общий интерфейс) |

Аналоги в других языках: [Python `open()` и `with`](../../../python/modules/11-files-and-io/basics.ru.md) — тот же выбор между `read()` целиком и итерацией по строкам; `with` соответствует `using`.

## Попробуйте сами

1. Замените `ReadExactlyAsync` в `Frames.ReadAsync` на один вызов `stream.ReadAsync` и прогоните чтение через `TrickleStream`. Что произойдёт?
2. Не вызывайте `Flush` у `StreamWriter` в примере и не освобождайте его до проверки размера. Что покажет `after Flush`?
3. Передайте в `Frames.ReadAsync` `maxLength = 4` для кадра `ping!`. Какой тип исключения?

<details><summary>Ответы</summary>

1. Один `ReadAsync` вернёт три байта из четырёх; последний байт заголовка останется нулём, и длина прочитается как `0`. Кадр окажется пустым и без исключения, а оставшийся байт длины и полезная нагрузка будут восприняты как начало следующего кадра: поток рассинхронизируется. Дочитывать до нужного размера обязан вызывающий код, `ReadExactlyAsync` делает это за него.
2. Размер останется `0 bytes`: текст лежит в буфере. Он попадёт на диск при `Flush`, `Dispose` или закрытии потока.
3. `InvalidDataException` с текстом `Bad length 5`: длина больше разрешённого максимума, и проверка срабатывает до выделения памяти.

</details>

## Типичные ошибки новичков

- ❌ `ReadAllText` для гигабайтного файла. ✅ `ReadLinesAsync` или поток.
- ❌ Один вызов `Read` и предположение, что буфер заполнен. ✅ `ReadExactlyAsync` или цикл до результата `0`.
- ❌ Чтение `MemoryStream` сразу после записи. ✅ `Position = 0`.
- ❌ `StreamWriter` без `Flush`/`using`: файл пустой или неполный. ✅ `await using`.
- ❌ Путь из склейки строк. ✅ `Path.Join` и проверка, что результат внутри корня.
- ❌ `File.Exists`, затем открытие. ✅ Открыть и обработать исключение.

## Итоги

- Маленький файл — одним вызовом `File.*All*`; большой текст — `ReadLinesAsync`; байты, сеть, сжатие — `Stream`.
- Поток имеет позицию; после записи в `MemoryStream` её нужно вернуть в ноль.
- `Read` возвращает порцию; ровно N байтов даёт `ReadExactlyAsync`, ноль означает конец.
- Длину из внешних данных проверяют до выделения памяти.
- `StreamWriter` буферизует: `Flush` или освобождение обязательны.
- Пути собирают `Path.Join`/`Path.Combine` и проверяют границу корня.

**Дальше:** как не потерять файл при сбое записи, как сжимать данные и безопасно принимать пути — в [продвинутом уровне](advanced.ru.md); сериализация объектов в файлы — в модуле [System.Text.Json](../12c-system-text-json/basics.ru.md).

## Связанные материалы

- [Память и GC](../12-memory-and-gc/overview.ru.md)
- [async/await](../10-async-await/basics.ru.md)
- [Python: файлы и ввод-вывод](../../../python/modules/11-files-and-io/basics.ru.md)

## Источники

- [File and stream I/O](https://learn.microsoft.com/dotnet/standard/io/)
- [Stream.ReadExactly](https://learn.microsoft.com/dotnet/api/system.io.stream.readexactly)
- [Path.Combine и Path.Join](https://learn.microsoft.com/dotnet/api/system.io.path.join)
