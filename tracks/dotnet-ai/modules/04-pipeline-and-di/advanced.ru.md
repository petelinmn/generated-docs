---
title: "04 · Конвейер и внедрение зависимостей: продвинутая теория"
lang: ru
track: dotnet-ai
kind: module
doc: advanced
slug: 04-pipeline-and-di
part: 1
tags: [dotnet, llm, middleware, dependency-injection, caching, retry]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 04 · Конвейер и внедрение зависимостей: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Кэш и инструменты

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package Microsoft.Extensions.Caching.Memory@11.0.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

var stock = 7;
AIFunction left = AIFunctionFactory.Create(() => stock--, "stock");

foreach (var cacheOutside in new[] { true, false })
{
    stock = 7;
    var modelCalls = 0;
    IChatClient model = new FakeChatClient((messages, _) =>
    {
        modelCalls++;
        return messages[^1].Role == ChatRole.Tool
            ? new(ChatRole.Assistant, $"{((FunctionResultContent)messages[^1].Contents[0]).Result} packs are left")
            : new(ChatRole.Assistant, [new FunctionCallContent("1", "stock")]);
    });
    IDistributedCache cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
    var builder = model.AsBuilder();
    using IChatClient client = cacheOutside
        ? builder.UseDistributedCache(cache).UseFunctionInvocation().Build()
        : builder.UseFunctionInvocation().UseDistributedCache(cache).Build();

    Console.WriteLine($"cache outside the tools: {cacheOutside}");
    for (var i = 0; i < 2; i++)
        Console.WriteLine($"  {await client.GetResponseAsync("How much sencha is left?", new() { Tools = [left] })}");
    Console.WriteLine($"  calls of the model: {modelCalls}");
}
```

```text
cache outside the tools: True
  7 packs are left
  7 packs are left
  calls of the model: 2
cache outside the tools: False
  7 packs are left
  6 packs are left
  calls of the model: 3
```

С кэшем снаружи второй покупатель получил устаревший остаток: запомнен готовый ответ вместе с результатом инструмента. С кэшем внутри инструмент работает каждый раз, а из кэша берутся отдельные обращения к модели. Во втором круге совпал первый запрос, а второй отличался результатом — поэтому модель вызвана три раза, а не четыре.

Обычный порядок снаружи внутрь: трассировка → инструменты → кэш → повторы → модель.

## Повторы

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package Polly.Core@8.7.0
#:include FakeChatClient.cs
using System.Net;
using Microsoft.Extensions.AI;
using Polly;
using Polly.Retry;

var attempts = 0;
using IChatClient model = new FakeChatClient((_, _) => ++attempts < 3
    ? throw new HttpRequestException("too many requests", null, HttpStatusCode.TooManyRequests)
    : new(ChatRole.Assistant, "Tomorrow."));

ResiliencePipeline retry = new ResiliencePipelineBuilder()
    .AddRetry(new RetryStrategyOptions
    {
        MaxRetryAttempts = 3,
        Delay = TimeSpan.FromMilliseconds(50),              // seconds in production
        BackoffType = DelayBackoffType.Exponential,
        UseJitter = true,
        ShouldHandle = new PredicateBuilder().Handle<HttpRequestException>(e =>
            e.StatusCode is HttpStatusCode.TooManyRequests or >= HttpStatusCode.InternalServerError),
        OnRetry = a => { Console.WriteLine($"attempt {a.AttemptNumber + 1} failed: {a.Outcome.Exception!.Message}"); return default; },
    })
    .AddTimeout(TimeSpan.FromSeconds(30))                   // the limit of one attempt
    .Build();

using IChatClient client = model.AsBuilder().Use(inner => new RetryingChatClient(inner, retry)).Build();
Console.WriteLine(await client.GetResponseAsync("When?"));

sealed class RetryingChatClient(IChatClient inner, ResiliencePipeline retry) : DelegatingChatClient(inner)
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var list = messages as IList<ChatMessage> ?? [.. messages];   // it will be enumerated several times
        return await retry.ExecuteAsync(
            async token => await base.GetResponseAsync(list, options, token), cancellationToken);
    }
}
```

