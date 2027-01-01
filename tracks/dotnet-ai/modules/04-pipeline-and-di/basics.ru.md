---
title: "04 · Конвейер и внедрение зависимостей: базовая теория"
lang: ru
track: dotnet-ai
kind: module
doc: basics
slug: 04-pipeline-and-di
part: 1
tags: [dotnet, llm, middleware, dependency-injection, caching, retry]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 04 · Конвейер и внедрение зависимостей: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [вызов инструментов](../03-tool-calling/overview.ru.md), [внедрение зависимостей](../../../csharp/modules/13-di-config-logging/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В прошлых модулях клиент создавался прямо в программе. В приложении магазина к модели обращаются десятки мест, и всем нужно одно и то же: журнал, кэш, инструменты. Слой `UseFunctionInvocation` из [модуля 03](../03-tool-calling/overview.ru.md) — частный случай общего приёма. После модуля читатель умеет:

- собрать клиента из слоёв;
- зарегистрировать его в контейнере и получить в сервисе;
- добавить кэш и журнал, не трогая код вызовов.

## Модель: матрёшка

Каждая кукла — `IChatClient`, внутри неё следующая, в самой середине — модель. Запрос проходит снаружи внутрь, ответ — обратно. Любая кукла может что-то записать, изменить или ответить сама, не открывая следующую. Так кэш экономит деньги: ответ найден, и до модели дело не дошло.

```mermaid
flowchart LR
  S["SupportService"] --> C["кэш"]
  C --> L["журнал"]
  L --> M["модель"]
  C -. "ответ уже есть" .-> S
```

В ASP.NET Core так же устроены middleware веб-запроса.

## Подготовка

Рядом с `app.cs` лежит подставной клиент из [модуля 01](../01-first-chat/overview.ru.md).

<details>
<summary>Файл `FakeChatClient.cs` — тот же, что в модуле 01</summary>


`FakeChatClient.cs`:

```csharp
using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

/// <summary>A model without a network: the answer is computed by your function.</summary>
public sealed class FakeChatClient(Func<IList<ChatMessage>, ChatOptions?, ChatMessage> reply) : IChatClient
{
    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(new ChatResponse(reply([.. messages], options)));

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var message = reply([.. messages], options);
        if (message.Text.Length == 0)                       // a tool call comes in one piece
        {
            yield return new ChatResponseUpdate(message.Role, message.Contents);
            yield break;
        }
        foreach (var word in message.Text.Split(' '))
        {
            await Task.Delay(1, cancellationToken);
            yield return new ChatResponseUpdate(ChatRole.Assistant, word + " ");
        }
    }

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose() { }
}
```


</details>

## Порядок слоёв

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using IChatClient model = new FakeChatClient((_, _) =>
{
    Console.WriteLine("    model");
    return new(ChatRole.Assistant, "Tomorrow.");
});

using IChatClient client = model.AsBuilder()
    .Use(inner => new Trace("outer", inner))
    .Use(inner => new Trace("inner", inner))
    .Build();
Console.WriteLine(await client.GetResponseAsync("When will the tea arrive?"));

sealed class Trace(string name, IChatClient inner) : DelegatingChatClient(inner)
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"  {name}: request");
        var response = await base.GetResponseAsync(messages, options, cancellationToken);
        Console.WriteLine($"  {name}: response");
        return response;
    }
}
```

```text
  outer: request
  inner: request
    model
  inner: response
  outer: response
Tomorrow.
```

Слой, добавленный первым, оказался внешним: он первым видит запрос и последним — ответ. `DelegatingChatClient` передаёт все вызовы внутрь, а `Trace` добавляет к ним печать.

## В контейнере

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package Microsoft.Extensions.Hosting@11.0.0
#:package Microsoft.Extensions.Caching.Memory@11.0.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder();
builder.Logging.ClearProviders().AddSimpleConsole(o => o.SingleLine = true).SetMinimumLevel(LogLevel.Debug);

builder.Services.AddDistributedMemoryCache();
builder.Services
    .AddChatClient(new FakeChatClient((_, _) =>
    {
        Console.WriteLine("the model is working");          // with a real provider this costs money
        return new(ChatRole.Assistant, "You have 30 days to return the tea.");
    }))
    .UseDistributedCache()
    .UseLogging();
builder.Services.AddSingleton<SupportService>();

using var host = builder.Build();
var support = host.Services.GetRequiredService<SupportService>();
Console.WriteLine(await support.AnswerAsync("How do I return the tea?"));
Console.WriteLine(await support.AnswerAsync("How do I return the tea?"));

sealed class SupportService(IChatClient client)
{
    private static readonly ChatOptions Options = new() { Instructions = "You help customers of a tea shop." };

    public async Task<string> AnswerAsync(string question, CancellationToken cancellationToken = default) =>
        (await client.GetResponseAsync(question, Options, cancellationToken)).Text;
}
```

