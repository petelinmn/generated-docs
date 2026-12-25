---
title: "YARP: экспертная теория"
lang: ru
track: system-design
kind: library
doc: expert
slug: yarp
part: 2
tags: [yarp, reverse-proxy, api-gateway, load-balancing, aspnet-core]
versions: "YARP 2.3.0, .NET 11"
status: draft
updated: 2026-12-25
---

# YARP: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Свой конвейер прокси

```csharp
var proxy = await Demo.Start(
    builder => builder.Services.AddReverseProxy().LoadFromMemory(
        [Demo.Route("dead", "/{**p}", "dead")], [Demo.Cluster("dead", null, "http://127.0.0.1:1")]),
    app => app.MapReverseProxy(pipeline =>
    {
        pipeline.Use(async (context, next) =>
        {
            Console.WriteLine($"route={context.GetReverseProxyFeature().Route.Config.RouteId}");
            await next();
            var error = context.GetForwarderErrorFeature();
            if (error is not null) Console.WriteLine($"{error.Error}: {error.Exception?.GetType().Name}");
        });
        pipeline.UseSessionAffinity();
        pipeline.UseLoadBalancing();
        pipeline.UsePassiveHealthChecks();
    }));

using var http = new HttpClient { BaseAddress = new Uri(proxy.Url) };
Console.WriteLine((int)(await http.GetAsync("/x")).StatusCode);
```

```text
route=dead
Request: HttpRequestException
502
```

Передавая делегат в `MapReverseProxy`, вы заменяете внутренний конвейер: `UseSessionAffinity`, `UseLoadBalancing` и `UsePassiveHealthChecks` нужно добавить самому, иначе соответствующая функция не работает.

## Обновление конфигурации на лету

```csharp
var blue = await Demo.Backend("blue");
var green = await Demo.Backend("green");
RouteConfig[] routes = [Demo.Route("r", "/{**p}", "c")];
var provider = new InMemoryConfigProvider(routes, [Demo.Cluster("c", null, blue.Url)]);

var proxy = await Demo.Start(
    builder =>
    {
        builder.Services.AddSingleton<IProxyConfigProvider>(provider);
        builder.Services.AddReverseProxy();
    },
    app => app.MapReverseProxy());

using var http = new HttpClient { BaseAddress = new Uri(proxy.Url) };
Console.WriteLine(await http.GetStringAsync("/version"));
provider.Update(routes, [Demo.Cluster("c", null, green.Url)]);
await Task.Delay(200);
Console.WriteLine(await http.GetStringAsync("/version"));
```

```text
blue: GET /version
green: GET /version
```

Свой `IProxyConfigProvider` читает маршруты из базы или service discovery.

## Политики ASP.NET Core на маршрутах

```csharp
using Microsoft.AspNetCore.RateLimiting;

var back = await Demo.Backend("a");
var limited = Demo.Route("limited", "/limited", "c") with { RateLimiterPolicy = "two-per-minute" };
var proxy = await Demo.Start(
    builder =>
    {
        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddFixedWindowLimiter("two-per-minute", o => { o.PermitLimit = 2; o.Window = TimeSpan.FromMinutes(1); });
        });
        builder.Services.AddReverseProxy().LoadFromMemory(
            [limited, Demo.Route("open", "/open", "c")], [Demo.Cluster("c", null, back.Url)]);
    },
    app => { app.UseRateLimiter(); app.MapReverseProxy(); });

using var http = new HttpClient { BaseAddress = new Uri(proxy.Url) };
foreach (var path in new[] { "/limited", "/limited", "/limited", "/open" })
    Console.WriteLine($"{path}: {(int)(await http.GetAsync(path)).StatusCode}");
```

```text
/limited: 200
/limited: 200
/limited: 429
/open: 200
```

Так же подключаются `AuthorizationPolicy`, `CorsPolicy`, `OutputCachePolicy` и `TimeoutPolicy` маршрута. Ограничение частоты в памяти действует на один экземпляр прокси: при трёх репликах общий предел втрое больше.

## Внутреннее устройство и подвохи

