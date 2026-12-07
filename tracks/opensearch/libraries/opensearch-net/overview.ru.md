---
title: "OpenSearch.Client для .NET"
lang: ru
track: opensearch
kind: library
doc: overview
slug: opensearch-net
part: 2
levels: [1, 2, 3, 4]
tags: [opensearch, dotnet, csharp, opensearch-client, client-library]
versions: "OpenSearch 3.10.1; OpenSearch.Client 2.4.0; .NET 11"
status: draft
updated: 2026-12-07
---

# OpenSearch.Client для .NET

🌐 **Русский** · [English](overview.en.md)

> Официальные .NET-клиенты OpenSearch: типизированный `OpenSearch.Client` и низкоуровневый `OpenSearch.Net`.

## Коротко

`OpenSearch.Client` — форк клиента NEST: запросы строятся лямбдами, документы отображаются на ваши типы. Под ним лежит `OpenSearch.Net`, который отправляет произвольный JSON. Главная особенность — по умолчанию ошибки не бросают исключений: проверяйте `IsValid`. Примеры выполнены с версией 2.4.0 на OpenSearch 3.10.1 и .NET 11.

## Ключевые идеи

- Клиент потокобезопасен и регистрируется как singleton.
- Проверяйте `IsValid`: `ThrowExceptions` покрывает не все неудачи.
- Имена полей по умолчанию — camelCase от свойств.
- Отображение задавайте явно, не полагаясь на динамическое.
- Массовую запись делайте через `BulkAll`.

## Минимальный пример

```csharp
using OpenSearch.Client;

var client = new OpenSearchClient(new ConnectionSettings(new Uri("http://localhost:9200")).DefaultIndex("books"));
var response = await client.SearchAsync<Book>(s => s.Query(q => q.Match(m => m.Field(f => f.Title).Query("dune"))));
Console.WriteLine(response.IsValid ? response.Total.ToString() : response.DebugInformation);

public record Book(int Id, string Title, string Author, int Year);
```

## Когда использовать и когда нет

| Задача | Что использовать |
|---|---|
| Типизированные запросы | `OpenSearch.Client` |
| Новый эндпоинт, готовый JSON | `client.LowLevel` |
| Загрузить много документов | `BulkAll` |
| Минимум зависимостей | только `OpenSearch.Net` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | подключение, отображение, документы и поиск |
| [2. Продвинутая теория](advanced.ru.md) | проверка ошибок, bulk, агрегации, постраничность, настройки соединения и низкий уровень |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn opensearch opensearch-net level 5` |
| 6. Тесты | пока не создан — `/learn opensearch opensearch-net level 6` |

## Связанные материалы

- [01 · Основы OpenSearch](../../modules/01-opensearch-basics/overview.ru.md)
- [03 · Поисковые запросы](../../modules/03-search-queries/overview.ru.md)
- [05 · Индексация в большом объёме](../../modules/05-indexing-at-scale/overview.ru.md)
- [opensearch-py](../../libraries/opensearch-py/overview.ru.md)
- [C#: DI, конфигурация и логирование](../../../csharp/modules/13-di-config-logging/overview.ru.md)
