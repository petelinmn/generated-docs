---
title: "YARP: базовая теория"
lang: ru
track: system-design
kind: library
doc: basics
slug: yarp
part: 2
tags: [yarp, reverse-proxy, api-gateway, load-balancing, aspnet-core]
versions: "YARP 2.3.0, .NET 11"
status: draft
updated: 2026-12-08
---

# YARP: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Пакет — `Yarp.ReverseProxy`. В примерах используется общий вспомогательный файл, который запускает приложения на свободных портах.

## Вспомогательный код

`Demo.cs`:

```csharp
using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Yarp.ReverseProxy.Configuration;

public static class Demo
{
    // Starts an app on a free loopback port and returns it with its base address.
    public static async Task<(WebApplication App, string Url)> Start(Action<WebApplicationBuilder>? build, Action<WebApplication> map)
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        build?.Invoke(builder);
        var app = builder.Build();
        map(app);
        await app.StartAsync();
        var url = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        return (app, url);
    }

    // A backend that reports its name and what it received.
    public static Task<(WebApplication App, string Url)> Backend(string name) =>
        Start(null, app => app.Map("/{**path}", (HttpRequest r) => $"{name}: {r.Method} {r.Path}{r.QueryString}"));

    public static ClusterConfig Cluster(string id, string? policy, params string[] urls) => new()
    {
        ClusterId = id,
        LoadBalancingPolicy = policy,
        Destinations = urls.Select((u, i) => (Key: $"d{i + 1}", Value: new DestinationConfig { Address = u }))
            .ToDictionary(x => x.Key, x => x.Value),
    };

    public static RouteConfig Route(string id, string path, string cluster) =>
        new() { RouteId = id, ClusterId = cluster, Match = new RouteMatch { Path = path } };

    public static Task<(WebApplication App, string Url)> Proxy(RouteConfig[] routes, ClusterConfig[] clusters) =>
        Start(b => b.Services.AddReverseProxy().LoadFromMemory(routes, clusters), app => app.MapReverseProxy());
}
```

В начале каждого `Program.cs` подразумеваются:

```csharp
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Forwarder;
using Yarp.ReverseProxy.Model;
using Yarp.ReverseProxy.Transforms;
```

## Первый прокси

```csharp
var a = await Demo.Backend("a");
var b = await Demo.Backend("b");
var proxy = await Demo.Proxy(
    [Demo.Route("api", "/api/{**rest}", "orders")],
    [Demo.Cluster("orders", "RoundRobin", a.Url, b.Url)]);

using var http = new HttpClient { BaseAddress = new Uri(proxy.Url) };
for (var i = 0; i < 3; i++) Console.WriteLine(await http.GetStringAsync("/api/orders?id=1"));
Console.WriteLine((int)(await http.GetAsync("/other")).StatusCode);
```

```text
b: GET /api/orders?id=1
a: GET /api/orders?id=1
b: GET /api/orders?id=1
404
```

`{**rest}` захватывает остаток пути, путь и строка запроса пересылаются как есть. Несовпавший запрос получает 404 от самого прокси.

## Конфигурация из файла

`appsettings.json`:

```json
{
  "ReverseProxy": {
    "Routes": {
      "catalog": {
        "ClusterId": "catalog",
        "Match": { "Path": "/catalog/{**rest}", "Methods": [ "GET" ] },
        "Transforms": [ { "PathRemovePrefix": "/catalog" } ]
      }
    },
    "Clusters": {
      "catalog": {
        "Destinations": { "d1": { "Address": "http://127.0.0.1:1/" } }
      }
    }
  }
}
```

```csharp
var back = await Demo.Backend("catalog");
var proxy = await Demo.Start(
    builder =>
    {
        // The address is known only at run time, so override it on top of appsettings.json.
        builder.Configuration["ReverseProxy:Clusters:catalog:Destinations:d1:Address"] = back.Url;
        builder.Services.AddReverseProxy().LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));
    },
    app => app.MapReverseProxy());

using var http = new HttpClient { BaseAddress = new Uri(proxy.Url) };
Console.WriteLine(await http.GetStringAsync("/catalog/items/5"));
Console.WriteLine((int)(await http.PostAsync("/catalog/items/5", null)).StatusCode);
```

```text
catalog: GET /items/5
405
```

`LoadFromConfig` перечитывает конфигурацию при изменении источника. POST не совпал с маршрутом из-за ограничения `Methods`.

## Основные понятия

| Понятие | Что задаёт |
|---|---|
| Route | условия совпадения (путь, методы, хосты, заголовки, query) и кластер |
| Cluster | набор destinations и политики: балансировка, здоровье, affinity, настройки запроса |
| Destination | адрес backend |
| Transform | изменение запроса или ответа на маршруте |

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
