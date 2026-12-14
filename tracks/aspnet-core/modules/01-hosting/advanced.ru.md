---
title: "Хостинг и запуск приложения: продвинутая теория"
lang: ru
track: aspnet-core
kind: module
doc: advanced
slug: 01-hosting
part: 1
tags: [aspnet-core, hosting, configuration, environments, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Хостинг и запуск приложения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Порядок конфигурации

Одни и те же ключи приходят из разных мест. Побеждает то, что добавлено позже:

1. `appsettings.json`;
2. `appsettings.{Environment}.json`;
3. user secrets (только в `Development`);
4. переменные окружения;
5. аргументы командной строки.

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

Environment.SetEnvironmentVariable("Greeting", "from environment");
Environment.SetEnvironmentVariable("Db__Host", "db.local");

var fromEnv = WebApplication.CreateBuilder([]);
var fromArgs = WebApplication.CreateBuilder(["--Greeting", "from command line"]);
Console.WriteLine(fromEnv.Configuration["Greeting"]);
Console.WriteLine(fromArgs.Configuration["Greeting"]);
Console.WriteLine(fromEnv.Configuration["Db:Host"]);
```

```text
from environment
from command line
db.local
```

Двойное подчёркивание в имени переменной означает вложенность: `Db__Host` — это ключ `Db:Host`.

## Жизненный цикл

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHostedService<Worker>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.Lifetime.ApplicationStarted.Register(() => Console.WriteLine("ApplicationStarted"));
app.Lifetime.ApplicationStopping.Register(() => Console.WriteLine("ApplicationStopping"));
app.Lifetime.ApplicationStopped.Register(() => Console.WriteLine("ApplicationStopped"));

await app.StartAsync();
await app.StopAsync();

class Worker : IHostedService
{
    public Task StartAsync(CancellationToken token) { Console.WriteLine("Worker.StartAsync"); return Task.CompletedTask; }
    public Task StopAsync(CancellationToken token) { Console.WriteLine("Worker.StopAsync"); return Task.CompletedTask; }
}
```

```text
Worker.StartAsync
ApplicationStarted
ApplicationStopping
Worker.StopAsync
ApplicationStopped
```

Фоновые сервисы стартуют до того, как приложение объявит себя запущенным, и останавливаются после сигнала `ApplicationStopping`.

## Корректная остановка

По `Ctrl+C` или `SIGTERM` сервер перестаёт принимать новые соединения и даёт текущим запросам завершиться:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/slow", async () => { await Task.Delay(500); return "finished"; });

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var request = http.GetStringAsync("/slow");
await Task.Delay(100);
await app.StopAsync();
Console.WriteLine(await request);
```

```text
finished
```

На это отводится ограниченное время (`HostOptions.ShutdownTimeout`, по умолчанию 30 секунд). Долгие операции должны наблюдать за `CancellationToken`.

## Лучшие практики

- Выноси регистрацию в методы расширения (`AddOrders(this IServiceCollection)`).
- Проверяй обязательные настройки при старте (`ValidateOnStart`).
- В контейнере пиши логи в стандартный вывод.

## Частые ошибки

- ❌ Считать, что `appsettings.json` перекрывает переменные окружения — наоборот.
- ❌ Блокировать `ApplicationStarted` долгой работой.
- ❌ `app.Run()` раньше регистрации конечных точек: код после него выполнится только при остановке.

## Связанные материалы

- [14 · Фоновые сервисы](../14-background-services/overview.ru.md)

## Источники

- [ASP.NET Core: Configuration](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/?view=aspnetcore-11.0)
- [.NET: Generic Host](https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host)
