---
title: "Фоновые сервисы: продвинутая теория"
lang: ru
track: aspnet-core
kind: module
doc: advanced
slug: 14-background-services
part: 2
tags: [aspnet-core, background-service, hosted-service, channels, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Фоновые сервисы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Очередь на Channel

Конечная точка кладёт задание и отвечает `202`, сервис разбирает очередь:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Threading.Channels;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddSingleton(Channel.CreateBounded<int>(100));
builder.Services.AddHostedService<Worker>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/jobs/{id}", (int id, Channel<int> queue) =>
    queue.Writer.TryWrite(id) ? Results.Accepted() : Results.StatusCode(503));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var id in new[] { 1, 2 }) Console.WriteLine((int)(await http.PostAsync($"/jobs/{id}", null)).StatusCode);
app.Services.GetRequiredService<Channel<int>>().Writer.Complete();
await Worker.Done.Task;
await app.StopAsync();

class Worker(Channel<int> queue) : BackgroundService
{
    public static readonly TaskCompletionSource Done = new();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var processed = new List<int>();
        await foreach (var id in queue.Reader.ReadAllAsync(stoppingToken))
            processed.Add(id);
        Console.WriteLine($"processed {string.Join(",", processed)}");
        Done.SetResult();
    }
}
```

```text
202
202
processed 1,2
```

Ограниченная очередь даёт backpressure: при переполнении клиент узнаёт об этом сразу.

## Ошибки внутри цикла

Оборачивай обработку одного задания в `try/catch`, чтобы одно плохое задание не останавливало весь сервис. Отмену по `stoppingToken` пропускай наружу.

## Остановка

При остановке хост отменяет `stoppingToken` и ждёт сервисы не дольше `HostOptions.ShutdownTimeout` (30 секунд). Долгую работу дроби на части, чтобы успеть завершиться.

## Лучшие практики

- Задания идемпотентны: после сбоя они могут выполниться повторно.
- Метрики длины очереди и ошибок.
- При нескольких копиях приложения помни: периодическая задача выполнится в каждой.

## Частые ошибки

- ❌ `Task.Run` из обработчика запроса: задача теряется при остановке.
- ❌ Долгая синхронная работа до первого `await` в `StartAsync`.

## Связанные материалы

- [Паттерны очередей](../../../rabbitmq/overview.ru.md)

## Источники

- [.NET: Channels](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels)
- [ASP.NET Core: Queued background tasks](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-11.0#queued-background-tasks)
