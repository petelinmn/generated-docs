---
title: "YARP: продвинутая теория"
lang: ru
track: system-design
kind: library
doc: advanced
slug: yarp
part: 2
tags: [yarp, reverse-proxy, api-gateway, load-balancing, aspnet-core]
versions: "YARP 2.3.0, .NET 11"
status: draft
updated: 2026-12-08
---

# YARP: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Преобразования и заголовки

```csharp
var back = await Demo.Start(null, app => app.Map("/{**p}", (HttpRequest r) => string.Join("\n",
    $"path: {r.Path}",
    $"Host is the destination's: {r.Host.Value!.Contains("127.0.0.1")}",
    $"X-Forwarded-Host present: {r.Headers.ContainsKey("X-Forwarded-Host")}",
    $"X-Forwarded-Proto: {r.Headers["X-Forwarded-Proto"]}",
    $"X-Forwarded-For: {r.Headers["X-Forwarded-For"]}",
    $"X-App: {r.Headers["X-App"]}")));

var route = Demo.Route("api", "/shop/{**rest}", "c")
    .WithTransformPathRemovePrefix("/shop")
    .WithTransformRequestHeader("X-App", "gateway")
    .WithTransformResponseHeader("X-Proxied", "yes");
var proxy = await Demo.Proxy([route], [Demo.Cluster("c", null, back.Url)]);

using var http = new HttpClient { BaseAddress = new Uri(proxy.Url) };
using var request = new HttpRequestMessage(HttpMethod.Get, "/shop/items/5");
request.Headers.Host = "shop.example.com";
request.Headers.Add("X-Forwarded-For", "203.0.113.9"); // sent by the client
var response = await http.SendAsync(request);
Console.WriteLine(await response.Content.ReadAsStringAsync());
Console.WriteLine($"X-Proxied: {response.Headers.GetValues("X-Proxied").First()}");
```

```text
path: /items/5
Host is the destination's: True
X-Forwarded-Host present: True
X-Forwarded-Proto: http
X-Forwarded-For: 127.0.0.1
X-App: gateway
X-Proxied: yes
```

- Префикс удалён из пути.
- Backend видит свой собственный `Host`; исходный передаётся в `X-Forwarded-Host`.
- Присланный клиентом `X-Forwarded-For` заменён настоящим адресом соединения.

Если перед YARP стоит ещё один прокси, настройте обработку forwarded-заголовков с доверенными адресами или измените действие преобразования. Исходный `Host` передаёт преобразование `RequestHeaderOriginalHost`.

## Политики балансировки

| Политика | Выбор |
|---|---|
| `PowerOfTwoChoices` (по умолчанию) | из двух случайных тот, у кого меньше запросов |
| `RoundRobin` | по кругу |
| `LeastRequests` | наименее занятый, с просмотром всех |
| `Random` | случайный |
| `FirstAlphabetical` | первый по имени — для схемы «основной и резервный» |

Свою политику реализуют через `ILoadBalancingPolicy`.

## Активные проверки здоровья

```csharp
var healthy = true;
var a = await Demo.Backend("a");
var b = await Demo.Start(null, app =>
{
    app.Map("/health", () => healthy ? Results.Ok() : Results.StatusCode(503));
    app.Map("/{**p}", () => "b: ok");
});
var cluster = Demo.Cluster("c", "RoundRobin", a.Url, b.Url) with
{
    HealthCheck = new HealthCheckConfig
    {
        Active = new ActiveHealthCheckConfig
        {
            Enabled = true, Interval = TimeSpan.FromMilliseconds(300), Path = "/health", Policy = "ConsecutiveFailures",
        },
    },
    Metadata = new Dictionary<string, string> { ["ConsecutiveFailuresHealthPolicy.Threshold"] = "2" },
};
var proxy = await Demo.Proxy([Demo.Route("r", "/{**p}", "c")], [cluster]);
using var http = new HttpClient { BaseAddress = new Uri(proxy.Url) };

async Task Show(string label)
{
    var names = new SortedSet<string>();
    for (var i = 0; i < 6; i++) names.Add((await http.GetStringAsync("/x")).Split(':')[0]);
    Console.WriteLine($"{label}: {string.Join(",", names)}");
}

await Task.Delay(1000); await Show("both healthy");
healthy = false; await Task.Delay(1500); await Show("b fails checks");
healthy = true; await Task.Delay(1500); await Show("b recovered");
```

