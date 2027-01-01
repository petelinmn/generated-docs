---
title: "04 · Конвейер и внедрение зависимостей"
lang: ru
track: dotnet-ai
kind: module
doc: overview
slug: 04-pipeline-and-di
part: 1
levels: [1, 2, 3, 4]
tags: [dotnet, llm, middleware, dependency-injection, caching, retry]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 04 · Конвейер и внедрение зависимостей

🌐 **Русский** · [English](overview.en.md)

> Вокруг клиента модели собирают слои — кэш, журнал, инструменты, повторы — и регистрируют результат в контейнере как обычный сервис.

## Коротко

Модуль о том, как превратить одиночный вызов модели в часть приложения: с журналом, кэшем, повторами и заменой модели в одном месте.

## Ключевые идеи

- Слой — это `IChatClient`, который оборачивает другой `IChatClient`.
- `AsBuilder()…Build()` собирает слои; первый добавленный — внешний.
- `AddChatClient` регистрирует конвейер в контейнере, сервисы просят `IChatClient`.
- Порядок слоёв меняет поведение: кэш снаружи инструментов запоминает и живые данные.
- Свой слой обязан учитывать и обычный вызов, и стриминг.

## Минимальный пример

Нужен файл `FakeChatClient.cs` из раздела «Подготовка» [базовой теории](basics.ru.md).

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

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| одно поведение для всех вызовов | слой |
| поведение одного места | обычный код в сервисе |
| повторы HTTP | настройка поставщика или слой, но не оба |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | слои вокруг клиента, регистрация в контейнере, кэш и журнал |
| [2. Продвинутая теория](advanced.ru.md) | порядок слоёв, свой слой, повторы, запасной поставщик, веб-приложение |
| [3. Экспертная теория](expert.ru.md) | справочник, ключ кэша, трассировка, стриминг в слоях, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-ai 04-pipeline-and-di level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-ai 04-pipeline-and-di level 6` |

## Связанные материалы

- [DI, конфигурация, журнал](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- [Наблюдаемость в .NET](../../../csharp/modules/22-observability/overview.ru.md)
- [LLM в эксплуатации](../../../llm/modules/15-production/overview.ru.md)