- Пересылку выполняет `IHttpForwarder`: он отправляет запрос через `HttpMessageInvoker` и передаёт тела потоком в обе стороны, не буферизуя их целиком. Его можно использовать напрямую без маршрутов (`MapForwarder`).
- Поэтому повторить запрос после начала передачи тела нельзя, а автоматических повторов нет: для неидемпотентных операций они опасны.
- Поддерживаются HTTP/1.1, HTTP/2, gRPC и WebSockets; версия к backend настраивается в `HttpRequest`.
- Прокси — единая точка отказа: нужны несколько реплик за балансировщиком.
- Не превращайте шлюз в место бизнес-логики: сборка ответов из нескольких сервисов — это уже BFF, и она связывает шлюз со всеми.
- Аутентификация на шлюзе не отменяет проверку прав в самих сервисах.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что такое cluster?</summary>

Набор destinations и политики для них.

→ [основы](basics.ru.md#конфигурация-из-файла)

</details>

<details><summary>2. Что вернёт прокси, если маршрут не совпал?</summary>

404\.

→ [основы](basics.ru.md#первый-прокси)

</details>

<details><summary>3. Какой `Host` видит backend?</summary>

Свой, не клиентский.

→ [продвинутая](advanced.ru.md#преобразования-и-заголовки)

</details>

<details><summary>4. Политика балансировки по умолчанию?</summary>

`PowerOfTwoChoices`.

→ [продвинутая](advanced.ru.md#политики-балансировки)

</details>

<details><summary>5. Почему пассивная проверка пропускает ошибки клиенту?</summary>

Она учится на настоящих запросах.

→ [продвинутая](advanced.ru.md#пассивные-проверки)

</details>

<details><summary>6. Что означают 502, 503 и 504?</summary>

Нет соединения, нет destination, таймаут.

→ [продвинутая](advanced.ru.md#таймауты-и-коды-ошибок)

</details>

<details><summary>7. Что нужно добавить в свой конвейер?</summary>

Affinity, балансировку и пассивные проверки.

→ [эксперт](expert.ru.md#свой-конвейер-прокси)

</details>

<details><summary>8. Делает ли YARP повторы?</summary>

Нет.

→ [эксперт](expert.ru.md#внутреннее-устройство-и-подвохи)

</details>

<details><summary>9. Что нужно, чтобы читать маршруты из базы?</summary>

Свой `IProxyConfigProvider`.

→ [эксперт](expert.ru.md#обновление-конфигурации-на-лету)

</details>

<details><summary>10. Где действует ограничение частоты в памяти?</summary>

Только на одном экземпляре прокси.

→ [эксперт](expert.ru.md#политики-aspnet-core-на-маршрутах)

</details>

<details><summary>11. На что нельзя полагаться при session affinity?</summary>

Что узел и его состояние никуда не денутся.

→ [продвинутая](advanced.ru.md#привязка-сессии)

</details>

<details><summary>12. Что задаёт route?</summary>

Условия совпадения и кластер.

→ [основы](basics.ru.md#конфигурация-из-файла)

</details>


## Чек-лист code review

- [ ] Конфигурация проверяется до применения, ошибочная не заменяет рабочую.
- [ ] Заголовки от клиента, которым доверяет backend (`X-Forwarded-*`, идентификатор пользователя), перезаписываются на прокси.
- [ ] Заданы таймауты и ограничения на размер запроса.
- [ ] Проверки здоровья не выводят из работы все узлы разом из-за общей зависимости.
- [ ] Маршрут, требующий входа, имеет политику авторизации.
- [ ] Повторы не применяются к неидемпотентным запросам.

## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Масштабирование и балансировка](../../modules/02-scalability-and-load-balancing/overview.ru.md)
- [05 · Проектирование API](../../modules/05-api-design/overview.ru.md)
- [09 · Паттерны надёжности](../../modules/09-reliability-patterns/overview.ru.md)
- [ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)
- [Ingress и Gateway API](../../../kubernetes/modules/09-ingress-and-gateway-api/overview.ru.md)
- [Orleans](../../libraries/orleans/overview.ru.md)

## Источники

- [YARP overview](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/yarp-overview)
- [YARP configuration files](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/config-files)
- [Transforms](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/transforms)
- [Destination health checks](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/dests-health-checks)
- [Load balancing](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/load-balancing)
- [Timeouts](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/timeouts)