```text
both healthy: a,b
b fails checks: a
b recovered: a,b
```

Прокси сам опрашивает `/health` и исключает destination после заданного числа неудач подряд.

## Пассивные проверки

Здесь второй destination мёртв:

```csharp
var a = await Demo.Backend("a");
var cluster = Demo.Cluster("c", "RoundRobin", a.Url, "http://127.0.0.1:1") with
{
    HealthCheck = new HealthCheckConfig
    {
        Passive = new PassiveHealthCheckConfig { Enabled = true, ReactivationPeriod = TimeSpan.FromMinutes(1) },
    },
};
var proxy = await Demo.Start(
    builder =>
    {
        builder.Services.Configure<Yarp.ReverseProxy.Health.TransportFailureRateHealthPolicyOptions>(
            o => o.MinimalTotalCountThreshold = 3);
        builder.Services.AddReverseProxy().LoadFromMemory([Demo.Route("r", "/{**p}", "c")], [cluster]);
    },
    app => app.MapReverseProxy());

using var http = new HttpClient { BaseAddress = new Uri(proxy.Url) };
var codes = new List<int>();
for (var i = 0; i < 14; i++) codes.Add((int)(await http.GetAsync("/x")).StatusCode);
Console.WriteLine(string.Join(" ", codes));
```

```text
502 200 502 200 502 200 200 200 200 200 200 200 200 200
```

Выводы делаются по настоящим запросам, поэтому первые из них клиент получает с ошибкой. Политика по умолчанию оценивает долю отказов только после минимального числа запросов (здесь уменьшено до 3): при настройках по умолчанию редкий трафик может долго не исключать мёртвый узел.

## Привязка сессии

```csharp
var a = await Demo.Backend("a");
var b = await Demo.Backend("b");
var cluster = Demo.Cluster("c", "RoundRobin", a.Url, b.Url) with
{
    SessionAffinity = new SessionAffinityConfig { Enabled = true, Policy = "HashCookie", AffinityKeyName = "learn.affinity" },
};
var proxy = await Demo.Proxy([Demo.Route("r", "/{**p}", "c")], [cluster]);

async Task<int> Destinations(bool cookies)
{
    using var http = new HttpClient(new HttpClientHandler { UseCookies = cookies }) { BaseAddress = new Uri(proxy.Url) };
    var seen = new HashSet<string>();
    for (var i = 0; i < 6; i++) seen.Add((await http.GetStringAsync("/x")).Split(':')[0]);
    return seen.Count;
}

Console.WriteLine($"with cookie: {await Destinations(true)} destination(s)");
Console.WriteLine($"without cookie: {await Destinations(false)} destination(s)");
```

```text
with cookie: 1 destination(s)
without cookie: 2 destination(s)
```

Привязка держится на cookie, поэтому клиент без cookie распределяется как обычно. Это оптимизация (локальный кэш), а не гарантия: destination может исчезнуть, и состояние на нём не должно быть единственным.

## Таймауты и коды ошибок

```csharp
var slow = await Demo.Start(null, app => app.Map("/{**p}", async () => { await Task.Delay(3000); return "late"; }));
var proxy = await Demo.Proxy(
    [Demo.Route("dead", "/dead", "dead"), Demo.Route("slow", "/slow", "slow"), Demo.Route("none", "/none", "none")],
    [Demo.Cluster("dead", null, "http://127.0.0.1:1"),
     Demo.Cluster("slow", null, slow.Url) with
     {
         HttpRequest = new ForwarderRequestConfig { ActivityTimeout = TimeSpan.FromSeconds(1) },
     },
     Demo.Cluster("none", null)]);

using var http = new HttpClient { BaseAddress = new Uri(proxy.Url) };
foreach (var path in new[] { "/dead", "/slow", "/none", "/missing" })
    Console.WriteLine($"{path}: {(int)(await http.GetAsync(path)).StatusCode}");
```

```text
/dead: 502
/slow: 504
/none: 503
/missing: 404
```

502 — не удалось соединиться, 504 — превышен `ActivityTimeout` (простой без передачи данных, по умолчанию 100 секунд), 503 — нет доступных destination, 404 — не совпал ни один маршрут. Для ограничения полной длительности есть request timeouts ASP.NET Core и свойство маршрута `TimeoutPolicy`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
