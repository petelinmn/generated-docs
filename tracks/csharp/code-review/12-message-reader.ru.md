---
title: "12 · Чтение сообщений из потока"
lang: ru
track: csharp
kind: code-review
doc: task
slug: 12-message-reader
part: 3
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 12 · Чтение сообщений из потока 🔴

🌐 **Русский** · [English](12-message-reader.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

PR добавляет чтение сообщений собственного протокола из сетевого соединения.

- Сообщение: 4 байта длины (big-endian), затем тело в UTF-8.
- Тело не длиннее 64 КиБ. Другая сторона недоверенная.
- Сетевой поток может отдавать данные любыми порциями.
- Конец потока между сообщениями — нормальное завершение (`null`), внутри сообщения — ошибка.
- Вызывающий код может хранить результат `ReadAsync` сколько угодно.
- Отмена работает и при обходе `ReadTextsAsync`.
- Код на горячем пути, лишние аллокации нежелательны.

## Код

`MessageReader.cs`:

```csharp
using System.Buffers;
using System.Buffers.Binary;
using System.Text;

namespace Shop.Protocol;

public sealed class MessageReader(Stream stream)
{
    private const int MaxLength = 64 * 1024;

    public async Task<ReadOnlyMemory<byte>?> ReadAsync(CancellationToken ct = default)
    {
        var header = new byte[4];
        var read = await stream.ReadAsync(header, ct);

        if (read == 0)
        {
            return null;
        }

        var length = BinaryPrimitives.ReadInt32BigEndian(header);
        var buffer = ArrayPool<byte>.Shared.Rent(length);

        await stream.ReadAsync(buffer.AsMemory(0, length), ct);
        ArrayPool<byte>.Shared.Return(buffer);

        return buffer.AsMemory(0, length);
    }

    public async IAsyncEnumerable<string> ReadTextsAsync(CancellationToken ct = default)
    {
        while (await ReadAsync(ct) is { } message)
        {
            yield return Encoding.ASCII.GetString(message.Span);
        }
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**6 проблем:** 4 блокера и 2 важные. Ещё есть два места, которые выглядят подозрительно, но верны.

</details>

<details><summary>Проблема 1</summary>

**Строки 14–19 · блокер · заголовок может прийти по частям**

`ReadAsync` возвращает **не больше** запрошенного. Если пришло 3 байта из 4, остаток заголовка остаётся нулями, длина вычисляется неверно, и весь дальнейший разбор сбит.

Исправление: `ReadAtLeastAsync(header, 4, throwOnEndOfStream: false)`, отдельно обработать 0 байт и неполный заголовок.

**Комментарий к PR:** «Блокер: результат `ReadAsync` может быть меньше 4. Нужен `ReadAtLeastAsync`».

</details>

<details><summary>Проблема 2</summary>

**Строки 21–22 · блокер · длина не проверяется**

Число присылает другая сторона. Отрицательное даёт исключение из `Rent`, а близкое к 2 ГБ заставляет выделить огромный буфер: это отказ в обслуживании четырьмя байтами. Константа `MaxLength` объявлена, но не используется.

Исправление: проверить `0 <= length <= MaxLength` до выделения памяти.

**Комментарий к PR:** «Блокер: `MaxLength` не применяется, клиент может запросить 2 ГБ».

</details>

<details><summary>Проблема 3</summary>

**Строка 24 · блокер · тело читается одним вызовом**

Та же ошибка, что и с заголовком: часть тела не дочитана. Вместо неё в буфере мусор от предыдущих пользователей пула, а непрочитанные байты будут приняты за следующий заголовок.

Исправление: `await stream.ReadExactlyAsync(body, ct)`.

**Комментарий к PR:** «Блокер: один `ReadAsync` не гарантирует всё тело. Нужен `ReadExactlyAsync`».

</details>

<details><summary>Проблема 4</summary>

**Строки 25–27 · блокер · буфер возвращён в пул и отдан наружу**

После `Return` массив принадлежит пулу: его получит следующий `Rent` и перезапишет. Вызывающий код видит чужие данные, причём только под нагрузкой или на следующем сообщении.

Исправление: вернуть собственный массив точной длины. Если нужна экономия, отдавать `IMemoryOwner<byte>` (`MemoryPool<byte>`), чтобы вызывающий сам освободил буфер.

**Комментарий к PR:** «Блокер: use-after-return. Возвращённый в пул буфер нельзя отдавать наружу».

</details>

<details><summary>Проблема 5</summary>

**Строка 30 · важно · нет `[EnumeratorCancellation]`**

Токен, переданный через `WithCancellation`, в метод не попадает: обход не отменяется. Компилятор предупреждает об этом (`CS8425`).

Исправление: `[EnumeratorCancellation] CancellationToken ct = default`.

**Комментарий к PR:** «Без `[EnumeratorCancellation]` `WithCancellation` ничего не делает».

</details>

<details><summary>Проблема 6</summary>

**Строка 34 · важно · ASCII вместо UTF-8**

Все символы вне ASCII превращаются в `?`: текст портится без всякой ошибки.

Исправление: `Encoding.UTF8.GetString`.

**Комментарий к PR:** «По протоколу тело в UTF-8, а декодируем как ASCII».

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

- **Строка 13.** `new byte[4]` на каждое сообщение — маленькая аллокация. Её можно убрать, переиспользуя поле, но на фоне тела и строки это не проблема.
- **Строки 16–19.** `null` при `read == 0` правилен: это конец потока на границе сообщений.

</details>

<details><summary>Замечания вне счёта</summary>

Если `ReadAsync` бросит исключение, арендованный буфер не вернётся в пул. Это не утечка (его соберёт GC), но пул опустеет. Нет ограничения по времени на медленного клиента. Для высоконагруженного разбора протоколов есть `System.IO.Pipelines`.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/MessageReader.cs](code/Fixed/MessageReader.cs), [code/Tests/ReaderTests.cs](code/Tests/ReaderTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~ReaderTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [12a · Span и Memory](../modules/12a-span-and-memory/overview.ru.md)
- [12b · Файлы и потоки](../modules/12b-files-and-streams/overview.ru.md)
- [19 · Производительность](../modules/19-performance/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Stream.ReadExactlyAsync](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.readexactlyasync)
- [`ArrayPool<T>`](https://learn.microsoft.com/en-us/dotnet/api/system.buffers.arraypool-1)
- [EnumeratorCancellationAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.enumeratorcancellationattribute)

</details>
