---
title: "OpenSearch.Client для .NET: экспертная теория"
lang: ru
track: opensearch
kind: library
doc: expert
slug: opensearch-net
part: 2
tags: [opensearch, dotnet, csharp, opensearch-client, client-library]
versions: "OpenSearch 3.10.1; OpenSearch.Client 2.4.0; .NET 11"
status: draft
updated: 2026-12-08
---

# OpenSearch.Client для .NET: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Что отправляет клиент

```csharp
using System.Text;
using OpenSearch.Client;

var settings = new ConnectionSettings(new Uri("http://localhost:9200"))
    .DisableDirectStreaming();
var client = new OpenSearchClient(settings);

var response = await client.SearchAsync<object>(s => s.Index("books").Size(1)
    .Query(q => q.Term(t => t.Field("author").Value("Herbert"))));
Console.WriteLine(Encoding.UTF8.GetString(response.ApiCall.RequestBodyInBytes));
```

```text
{"query":{"term":{"author":{"value":"Herbert"}}},"size":1}
```

`DisableDirectStreaming` сохраняет тела запросов и ответов и заполняет `DebugInformation`, но расходует память: включайте для отладки.

## Низкоуровневый клиент

```csharp
using OpenSearch.Client;
using OpenSearch.Net;

var client = new OpenSearchClient(new ConnectionSettings(new Uri("http://localhost:9200")));
var raw = await client.LowLevel.SearchAsync<StringResponse>("books",
    PostData.Serializable(new { query = new { match = new { title = "emma" } }, _source = new[] { "title" } }),
    new SearchRequestParameters { QueryString = { { "filter_path", "hits.hits._source" } } });
Console.WriteLine(raw.Body);
```

```text
{"hits":{"hits":[{"_source":{"title":"Emma"}}]}}
```

## Настройки соединения

| Настройка | Назначение |
|---|---|
| `StaticConnectionPool`, `SniffingConnectionPool` | несколько узлов; sniffing не нужен за балансировщиком |
| `BasicAuthentication`, `ClientCertificate` | вход |
| `ServerCertificateValidationCallback` | проверка своего CA; не возвращайте всегда `true` |
| `RequestTimeout`, `MaximumRetries`, `MaxRetryTimeout` | таймауты и повторы |
| `EnableHttpCompression` | сжатие тел |
| `DefaultMappingFor<T>` | имя индекса и свойства идентификатора для типа |
| `OpenSearch.Net.Auth.AwsSigV4` | отдельный пакет подписи для Amazon OpenSearch Service |

```csharp
builder.Services.AddSingleton<IOpenSearchClient>(_ =>
{
    var settings = new ConnectionSettings(new Uri(builder.Configuration["OpenSearch:Url"]!))
        .BasicAuthentication(builder.Configuration["OpenSearch:User"], builder.Configuration["OpenSearch:Password"])
        .RequestTimeout(TimeSpan.FromSeconds(30));
    return new OpenSearchClient(settings);
});
```

> ⚠️ Проверить: 

## Подвохи

- Без `Size` поиск возвращает 10 документов.
- `Term` по полю `text` обычно ничего не находит: используйте `keyword` или `Match`.
- Динамическое отображение сделает строку полем `text` с подполем `keyword`; агрегируйте по подполю.
- Клиент NEST и `Elastic.Clients.Elasticsearch` с OpenSearch не гарантированы.
- Новый `OpenSearchClient` на каждый запрос теряет кэш отображения типов и пулы.
- Условие с пустой строкой клиент может молча убрать из запроса: проверьте тело.

## Вопросы с собеседований

<details><summary>1. Какое время жизни у клиента?</summary>

Singleton.

→ [основы](basics.ru.md#подключение)

</details>

<details><summary>2. Зачем явное отображение?</summary>

Чтобы выбрать `text` или `keyword`.

→ [основы](basics.ru.md#отображение-индекса)

</details>

<details><summary>3. Как свойство становится именем поля?</summary>

camelCase.

→ [основы](basics.ru.md#поиск)

</details>

<details><summary>4. Бросает ли клиент исключение на 404 индекса?</summary>

Нет, по умолчанию.

→ [продвинутая](advanced.ru.md#ошибки-без-исключений)

</details>

<details><summary>5. Где искать ошибки bulk?</summary>

`ItemsWithErrors`.

→ [продвинутая](advanced.ru.md#bulk)

</details>

<details><summary>6. Что делает `BulkAll`?</summary>

Пачки, параллельность, повторы.

→ [продвинутая](advanced.ru.md#bulkall)

</details>

<details><summary>7. Как читать дальше 10 000?</summary>

`search_after` и PIT.

→ [продвинутая](advanced.ru.md#постраничное-чтение)

</details>

<details><summary>8. Что даёт `DisableDirectStreaming`?</summary>

Тела запросов в ответе.

→ [эксперт](expert.ru.md#что-отправляет-клиент)

</details>

<details><summary>9. Когда нужен `LowLevel`?</summary>

Для произвольного JSON.

→ [эксперт](expert.ru.md#низкоуровневый-клиент)

</details>

<details><summary>10. Почему `Term` не находит по `text`?</summary>

Поле разобрано на токены.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Основы OpenSearch](../../modules/01-opensearch-basics/overview.ru.md)
- [03 · Поисковые запросы](../../modules/03-search-queries/overview.ru.md)
- [05 · Индексация в большом объёме](../../modules/05-indexing-at-scale/overview.ru.md)
- [opensearch-py](../../libraries/opensearch-py/overview.ru.md)
- [C#: DI, конфигурация и логирование](../../../csharp/modules/13-di-config-logging/overview.ru.md)

## Источники

- [.NET clients](https://docs.opensearch.org/latest/clients/dot-net/)
- [opensearch-net repository](https://github.com/opensearch-project/opensearch-net)
- [OpenSearch.Client user guide](https://github.com/opensearch-project/opensearch-net/blob/main/USER_GUIDE.md)
