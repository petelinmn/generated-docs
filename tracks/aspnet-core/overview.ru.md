---
title: "ASP.NET Core"
lang: ru
track: aspnet-core
kind: track
doc: overview
slug: aspnet-core
tags: [aspnet-core, web, dotnet, http]
versions: ".NET 11"
default_level: 4
status: draft
updated: 2026-12-28
---

# ASP.NET Core

🌐 **Русский** · [English](overview.en.md)

## Коротко

ASP.NET Core — кроссплатформенный фреймворк .NET для веб-приложений и API. Запрос принимает сервер Kestrel, проводит через конвейер middleware и передаёт конечной точке: обработчику Minimal API, действию контроллера, странице Razor или хабу SignalR. Сервисы, конфигурация и логирование подключаются через общий хост и встроенный контейнер зависимостей.

**Пререквизиты:** [C#](../csharp/overview.ru.md), особенно [async/await](../csharp/modules/10-async-await/overview.ru.md) и [DI, конфигурация, логирование](../csharp/modules/13-di-config-logging/overview.ru.md); [HTTP](../networks/modules/05-http/overview.ru.md).

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| SDK | .NET 11 |
| Одиночный пример | файл `app.cs` и `dotnet run app.cs` |
| Код модуля (уровни 5–6) | `code/`: решение `Code.slnx` как в треке C# |
| Запустить все тесты модуля | `dotnet test` в `code/` |

Примеры в тексте — это целые приложения в одном файле: первая строка `#:sdk Microsoft.NET.Sdk.Web` подключает веб-SDK. Чтобы увидеть результат, они сами запускаются на свободном порту, отправляют себе запросы и останавливаются. `PublishAot=false` нужен, потому что однофайловые приложения по умолчанию собираются с настройками Native AOT, где JSON через рефлексию выключен.

## Дорожная карта

Уровень детализации модулей по умолчанию: **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Хостинг и запуск приложения](modules/01-hosting/overview.ru.md) — WebApplication, окружения, конфигурация, адреса, жизненный цикл
- [02 · Конвейер middleware](modules/02-middleware/overview.ru.md) — порядок, Use, Run, Map, свои middleware
- [03 · Маршрутизация](modules/03-routing/overview.ru.md) — шаблоны, ограничения, группы, генерация ссылок
- [04 · Minimal API](modules/04-minimal-apis/overview.ru.md) — привязка, результаты, фильтры, организация кода
- [05 · Контроллеры и MVC](modules/05-controllers-and-mvc/overview.ru.md) — ApiController, действия, фильтры, представления
- [06 · Привязка и валидация](modules/06-binding-and-validation/overview.ru.md) — источники данных, DataAnnotations, ProblemDetails
- [07 · Конфигурация, DI и options в вебе](modules/07-configuration-and-di/overview.ru.md) — время жизни, scope на запрос, IOptions, keyed services

### Часть 2. Продвинутые темы

- [08 · Обработка ошибок](modules/08-error-handling/overview.ru.md) — исключения, IExceptionHandler, ProblemDetails, коды ответа
- [09 · Аутентификация](modules/09-authentication/overview.ru.md) — схемы, cookie, JWT bearer, claims
- [10 · Авторизация](modules/10-authorization/overview.ru.md) — роли, политики, требования, проверка по ресурсу
- [11 · OpenAPI и версионирование](modules/11-openapi-and-versioning/overview.ru.md) — генерация документа, метаданные, версии API
- [12 · Кэширование](modules/12-caching/overview.ru.md) — IMemoryCache, HybridCache, output caching, HTTP-кэш
- [13 · Исходящие HTTP-вызовы](modules/13-http-clients/overview.ru.md) — IHttpClientFactory, типизированные клиенты, устойчивость
- [14 · Фоновые сервисы](modules/14-background-services/overview.ru.md) — IHostedService, BackgroundService, очереди, остановка
- [15 · Интеграционные тесты](modules/15-integration-testing/overview.ru.md) — WebApplicationFactory, подмена сервисов, тестовая аутентификация

### Часть 3. Темы для опытных

- [16 · Kestrel и протоколы](modules/16-kestrel-and-protocols/overview.ru.md) — HTTP/1.1, HTTP/2, HTTP/3, лимиты, reverse proxy
- [17 · Производительность и Native AOT](modules/17-performance-and-aot/overview.ru.md) — аллокации, сжатие, метрики, ограничения AOT
- [18 · SignalR и gRPC](modules/18-realtime-and-grpc/overview.ru.md) — хабы, группы, SSE, контракты gRPC, потоки
- [19 · Развёртывание и наблюдаемость](modules/19-deployment-and-observability/overview.ru.md) — публикация, контейнеры, health checks, OpenTelemetry
- [20 · Razor Pages](modules/20-razor-pages/overview.ru.md) — страницы, обработчики, формы, tag helpers

## Код-ревью

[Задачи на код-ревью](code-review/overview.ru.md) — изменения из PR с заложенными проблемами, темы перемешаны.

## Библиотеки

- [FluentValidation](../csharp/libraries/fluentvalidation/overview.ru.md)
- [Serilog](../csharp/libraries/serilog/overview.ru.md)
- [Polly](../csharp/libraries/polly/overview.ru.md)
- [Refit](../csharp/libraries/refit/overview.ru.md)

## Рецепты

Рецепты общие с треком C#:

- [JWT-аутентификация](../csharp/recipes/jwt-auth/overview.ru.md)
- [Кэширование](../csharp/recipes/caching/overview.ru.md)
- [Rate limiting](../csharp/recipes/rate-limiting/overview.ru.md)
- [Загрузка файлов](../csharp/recipes/file-upload/overview.ru.md)
- [Пагинация и фильтрация](../csharp/recipes/pagination-filtering/overview.ru.md)
- [Устойчивый HTTP-клиент](../csharp/recipes/http-client-resilience/overview.ru.md)
- [Фоновые задачи](../csharp/recipes/background-jobs/overview.ru.md)
- [gRPC-сервис](../csharp/recipes/grpc-service/overview.ru.md)
- [Real-time через SignalR](../csharp/recipes/signalr-realtime/overview.ru.md)

## Проекты

- [Todo API](../csharp/projects/todo-api/overview.ru.md)

## Связанные треки

- [Blazor](../blazor/overview.ru.md) — интерфейс на компонентах поверх ASP.NET Core
- [Безопасность приложений](../application-security/overview.ru.md) — общая теория защиты
- [Архитектура и system design](../system-design/overview.ru.md)
- [Docker](../docker/overview.ru.md) и [Kubernetes](../kubernetes/overview.ru.md) — развёртывание
- [Тестирование](../testing/overview.ru.md)
- [MongoDB](../mongodb/overview.ru.md)
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)
- [Наблюдаемость](../observability/overview.ru.md)
- [REST API](../rest/overview.ru.md)
- [AI на .NET](../dotnet-ai/overview.ru.md)

## Источники

- [ASP.NET Core documentation](https://learn.microsoft.com/en-us/aspnet/core/?view=aspnetcore-11.0)
- [What's new in ASP.NET Core 11](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
- [Breaking changes in ASP.NET Core 11](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/overview)
