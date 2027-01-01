---
title: "DI, конфигурация, логирование"
lang: ru
track: csharp
kind: module
doc: overview
slug: 13-di-config-logging
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [dependency-injection, service-lifetime, configuration, options-pattern, logging, generic-host]
versions: ".NET 11, C# 15; Microsoft.Extensions.* 11.0.0"
status: verified
updated: 2026-12-30
---

# DI, конфигурация, логирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

Универсальный хост (Generic Host) объединяет три механизма, на которых стоят современные приложения .NET: внедрение зависимостей (DI), конфигурацию и логирование. Классы получают зависимости через конструктор, настройки приходят из слоёв источников (файлы, окружение, командная строка) и привязываются к типам, а `ILogger` пишет структурные сообщения в подключаемые получатели. Те же механизмы используют ASP.NET Core, фоновые сервисы и консольные приложения.

## Ключевые идеи

- **DI:** класс зависит от интерфейса, контейнер создаёт и подаёт зависимости; регистрация отделена от получения.
- **Время жизни:** `Singleton` — один, `Scoped` — один на область (запрос), `Transient` — каждый раз новый.
- **«Захваченная зависимость»:** singleton с scoped-зависимостью — частая ошибка; ловится `ValidateScopes`/`ValidateOnBuild` (по умолчанию включены только в `Development`).
- **Конфигурация:** слои источников, побеждает последний; вложенность через `:` (в окружении — `__`); секреты не в репозитории.
- **Options:** `IOptions<T>` (без перезагрузки), `IOptionsSnapshot<T>` (на область), `IOptionsMonitor<T>` (немедленно); `ValidateOnStart` ловит ошибки при запуске.
- **Логирование:** шаблоны с именованными местами, уровни, области, `[LoggerMessage]`; интерполяция строк — антипаттерн.
- **Хост:** `Host.CreateApplicationBuilder`, `BackgroundService` с аккуратной остановкой по токену.

## Минимальный пример

```csharp
interface IClock { DateTime Now { get; } }
class FakeClock(DateTime now) : IClock { public DateTime Now { get; } = now; }
class GreetingService(IClock clock)
{
    public string Greet(string n) => (clock.Now.Hour < 12 ? "Good morning, " : "Hello, ") + n;
}

var sc = new ServiceCollection();
sc.AddSingleton<IClock>(new FakeClock(new DateTime(2026, 1, 1, 9, 0, 0)));
sc.AddTransient<GreetingService>();
using var p = sc.BuildServiceProvider();
Console.WriteLine(p.GetRequiredService<GreetingService>().Greet("Ann"));   // Good morning, Ann
```

## Когда применять, а когда нет

- ✅ Любое приложение с несколькими взаимодействующими классами и тестами.
- ✅ Настройки, зависящие от окружения (dev/prod), — слои конфигурации и Options.
- ✅ Структурное логирование и диагностика.
- ❌ `Service Locator` — вызов `GetService` из бизнес-кода.
- ❌ Singleton, держащий scoped-сервис (`DbContext`).
- ❌ Секреты в `appsettings.json` в репозитории.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | DI и время жизни, конфигурация и слои, привязка и `IOptions`, `ILogger` и шаблоны, универсальный хост |
| [2. Продвинутая теория](advanced.ru.md) | несколько реализаций, ключевые сервисы, декораторы, захваченная зависимость и `IServiceScopeFactory`, Options и проверка, области и `LoggerMessage`, `BackgroundService` |
| [3. Экспертная теория](expert.ru.md) | устройство контейнера, выбор конструктора, освобождение и утечки Transient, Options и конфигурация изнутри, конвейер логирования, 14 вопросов с собеседований |
| [4. Самопроверка](quiz.ru.md) | 11 вопросов и [5 упражнений](exercises.ru.md) с решениями |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` — решение `Code.slnx` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/` |

## Связанные материалы

- Пререквизиты: [05 · Интерфейсы, структуры, записи](../05-interfaces-structs-records/overview.ru.md), [12 · Память и GC](../12-memory-and-gc/overview.ru.md)
- Дальше: [14 · ASP.NET Core: Minimal API](../14-aspnet-core-minimal-api/overview.ru.md), [15 · EF Core](../15-ef-core/overview.ru.md)
- Фоновые задачи: [10 · Async/await](../10-async-await/overview.ru.md)
- Корень композиции и слои: [21 · Архитектура приложений](../21-architecture/overview.ru.md)
- Логи, метрики, трассы: [22 · Наблюдаемость](../22-observability/overview.ru.md)
- Подмена зависимостей в тестах: [16 · Unit-тесты](../16-testing-unit/overview.ru.md)
- То же в других треках: [Python](../../../python/overview.ru.md) — зависимости FastAPI, `logging`; [Kubernetes · ConfigMap и Secret](../../../kubernetes/modules/07-config-and-secrets/overview.ru.md) — откуда в контейнере берутся переменные окружения и файлы конфигурации
- Рецепты и библиотеки: [FluentValidation](../../libraries/fluentvalidation/overview.ru.md), [Polly](../../libraries/polly/overview.ru.md), [Refit](../../libraries/refit/overview.ru.md), [Serilog](../../libraries/serilog/overview.ru.md), [Spectre.Console](../../libraries/spectre-console/overview.ru.md), [Фоновые задачи](../../recipes/background-jobs/overview.ru.md), [Устойчивый HttpClient](../../recipes/http-client-resilience/overview.ru.md), [JWT-аутентификация](../../recipes/jwt-auth/overview.ru.md)
- [Проектирование ПО: SOLID](../../../software-design/modules/01-solid/overview.ru.md) — принцип инверсии зависимостей
- [Проектирование ПО: внедрение зависимостей и инверсия управления](../../../software-design/modules/07-dependency-injection/overview.ru.md) — корень композиции, время жизни, локатор служб
- [Python: управление конфигурацией](../../../python/recipes/config-management/overview.ru.md) — настройки из окружения
- [Python: настройка логирования](../../../python/recipes/logging-setup/overview.ru.md)
- [Облака: секреты и конфигурация](../../../cloud/modules/11-secrets-and-configuration/overview.ru.md)
- [Логи и конфигурация в Go](../../../golang/modules/14-logging-and-configuration/overview.ru.md)
- [Angular: внедрение зависимостей](../../../angular/modules/05-dependency-injection/overview.ru.md)
- Те же DI и конфигурация в интерфейсе: [Blazor: первое приложение](../../../blazor/modules/01-first-app/overview.ru.md)
- ASP.NET Core: [Хостинг и запуск приложения](../../../aspnet-core/modules/01-hosting/overview.ru.md), [Конфигурация, DI и options в вебе](../../../aspnet-core/modules/07-configuration-and-di/overview.ru.md)
- Справочник: [13a · Справочник DI, Options и Configuration](../13a-di-options-configuration-catalog/overview.ru.md) — все возможности, проверки, устройство и стоимость
- [04 · Конвейер и внедрение зависимостей (.NET AI)](../../../dotnet-ai/modules/04-pipeline-and-di/overview.ru.md)
