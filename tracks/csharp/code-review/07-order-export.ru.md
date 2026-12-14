---
title: "07 · Выгрузка заказов в файл"
lang: ru
track: csharp
kind: code-review
doc: task
slug: 07-order-export
part: 2
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 07 · Выгрузка заказов в файл 🟡

🌐 **Русский** · [English](07-order-export.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

PR добавляет выгрузку заказов в CSV из веб-приложения.

- Имя файла приходит из запроса пользователя. Файл должен лежать в папке выгрузок `directory`.
- Формат: разделитель `;`, первая строка — заголовок, в числах десятичная точка. Значения с `;`, кавычками или переводом строки заключаются в кавычки, кавычки внутри удваиваются.
- После возврата из метода файл полностью записан и закрыт.
- Если выгрузка не удалась, прежний файл с этим именем остаётся целым.
- Метод вызывается из обработчика запроса и не должен занимать поток ожиданием.
- Заказов несколько тысяч, в память они помещаются.

## Код

`OrderExport.cs`:

```csharp
namespace Shop.Export;

public sealed record OrderRow(int Id, string Customer, decimal Total);

public interface IOrderSource
{
    Task<IReadOnlyList<OrderRow>> LoadAsync(CancellationToken ct);
}

public sealed class OrderExporter(IOrderSource source, string directory)
{
    public async Task<string> ExportAsync(string fileName, CancellationToken ct = default)
    {
        var path = Path.Combine(directory, fileName);
        var writer = new StreamWriter(path);

        await writer.WriteLineAsync("id;customer;total");

        var orders = source.LoadAsync(ct).Result;

        foreach (var order in orders)
        {
            await writer.WriteLineAsync($"{order.Id};{order.Customer};{order.Total}");
        }

        return path;
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**6 проблем:** 2 блокера и 4 важные. Ещё есть два места, которые выглядят подозрительно, но верны.

</details>

<details><summary>Проблема 1</summary>

**Строка 14 · блокер · имя файла выводит за пределы папки**

`Path.Combine` просто склеивает части. Имя `../appsettings.json` или абсолютный путь дают запись в любое место, доступное процессу.

Исправление: принимать только имя без каталогов (`fileName == Path.GetFileName(fileName)`, не `.` и не `..`), а ещё лучше — генерировать имя на сервере.

**Комментарий к PR:** «Блокер: path traversal. Пользователь может перезаписать любой файл приложения».

</details>

<details><summary>Проблема 2</summary>

**Строка 15 · блокер · `StreamWriter` не закрывается**

Нет ни `using`, ни `Dispose`. Остаток буфера не попадает на диск: маленький файл остаётся пустым, большой — обрезанным, а файл остаётся открытым до сборки мусора. Финализатор буфер не спасёт: у `StreamWriter` его нет.

Исправление: `await using var writer = …`, причём запись должна завершиться до `return`.

**Комментарий к PR:** «Блокер: writer не освобождается, файл будет обрезан».

</details>

<details><summary>Проблема 3</summary>

**Строка 15 · важно · запись сразу в целевой файл**

Конструктор `StreamWriter` обнуляет существующий файл ещё до загрузки данных. Если база недоступна, пользователь теряет прежнюю выгрузку и получает пустой файл.

Исправление: сначала загрузить данные, писать во временный файл в той же папке и заменить им целевой через `File.Move(..., overwrite: true)`.

**Комментарий к PR:** «Прежний файл уничтожается до того, как мы получили данные. Нужна запись через временный файл».

</details>

<details><summary>Проблема 4</summary>

**Строка 19 · важно · `.Result` вместо `await`**

Поток пула заблокирован на всё время запроса к базе. Под нагрузкой это исчерпывает пул, а исключения приходят завёрнутыми в `AggregateException`. В средах с контекстом синхронизации такой код ещё и зависает.

Исправление: `await source.LoadAsync(ct)`.

**Комментарий к PR:** «`.Result` в async-методе: блокируем поток пула. Нужен `await`».

</details>

<details><summary>Проблема 5</summary>

**Строка 23 · важно · значения не экранируются**

Покупатель `Smith; John` даёт строку из четырёх колонок вместо трёх, а имя с переводом строки — лишнюю запись.

Исправление: заключать такие значения в кавычки и удваивать кавычки внутри, либо использовать библиотеку для CSV.

**Комментарий к PR:** «Имя с `;` сломает файл. Нужно экранирование».

</details>

<details><summary>Проблема 6</summary>

**Строка 23 · важно · число форматируется по культуре сервера**

Интерполяция использует текущую культуру: в `de-DE` сумма запишется как `10,5`, хотя формат требует точку.

Исправление: `order.Total.ToString(CultureInfo.InvariantCulture)` или `string.Create(CultureInfo.InvariantCulture, $"…")`.

**Комментарий к PR:** «Формат чисел зависит от локали сервера. Нужна `InvariantCulture`».

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

- **Строка 19.** Все заказы загружаются в память списком. По требованиям их несколько тысяч, поэтому потоковая выгрузка не нужна.
- **Строка 23.** Запись по одной строке не означает обращение к диску на каждой: `StreamWriter` накапливает буфер.

</details>

<details><summary>Замечания вне счёта</summary>

Токен отмены не передаётся в запись. Значения, начинающиеся с `=`, `+`, `-` или `@`, табличный редактор может выполнить как формулу (CSV injection): если файл открывают в Excel, это стоит обсудить.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/OrderExport.cs](code/Fixed/OrderExport.cs), [code/Tests/ExportTests.cs](code/Tests/ExportTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~ExportTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [12b · Файлы и потоки](../modules/12b-files-and-streams/overview.ru.md)
- [12 · Память и GC](../modules/12-memory-and-gc/overview.ru.md)
- [10 · Async/await](../modules/10-async-await/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [StreamWriter](https://learn.microsoft.com/en-us/dotnet/api/system.io.streamwriter)
- [Path.Combine](https://learn.microsoft.com/en-us/dotnet/api/system.io.path.combine)
- [File.Move](https://learn.microsoft.com/en-us/dotnet/api/system.io.file.move)

</details>
