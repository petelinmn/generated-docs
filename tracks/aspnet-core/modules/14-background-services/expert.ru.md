---
title: "Фоновые сервисы: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 14-background-services
part: 2
tags: [aspnet-core, background-service, hosted-service, channels, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Фоновые сервисы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Хост вызывает `StartAsync` у всех `IHostedService` в порядке регистрации, потом начинает принимать запросы. Останавливает в обратном порядке. `BackgroundService.StartAsync` запускает `ExecuteAsync` и не ждёт его.

```mermaid
sequenceDiagram
    Host->>Service: StartAsync
    Service-->>Host: returns, ExecuteAsync keeps running
    Note over Host: server accepts requests
    Host->>Service: StopAsync, cancels stoppingToken
    Service-->>Host: ExecuteAsync finished or timeout
```

## Справочник

| Настройка `HostOptions` | По умолчанию |
|---|---|
| `ShutdownTimeout` | 30 с |
| `StartupTimeout` | не ограничен |
| `ServicesStartConcurrently` / `ServicesStopConcurrently` | `false` |
| `BackgroundServiceExceptionBehavior` | `StopHost` |

`IHostedLifecycleService` добавляет `StartingAsync`, `StartedAsync`, `StoppingAsync`, `StoppedAsync`.

## Подвохи

### Исключение останавливает приложение

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHostedService<Broken>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

try
{
    await app.RunAsync();
    Console.WriteLine("stopped normally");
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"RunAsync threw: {e.Message}");
}

class Broken : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(50, stoppingToken);
        throw new InvalidOperationException("boom");
    }
}
```

```text
RunAsync threw: boom
```

В .NET 11 это поведение изменилось: раньше `RunAsync` завершался без исключения, и процесс выходил с кодом успеха. Теперь исключение доходит до вызывающего кода.

### Порядок остановки

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHostedService<First>();
builder.Services.AddHostedService<Second>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
await app.StopAsync();

class Named(string name) : IHostedService
{
    public Task StartAsync(CancellationToken ct) { Console.WriteLine($"start {name}"); return Task.CompletedTask; }
    public Task StopAsync(CancellationToken ct) { Console.WriteLine($"stop {name}"); return Task.CompletedTask; }
}

class First() : Named("first");
class Second() : Named("second");
```

```text
start first
start second
stop second
stop first
```

## Компромиссы и альтернативы

- Фоновый сервис прост, но живёт в одном процессе с API: нагрузка влияет на запросы.
- Отдельный worker-сервис масштабируется независимо.
- Hangfire и Quartz.NET дают хранение, расписания и повторы.

## Вопросы с собеседований

**1. `IHostedService` и `BackgroundService`?**

<details><summary>Ответ</summary>

Интерфейс запуска и остановки против базового класса для долгого цикла.

</details>

**2. Какое время жизни у hosted service?**

<details><summary>Ответ</summary>

Singleton.

</details>

**3. Как использовать `DbContext`?**

<details><summary>Ответ</summary>

Через свой scope.

</details>

**4. Что будет при необработанном исключении?**

<details><summary>Ответ</summary>

Хост остановится.

</details>

**5. Как корректно остановиться?**

<details><summary>Ответ</summary>

Реагировать на `stoppingToken` и успеть за `ShutdownTimeout`.

</details>

**6. Почему не `Task.Run`?**

<details><summary>Ответ</summary>

Хост о нём не знает и не дождётся.

</details>

**7. Что такое backpressure?**

<details><summary>Ответ</summary>

Ограничение приёма, когда обработка не успевает.

</details>

**8. Периодическая задача при трёх копиях?**

<details><summary>Ответ</summary>

Выполнится трижды без распределённой блокировки или выделенного исполнителя.

</details>

**9. Переживёт ли очередь в памяти перезапуск?**

<details><summary>Ответ</summary>

Нет.

</details>

**10. Зачем идемпотентность?**

<details><summary>Ответ</summary>

Задание может выполниться повторно.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| по расписанию | `PeriodicTimer` |
| очередь | `Channel` |
| scoped в фоне | `CreateAsyncScope` |
| надёжность | брокер или хранилище |

## Связанные материалы

- [19 · Развёртывание](../19-deployment-and-observability/overview.ru.md)

## Источники

- [.NET: Generic Host](https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
