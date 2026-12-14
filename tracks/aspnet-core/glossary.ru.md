---
title: "Словарь терминов: ASP.NET Core"
lang: ru
track: aspnet-core
kind: track
doc: glossary
slug: aspnet-core
tags: [aspnet-core, glossary]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Словарь терминов: ASP.NET Core

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Хост

<!-- match: `IHost`, хост приложения, хоста приложения -->

Объект, который собирает конфигурацию, логирование, сервисы и сервер и управляет их запуском и остановкой. [Подробнее](modules/01-hosting/basics.ru.md)

## Kestrel

<!-- match: =Kestrel -->

Встроенный кроссплатформенный веб-сервер ASP.NET Core. [Подробнее](modules/01-hosting/basics.ru.md)

## Окружение

<!-- match: имя окружения, имени окружения -->

Метка Development, Staging или Production, влияющая на настройки и поведение приложения. [Подробнее](modules/01-hosting/basics.ru.md)

## Middleware

<!-- match: middleware -->

Звено конвейера, обрабатывающее запрос и ответ и решающее, вызывать ли следующее. [Подробнее](modules/02-middleware/basics.ru.md)

## Конечная точка

<!-- match: конечная точка, конечные точки, конечной точки, конечную точку, конечных точек, конечной точкой -->

Обработчик, связанный с методом HTTP и шаблоном пути. [Подробнее](modules/03-routing/basics.ru.md)

## Ограничение маршрута

<!-- match: ограничение маршрута, ограничения маршрута, ограничениями маршрута -->

Условие в шаблоне, например `{id:int}`, без выполнения которого маршрут не подходит. [Подробнее](modules/03-routing/basics.ru.md)

## Привязка параметров

<!-- match: привязка параметров, привязки параметров, привязку параметров, привязка модели, привязки модели -->

Заполнение аргументов обработчика значениями из маршрута, строки запроса, тела и контейнера зависимостей. [Подробнее](modules/04-minimal-apis/basics.ru.md)

## Фильтр конечной точки

<!-- match: фильтр конечной точки, фильтры конечных точек, фильтра конечной точки, `AddEndpointFilter` -->

Обёртка вокруг обработчика Minimal API с доступом к его аргументам и результату. [Подробнее](modules/04-minimal-apis/basics.ru.md)

## Контроллер

<!-- match: контроллер, контроллера, контроллеры, контроллеров, контроллерах -->

Класс MVC, методы которого (действия) обрабатывают запросы. [Подробнее](modules/05-controllers-and-mvc/basics.ru.md)

## ProblemDetails

<!-- match: `ProblemDetails`, ~ProblemDetails -->

Стандартный JSON-формат описания ошибки HTTP API (RFC 9457). [Подробнее](modules/06-binding-and-validation/basics.ru.md)

## Scope запроса

<!-- match: scope запроса, scope на запрос, область запроса -->

Область контейнера зависимостей, которая живёт один запрос: scoped-сервисы создаются и освобождаются в ней. [Подробнее](modules/07-configuration-and-di/basics.ru.md)

## Captive dependency

<!-- match: captive dependency -->

Ошибка, при которой долгоживущий сервис навсегда удерживает короткоживущий. [Подробнее](modules/07-configuration-and-di/basics.ru.md)

## IExceptionHandler

<!-- match: `IExceptionHandler` -->

Интерфейс, который переводит исключения в ответы из одного места; вызывается middleware обработки исключений. [Подробнее](modules/08-error-handling/basics.ru.md)

## Схема аутентификации

<!-- match: схема аутентификации, схемы аутентификации, схему аутентификации, схем аутентификации -->

Именованная связка обработчика аутентификации и его настроек, например cookie или bearer-токен. [Подробнее](modules/09-authentication/basics.ru.md)

## Claim

<!-- match: claim, claims, `Claim` -->

Утверждение о пользователе: пара «тип, значение», например имя или роль. [Подробнее](modules/09-authentication/basics.ru.md)

## Политика авторизации

<!-- match: политика авторизации, политики авторизации, политику авторизации -->

Именованный набор требований, которым должен удовлетворять пользователь. [Подробнее](modules/10-authorization/basics.ru.md)

