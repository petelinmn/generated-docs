---
title: "Конфигурация, DI и options в вебе: продвинутая теория"
lang: ru
track: aspnet-core
kind: module
doc: advanced
slug: 07-configuration-and-di
part: 1
tags: [aspnet-core, dependency-injection, configuration, options-pattern]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Конфигурация, DI и options в вебе: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Проверка настроек при старте

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddOptions<ShopOptions>().BindConfiguration("Shop").ValidateDataAnnotations().ValidateOnStart();
var app = builder.Build();

try
{
    await app.StartAsync();
}
catch (Microsoft.Extensions.Options.OptionsValidationException e)
{
    Console.WriteLine(e.Failures.First());
}

class ShopOptions { [Required] public string Name { get; set; } = ""; }
```

```text
DataAnnotation validation failed for 'ShopOptions' members: 'Name' with the error: 'The Name field is required.'.
```

## Три интерфейса options

| Интерфейс | Жизнь | Видит изменения |
|---|---|---|
| `IOptions<T>` | singleton | нет |
| `IOptionsSnapshot<T>` | scoped | на каждый запрос |
| `IOptionsMonitor<T>` | singleton | сразу, есть `OnChange` |

## Keyed services

Несколько реализаций одного интерфейса различают ключом:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddKeyedSingleton<INotifier, Email>("email");
builder.Services.AddKeyedSingleton<INotifier, Sms>("sms");
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/email", ([FromKeyedServices("email")] INotifier n) => n.Send());
app.MapGet("/sms", ([FromKeyedServices("sms")] INotifier n) => n.Send());

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/email"));
Console.WriteLine(await http.GetStringAsync("/sms"));
await app.StopAsync();

interface INotifier { string Send(); }
class Email : INotifier { public string Send() => "by email"; }
class Sms : INotifier { public string Send() => "by sms"; }
```

```text
by email
by sms
```

## Scope вне запроса

Фоновая задача или код при старте не имеет запроса: `await using var scope = app.Services.CreateAsyncScope();`, затем `scope.ServiceProvider.GetRequiredService<T>()`.

## Лучшие практики

- Регистрации одной функции — в методе расширения `AddOrders()`.
- Зависимости в конструкторе или параметрах, без service locator.
- Текущего пользователя получай явно, а не через статические поля.

## Частые ошибки

- ❌ `IHttpContextAccessor` в бизнес-логике → ✅ передавать нужные значения.
- ❌ Использовать `HttpContext` после ответа → ✅ скопировать данные заранее.
- ❌ Параллельные запросы через один `DbContext` → ✅ по одному или фабрика.

## Связанные материалы

- [14 · Фоновые сервисы](../14-background-services/overview.ru.md)

## Источники

- [ASP.NET Core: Options pattern](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/options?view=aspnetcore-11.0)
- [.NET: Keyed services](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview#keyed-services)
