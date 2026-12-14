---
title: "Интеграционные тесты: продвинутая теория"
lang: ru
track: aspnet-core
kind: module
doc: advanced
slug: 15-integration-testing
part: 2
tags: [aspnet-core, integration-testing, webapplicationfactory, xunit]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Интеграционные тесты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Подмена сервисов

В фабрике регистрации после приложения перекрывают его собственные:

```csharp
public class ShopFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IClock>();
            services.AddSingleton<IClock>(new FixedClock(new DateTime(2030, 1, 1)));
        });
    }
}
```

Принцип тот же, что у обычного контейнера: выигрывает последняя регистрация.

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.TestHost@11.0.1
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.UseTestServer();
builder.Services.AddSingleton<IClock, RealClock>();
// What ConfigureTestServices does: registrations added after the application's own.
builder.Services.RemoveAll<IClock>();
builder.Services.AddSingleton<IClock>(new FixedClock(2030));

var app = builder.Build();
app.MapGet("/year", (IClock clock) => clock.Year);
await app.StartAsync();
Console.WriteLine(await app.GetTestClient().GetStringAsync("/year"));
await app.StopAsync();

interface IClock { int Year { get; } }
class RealClock : IClock { public int Year => DateTime.UtcNow.Year; }
class FixedClock(int year) : IClock { public int Year => year; }
```

```text
2030
```

## Аутентификация в тестах

Добавляют тестовую схему, обработчик которой берёт пользователя из заголовка или настроек фабрики, и делают её схемой по умолчанию — как в примерах [модуля 10](../10-authorization/basics.ru.md). Такая схема живёт только в тестовом проекте.

## База данных

Провайдер EF Core InMemory не ведёт себя как настоящая база: нет ограничений и транзакций. Надёжнее настоящая СУБД в контейнере (Testcontainers) и сброс данных между тестами.

## Лучшие практики

- Одна фабрика на класс (`IClassFixture`), данные — свои у каждого теста.
- `TimeProvider` вместо `DateTime.UtcNow`, тогда время подменяется (`FakeTimeProvider`).
- Проверяй и отказы: `401`, `403`, `400`.

## Частые ошибки

- ❌ Забыть, что клиент по умолчанию следует перенаправлениям: тест видит `200` страницы входа. Отключи `AllowAutoRedirect`.
- ❌ `Task.Delay` в ожидании фоновой работы.

## Связанные материалы

- [TimeProvider и тестируемость](../../../csharp/modules/17-testing-integration/overview.ru.md)

## Источники

- [ASP.NET Core: Customize WebApplicationFactory](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-11.0#customize-webapplicationfactory)
- [Testcontainers for .NET](https://dotnet.testcontainers.org/)
