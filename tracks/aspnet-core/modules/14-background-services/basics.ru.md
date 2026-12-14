---
title: "Фоновые сервисы: базовая теория"
lang: ru
track: aspnet-core
kind: module
doc: basics
slug: 14-background-services
part: 2
tags: [aspnet-core, background-service, hosted-service, channels, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Фоновые сервисы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** `async`/`await`, отмена · **Время:** ~1 ч

## Зачем это нужно

Запрос должен отвечать быстро. Всё, что можно сделать позже, уносят в фон, а не запускают через `Task.Run` без присмотра.

## BackgroundService

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHostedService<Ticker>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

await app.StartAsync();
await Ticker.Done.Task;
await app.StopAsync();

class Ticker : BackgroundService
{
    public static readonly TaskCompletionSource Done = new();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(20));
        var count = 0;
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                Console.WriteLine($"tick {++count}");
                if (count == 3) { Done.SetResult(); break; }
            }
        }
        catch (OperationCanceledException) { }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken);
        Console.WriteLine("stopped");
    }
}
```

```text
tick 1
tick 2
tick 3
stopped
```

`PeriodicTimer` не запускает следующий тик, пока не обработан предыдущий.

## Scope в фоне

Фоновый сервис — singleton. Чтобы взять scoped-сервис (например, `DbContext`), создай scope на каждую единицу работы: `await using var scope = scopeFactory.CreateAsyncScope();`.

## Ошибки новичка

- ❌ Не передавать `stoppingToken` в операции.
- ❌ Scoped-сервис в конструкторе.
- ❌ `while (true)` без задержки и отмены.

## Связанные материалы

- [Рецепт: фоновые задачи](../../../csharp/recipes/background-jobs/basics.ru.md)

## Источники

- [ASP.NET Core: Background tasks with hosted services](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-11.0)
- [.NET: BackgroundService](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.hosting.backgroundservice?view=net-11.0-pp)