```text
the model is working
dbug: Microsoft.Extensions.AI.LoggingChatClient[1723383095] GetResponseAsync invoked.
dbug: Microsoft.Extensions.AI.LoggingChatClient[1553703230] GetResponseAsync completed.
You have 30 days to return the tea.
You have 30 days to return the tea.
```

- `AddChatClient` возвращает тот же построитель, и слои добавляются прямо при регистрации. По умолчанию клиент — один на приложение.
- `SupportService` просит `IChatClient` и не знает ни о поставщике, ни о слоях. Поставщика меняют в одном месте.
- «the model is working» напечатано один раз: второй ответ взят из кэша. Кэш внешний, поэтому и журнал второй раз молчит. Консольный журнал пишет из отдельного потока, и его строки могут оказаться ниже, чем сам вызов.
- `UseDistributedCache` находит `IDistributedCache` в контейнере. Для нескольких серверов вместо памяти регистрируют Redis.

Уровень журнала важен: `Debug` сообщает только факт вызова, а `Trace` записывает все сообщения целиком, с личными данными покупателей.

## Готовые слои

| Метод | Что делает |
|---|---|
| `UseFunctionInvocation` | выполняет инструменты |
| `UseDistributedCache` | отвечает на повторный запрос из кэша |
| `UseLogging` | пишет в журнал |
| `UseOpenTelemetry` | трассировка и метрики |
| `ConfigureOptions` | задаёт настройки каждому запросу |
| `UseChatReducer` | сокращает историю |
| `Use(...)` | ваш собственный слой |

## Когда использовать

**Подходит:**

- одинаковое поведение для всех обращений: журнал, лимиты, трассировка;
- смена модели без правки сервисов;
- кэш частых одинаковых вопросов.

**Не подходит, лучше взять другое:**

- логика одного сценария → метод сервиса;
- вопрос всегда разный → обычный кэш не сработает: ключ — точный запрос;
- кэш поиска или базы → кэш в самом инструменте.

| Место для поведения | Плюс | Минус |
|---|---|---|
| слой конвейера | один раз на все вызовы | не знает о сценарии |
| сервис приложения | знает сценарий | повторяется в каждом |
| HTTP-обработчик | видит сеть | не видит сообщений |

## Попробуйте сами

<details>
<summary>Поменяйте местами `UseDistributedCache` и `UseLogging`. Что изменится в журнале?</summary>


Журнал станет внешним и запишет оба вызова, а модель всё равно сработает один раз.


</details>

<details>
<summary>Добавьте знак вопроса к концу второго вопроса. Сколько раз сработает модель?</summary>


Два: ключ кэша вычисляется из точного текста.


</details>

<details>
<summary>Уберите `AddDistributedMemoryCache`. Когда появится ошибка?</summary>


При первом получении клиента из контейнера: сервиса `IDistributedCache` нет.


</details>

## Ошибки новичка

- ❌ `new` клиента в каждом сервисе → ✅ одна регистрация.
- ❌ История диалога в полях одиночки `SupportService` → ✅ хранить её отдельно для каждого покупателя.
- ❌ Уровень `Trace` на рабочем сервере → ✅ `Debug` или `Information`.
- ❌ Кэш для ответов с личными данными → ✅ не кэшировать или включить покупателя в ключ.

## Итоги

- Слой оборачивает клиента; первый добавленный — внешний.
- `AddChatClient` делает конвейер обычным сервисом.
- Кэш, журнал и инструменты добавляются одной строкой каждый.

**Дальше:** основы пройдены — помощник отвечает, вызывает методы и встроен в приложение. Но он не знает правил магазина, записанных в документах. Как искать текст по смыслу — [модуль 05](../05-embeddings-and-vector-search/overview.ru.md).

## Связанные материалы

- [DI, конфигурация, журнал](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- [Наблюдаемость в .NET](../../../csharp/modules/22-observability/overview.ru.md)
- [LLM в эксплуатации](../../../llm/modules/15-production/overview.ru.md)

## Источники

- [IChatClient: middleware и конвейер](https://learn.microsoft.com/dotnet/ai/ichatclient)
- [Distributed caching](https://learn.microsoft.com/dotnet/core/extensions/caching)
