---
title: "OpenSearch.Client для .NET: продвинутая теория"
lang: ru
track: opensearch
kind: library
doc: advanced
slug: opensearch-net
part: 2
tags: [opensearch, dotnet, csharp, opensearch-client, client-library]
versions: "OpenSearch 3.10.1; OpenSearch.Client 2.4.0; .NET 11"
status: draft
updated: 2026-12-08
---

# OpenSearch.Client для .NET: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Ошибки без исключений

```csharp
var bad = await client.SearchAsync<Book>(s => s.Index("no-such-index"));
Console.WriteLine($"valid={bad.IsValid} status={bad.ApiCall.HttpStatusCode} documents={bad.Documents.Count}");
Console.WriteLine(bad.ServerError?.Error.Type);
```

```text
valid=False status=404 documents=0
index_not_found_exception
```

Код не упал, а список документов пуст — так ошибка легко превращается в «ничего не найдено». Проверяйте `IsValid` и пишите в лог `DebugInformation`, либо включите исключения:

```csharp
using OpenSearch.Client;
using OpenSearch.Net;

var strict = new OpenSearchClient(new ConnectionSettings(new Uri("http://localhost:9200")).ThrowExceptions());
foreach (var index in new[] { "no-such-index", "books" })
{
    try
    {
        // Sorting on a text field is rejected by the server with 400
        var r = await strict.SearchAsync<object>(s => s.Index(index).Sort(o => o.Ascending("title")));
        Console.WriteLine($"{index}: no exception, {r.ApiCall.HttpStatusCode} valid={r.IsValid}");
    }
    catch (OpenSearchClientException e)
    {
        Console.WriteLine($"{index}: exception, {e.Response.HttpStatusCode}");
    }
}
```

```text
no-such-index: no exception, 404 valid=False
books: exception, 400
```

Исключение получено только для 400. Ответ 404 клиент считает успешным вызовом (`ApiCall.Success`), поэтому даже с `ThrowExceptions` отсутствующий индекс надо ловить проверкой `IsValid`.

## Bulk

```csharp
await client.Indices.CreateAsync("typed", c => c.Settings(s => s.NumberOfReplicas(0))
    .Map(m => m.Properties(p => p.Number(n => n.Name("n").Type(NumberType.Integer)))));

object[] docs = [new { n = 1 }, new { n = "abc" }];
var response = await client.BulkAsync(b => b.Index("typed").IndexMany(docs));

Console.WriteLine($"valid={response.IsValid} errors={response.Errors}");
foreach (var item in response.ItemsWithErrors)
    Console.WriteLine($"{item.Status} {item.Error.Type}");
```

```text
valid=False errors=True
400 mapper_parsing_exception
```

Один неверный документ не отменяет остальные: разбирайте `ItemsWithErrors`.

## BulkAll

```csharp
var numbers = Enumerable.Range(0, 2500).Select(i => new { n = i });
var pages = 0;

client.BulkAll(numbers, b => b
        .Index("nums")
        .Size(500)
        .MaxDegreeOfParallelism(4)
        .BackOffRetries(2)
        .BackOffTime("1s")
        .RefreshOnCompleted())
    .Wait(TimeSpan.FromMinutes(1), _ => Interlocked.Increment(ref pages));

var count = await client.CountAsync<object>(c => c.Index("nums"));
Console.WriteLine($"pages={pages} documents={count.Count}");
```

```text
pages=5 documents=2500
```

`BulkAll` режет последовательность на пачки, отправляет параллельно и повторяет отклонённые из-за перегрузки (429).

## Агрегации

```csharp
var stats = await client.SearchAsync<Book>(s => s
    .Size(0)
    .Aggregations(a => a
        .Terms("authors", t => t.Field(f => f.Author)
            .Aggregations(sub => sub.Min("first", m => m.Field(f => f.Year))))));

foreach (var bucket in stats.Aggregations.Terms("authors").Buckets)
    Console.WriteLine($"{bucket.Key}: {bucket.DocCount}, first {bucket.Min("first")!.Value}");
```

```text
Herbert: 2, first 1966
Austen: 1, first 1815
```

Имя агрегации при чтении должно совпадать с именем в запросе: ошибка в строке даст `null`.

## Постраничное чтение

```csharp
IReadOnlyCollection<object>? after = null;
while (true)
{
    var page = await client.SearchAsync<Dictionary<string, object>>(s =>
    {
        s.Index("nums").Size(1000).Sort(o => o.Ascending("n"));
        return after is null ? s : s.SearchAfter(after);
    });
    if (page.Hits.Count == 0) break;
    after = page.Hits.Last().Sorts;
    Console.WriteLine($"{page.Hits.Count} up to {after.First()}");
}
```

```text
1000 up to 999
1000 up to 1999
500 up to 2499
```

`search_after` продолжает с последнего значения сортировки. Для согласованного снимка добавляют Point in Time, а значения сортировки должны быть уникальны.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [01 · Основы OpenSearch](../../modules/01-opensearch-basics/overview.ru.md)
- [03 · Поисковые запросы](../../modules/03-search-queries/overview.ru.md)
- [05 · Индексация в большом объёме](../../modules/05-indexing-at-scale/overview.ru.md)
- [opensearch-py](../../libraries/opensearch-py/overview.ru.md)
- [C#: DI, конфигурация и логирование](../../../csharp/modules/13-di-config-logging/overview.ru.md)

## Источники

- [.NET clients](https://docs.opensearch.org/latest/clients/dot-net/)
- [opensearch-net repository](https://github.com/opensearch-project/opensearch-net)
- [OpenSearch.Client user guide](https://github.com/opensearch-project/opensearch-net/blob/main/USER_GUIDE.md)
