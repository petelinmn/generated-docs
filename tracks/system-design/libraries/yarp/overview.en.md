---
title: "YARP"
lang: en
track: system-design
kind: library
doc: overview
slug: yarp
part: 2
levels: [1, 2, 3, 4]
tags: [yarp, reverse-proxy, api-gateway, load-balancing, aspnet-core]
versions: "YARP 2.3.0, .NET 11"
status: draft
updated: 2026-12-07
---

# YARP

🌐 [Русский](overview.ru.md) · **English**

> YARP (Yet Another Reverse Proxy) is a library for building a reverse proxy or API gateway inside an ASP.NET Core application.

## In short

The proxy is described by routes and clusters, and everything else is the ordinary ASP.NET Core pipeline: authentication, rate limiting, your own middleware. All examples ran on YARP 2.3.0 and .NET 11, with the proxy and backends in one process on loopback.

## Key ideas

- A route decides what matched; a cluster decides where to send it.
- Configuration changes apply without a restart.
- `Host` is replaced with the destination's by default.
- The proxy does not trust client-supplied `X-Forwarded-*`.
- YARP does not retry requests by itself.

## Minimal example

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddReverseProxy().LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));
var app = builder.Build();
app.MapReverseProxy();
app.Run();
```

## When to use and when not

| Situation | Solution |
|---|---|
| A gateway with logic written in C# | YARP |
| Only routing and TLS in a cluster | Ingress or Gateway API |
| A ready proxy without code | Nginx, Envoy, HAProxy |
| A managed API gateway with a portal and quotas | cloud API Management |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | routes, clusters, configuration |
| [2. Advanced theory](advanced.en.md) | transforms, load balancing, health checks, timeouts |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn system-design yarp level 5` |
| 6. Tests | not created yet — `/learn system-design yarp level 6` |

## Related materials

- [02 · Scalability and load balancing](../../modules/02-scalability-and-load-balancing/overview.en.md)
- [05 · API design](../../modules/05-api-design/overview.en.md)
- [09 · Reliability patterns](../../modules/09-reliability-patterns/overview.en.md)
- [ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)
- [Ingress and Gateway API](../../../kubernetes/modules/09-ingress-and-gateway-api/overview.en.md)
- [Orleans](../../libraries/orleans/overview.en.md)
- [Cloud: networking](../../../cloud/modules/05-networking/overview.en.md)