## OpenAPI

<!-- match: OpenAPI -->

Стандартное машиночитаемое описание HTTP API: пути, параметры, ответы и схемы. [Подробнее](modules/11-openapi-and-versioning/basics.ru.md)

## Output caching

<!-- match: output caching, output cache -->

Кэширование готовых ответов на сервере ASP.NET Core по заданным правилам. [Подробнее](modules/12-caching/basics.ru.md)

## Cache stampede

<!-- match: cache stampede, stampede -->

Ситуация, когда много запросов одновременно вычисляют одно отсутствующее в кэше значение. [Подробнее](modules/12-caching/basics.ru.md)

## ETag

<!-- match: `ETag`, ~ETag -->

Заголовок с меткой версии ресурса для условных запросов. [Подробнее](modules/12-caching/basics.ru.md)

## IHttpClientFactory

<!-- match: `IHttpClientFactory`, ~IHttpClientFactory -->

Фабрика, которая выдаёт настроенные HttpClient и переиспользует их обработчики с пулом соединений. [Подробнее](modules/13-http-clients/basics.ru.md)

## Circuit breaker

<!-- match: circuit breaker, предохранитель, предохранителя -->

Защита, которая после серии сбоев на время перестаёт вызывать неработающий сервис. [Подробнее](modules/13-http-clients/basics.ru.md)

## Фоновый сервис

<!-- match: фоновый сервис, фоновые сервисы, фонового сервиса, фоновых сервисов, `BackgroundService`, `IHostedService` -->

Код, который хост запускает вместе с приложением и останавливает при его завершении. [Подробнее](modules/14-background-services/basics.ru.md)

## WebApplicationFactory

<!-- match: `WebApplicationFactory`, `WebApplicationFactory<T>`, ~WebApplicationFactory -->

Класс из Microsoft.AspNetCore.Mvc.Testing, который поднимает приложение в памяти для интеграционных тестов. [Подробнее](modules/15-integration-testing/basics.ru.md)

## Reverse proxy

<!-- match: reverse proxy -->

Сервер перед приложением, который принимает запросы клиентов и передаёт их дальше: завершает TLS, балансирует, кэширует. [Подробнее](modules/16-kestrel-and-protocols/basics.ru.md)

## Native AOT

<!-- match: Native AOT -->

Компиляция приложения в нативный код заранее, без JIT во время работы. [Подробнее](modules/17-performance-and-aot/basics.ru.md)

## Rate limiting

<!-- match: rate limiting, rate limiter, ограничение частоты, ограничения частоты -->

Ограничение числа запросов за промежуток времени или одновременно. [Подробнее](modules/17-performance-and-aot/basics.ru.md)

## SignalR

<!-- match: SignalR -->

Библиотека ASP.NET Core для двусторонней связи в реальном времени: сервер вызывает методы клиента и наоборот. [Подробнее](modules/18-realtime-and-grpc/basics.ru.md)

## gRPC

<!-- match: gRPC -->

Протокол удалённого вызова процедур с контрактом Protocol Buffers поверх HTTP/2. [Подробнее](modules/18-realtime-and-grpc/basics.ru.md)

## Server-Sent Events

<!-- match: Server-Sent Events, SSE -->

Поток событий от сервера к клиенту внутри одного HTTP-ответа. [Подробнее](modules/18-realtime-and-grpc/basics.ru.md)

## Health check

<!-- match: health check, health checks, проверка работоспособности -->

Конечная точка или проверка, по которой оркестратор узнаёт, жив ли сервис и готов ли принимать запросы. [Подробнее](modules/19-deployment-and-observability/basics.ru.md)

## OpenTelemetry

<!-- match: OpenTelemetry -->

Открытый стандарт и набор библиотек для сбора логов, метрик и трассировок. [Подробнее](modules/19-deployment-and-observability/basics.ru.md)

## Razor Pages

<!-- match: Razor Pages -->

Модель ASP.NET Core для HTML-страниц на сервере: разметка .cshtml и класс с обработчиками запросов. [Подробнее](modules/20-razor-pages/basics.ru.md)
