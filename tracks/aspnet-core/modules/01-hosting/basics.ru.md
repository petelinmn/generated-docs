---
title: "Хостинг и запуск приложения: базовая теория"
lang: ru
track: aspnet-core
kind: module
doc: basics
slug: 01-hosting
part: 1
tags: [aspnet-core, hosting, configuration, environments, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Хостинг и запуск приложения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** C#, основы HTTP · **Время:** ~1 ч

## Зачем это нужно

Веб-приложению нужны сервер, настройки, логи и способ собрать объекты. Всё это создаёт хост, чтобы ты писал только обработчики.

## Первое приложение

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", () => "Hello");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();
```

```text
Hello
```

Строки `#:` нужны только однофайловому приложению. `app.Urls.Add("http://127.0.0.1:0")` просит любой свободный порт; в обычном проекте вместо всего хвоста стоит `app.Run()`.

## Две фазы

| Фаза | Объект | Что делают |
|---|---|---|
| настройка | `builder` | `builder.Services`, `builder.Configuration`, `builder.Logging` |
| работа | `app` | `app.Use...`, `app.Map...`, `app.Run()` |

После `Build` коллекция сервисов только для чтения.

## Окружения

Имя окружения берётся из переменной `ASPNETCORE_ENVIRONMENT` (или `DOTNET_ENVIRONMENT`). Если она не задана, это `Production`.

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
Console.WriteLine(app.Environment.EnvironmentName);
Console.WriteLine(app.Environment.IsDevelopment());
```

```text
Production
False
```

`dotnet run` в проекте берёт окружение и адреса из `Properties/launchSettings.json`. Этот файл используется только при разработке и на сервер не переносится.

## Адреса

| Способ | Пример |
|---|---|
| аргумент | `--urls http://localhost:5005` |
| переменная | `ASPNETCORE_URLS=http://+:8080` |
| только порты | `ASPNETCORE_HTTP_PORTS=8080` |
| конфигурация Kestrel | раздел `Kestrel:Endpoints` |

Официальные контейнерные образы .NET по умолчанию слушают порт 8080.

## Ошибки новичка

- ❌ Регистрировать сервис после `Build` → ✅ до `Build`.
- ❌ Зашивать порт в код → ✅ настройка окружения.
- ❌ Запускать сервер в `Development` → ✅ `Production` по умолчанию.

## Связанные материалы

- [Конфигурация и хост в C#](../../../csharp/modules/13-di-config-logging/overview.ru.md)

## Источники

- [ASP.NET Core: Fundamentals](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/?view=aspnetcore-11.0)
- [ASP.NET Core: Environments](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/environments?view=aspnetcore-11.0)