```text
attempt 1 failed: too many requests
attempt 2 failed: too many requests
Tomorrow.
```

Повторяют только временное: 429, 5xx, обрыв сети. Ошибку 400 повтор не исправит. Случайная добавка к паузе (jitter) не даёт всем клиентам вернуться одновременно. Многие клиенты поставщиков уже повторяют сами — проверьте настройки, иначе три попытки превратятся в девять.

Слой оборачивает только обычный вызов. Стрим после первого кусочка повторить нельзя: покупатель уже видит начало.

## Запасной поставщик

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package Microsoft.Extensions.DependencyInjection@11.0.0
#:property NoWarn=MEAI001
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

ServiceCollection services = new();
services.AddKeyedChatClient("main", new FakeChatClient((_, _) => throw new HttpRequestException("503")));
services.AddKeyedChatClient("reserve", new FakeChatClient((_, _) => new(ChatRole.Assistant, "answer of the reserve model")));
services.AddChatClient(provider => new OrderedFailoverChatClient(
    [
        provider.GetRequiredKeyedService<IChatClient>("main"),
        provider.GetRequiredKeyedService<IChatClient>("reserve"),
    ], false));

await using var provider = services.BuildServiceProvider();
Console.WriteLine(await provider.GetRequiredService<IChatClient>().GetResponseAsync("Hello"));
```

```text
answer of the reserve model
```

`AddKeyedChatClient` даёт клиенту имя. `OrderedFailoverChatClient` пробует клиентов по порядку; второй параметр решает, освобождать ли вложенных клиентов — здесь ими владеет контейнер. Класс экспериментальный, отсюда `NoWarn=MEAI001`. Запасная модель отвечает иначе, поэтому промпты проверяют на обеих.

## В веб-приложении

`app.cs`:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

var builder = WebApplication.CreateSlimBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.UseUrls("http://127.0.0.1:0");              // a free port
builder.Services.AddChatClient(new FakeChatClient((messages, _) =>
    new(ChatRole.Assistant, $"Your question: {messages[^1].Text}")));

var app = builder.Build();
app.MapPost("/chat", (Question question, IChatClient client, CancellationToken cancellationToken) =>
    TypedResults.ServerSentEvents(Pieces(client, question.Text, cancellationToken)));
await app.StartAsync();

using HttpClient http = new() { BaseAddress = new(app.Urls.First()) };
var answer = await http.PostAsJsonAsync("/chat", new Question("Where is my tea?"));
Console.WriteLine(answer.Content.Headers.ContentType);
Console.WriteLine((await answer.Content.ReadAsStringAsync()).Trim());
await app.StopAsync();

static async IAsyncEnumerable<string> Pieces(IChatClient client, string question,
    [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
{
    await foreach (var update in client.GetStreamingResponseAsync(question, cancellationToken: cancellationToken))
        yield return update.Text;
}

record Question(string Text);
```

```text
text/event-stream
data: Your

data: question:

data: Where

data: is

data: my

data: tea?
```

`TypedResults.ServerSentEvents` отправляет кусочки по мере появления: строка `data:` на каждый. `CancellationToken` отменяется, когда браузер закрыл соединение, и запрос к модели останавливается. Сжатие ответа и буфер прокси мешают стримингу — для этого адреса их отключают.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| кэш снаружи инструментов с живыми данными | старые остатки и статусы | кэш внутри |
| слой только для обычного вызова | стриминг идёт мимо | переопределить оба |
| повторы и в клиенте, и в слое | умножение попыток | одно место |
| одиночка с зависимостью на время запроса | чужие данные | создавать инструменты в запросе |

## Связанные материалы

- [DI, конфигурация, журнал](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- [Наблюдаемость в .NET](../../../csharp/modules/22-observability/overview.ru.md)
- [LLM в эксплуатации](../../../llm/modules/15-production/overview.ru.md)

## Источники

- [Custom IChatClient middleware](https://learn.microsoft.com/dotnet/ai/ichatclient)
- [Resilience pipelines (Polly)](https://www.pollydocs.org/pipelines/)
- [Server-sent events в Minimal APIs](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/responses)
