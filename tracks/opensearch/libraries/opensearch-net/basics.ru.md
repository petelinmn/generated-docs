---
title: "OpenSearch.Client для .NET: базовая теория"
lang: ru
track: opensearch
kind: library
doc: basics
slug: opensearch-net
part: 2
tags: [opensearch, dotnet, csharp, opensearch-client, client-library]
versions: "OpenSearch 3.10.1; OpenSearch.Client 2.4.0; .NET 11"
status: draft
updated: 2026-12-08
---

# OpenSearch.Client для .NET: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Пакет: `dotnet add package OpenSearch.Client`. Во всех фрагментах используются клиент и record `Book` из первого примера.

## Подключение

```csharp
using OpenSearch.Client;

var settings = new ConnectionSettings(new Uri("http://localhost:9200")).DefaultIndex("books");
var client = new OpenSearchClient(settings);

var info = await client.RootNodeInfoAsync();
Console.WriteLine($"{info.Version.Distribution} {info.Version.Number}");
```

```text
opensearch 3.10.1
```

Здесь узел учебный, без защиты и TLS.

## Отображение индекса

```csharp
var created = await client.Indices.CreateAsync("books", c => c
    .Settings(s => s.NumberOfReplicas(0))
    .Map<Book>(m => m.Properties(p => p
        .Number(n => n.Name(b => b.Id).Type(NumberType.Integer))
        .Text(t => t.Name(b => b.Title))
        .Keyword(k => k.Name(b => b.Author))
        .Number(n => n.Name(b => b.Year).Type(NumberType.Integer)))));
Console.WriteLine(created.Acknowledged);
```

```text
True
```

`Author` объявлен как `keyword` — по нему фильтруют и агрегируют.

## Документы

```csharp
var book = new Book(1, "Dune", "Herbert", 1965);
var indexed = await client.IndexDocumentAsync(book);
Console.WriteLine($"{indexed.Result} id={indexed.Id}");

var got = await client.GetAsync<Book>(1);
Console.WriteLine(got.Source);

await client.UpdateAsync<Book, object>(1, u => u.Doc(new { year = 1966 }));
Console.WriteLine((await client.GetAsync<Book>(1)).Source.Year);

var missing = await client.GetAsync<Book>(404);
Console.WriteLine($"found={missing.Found} valid={missing.IsValid}");
```

```text
Created id=1
Book { Id = 1, Title = Dune, Author = Herbert, Year = 1965 }
1966
found=False valid=False
```

Идентификатор берётся из свойства `Id`. Для отсутствующего документа `IsValid` тоже `false`, но это не сбой: смотрите `Found`.

## Поиск

```csharp
await client.IndexAsync(new Book(2, "Dune Messiah", "Herbert", 1969), i => i.Refresh(OpenSearch.Net.Refresh.True));
await client.IndexAsync(new Book(3, "Emma", "Austen", 1815), i => i.Refresh(OpenSearch.Net.Refresh.True));

var found = await client.SearchAsync<Book>(s => s
    .Query(q => q.Bool(b => b
        .Must(m => m.Match(t => t.Field(f => f.Title).Query("dune")))
        .Filter(f => f.Range(r => r.Field(x => x.Year).GreaterThan(1966)))))
    .Sort(o => o.Ascending(x => x.Year)));

Console.WriteLine(found.Total);
foreach (var item in found.Documents) Console.WriteLine(item.Title);
```

```text
1
Dune Messiah
```

Выражение `f => f.Title` превращается в имя поля `title`: переименование свойства меняет и запрос.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы OpenSearch](../../modules/01-opensearch-basics/overview.ru.md)
- [03 · Поисковые запросы](../../modules/03-search-queries/overview.ru.md)
- [05 · Индексация в большом объёме](../../modules/05-indexing-at-scale/overview.ru.md)
- [opensearch-py](../../libraries/opensearch-py/overview.ru.md)
- [C#: DI, конфигурация и логирование](../../../csharp/modules/13-di-config-logging/overview.ru.md)

## Источники

- [.NET clients](https://docs.opensearch.org/latest/clients/dot-net/)
- [opensearch-net repository](https://github.com/opensearch-project/opensearch-net)
- [OpenSearch.Client user guide](https://github.com/opensearch-project/opensearch-net/blob/main/USER_GUIDE.md)
