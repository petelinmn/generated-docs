---
title: "YARP: expert"
lang: en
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

# YARP: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Extending the pipeline, dynamic configuration and internals.

## A custom proxy pipeline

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

Passing a delegate to `MapReverseProxy` replaces the inner pipeline: you must add `UseSessionAffinity`, `UseLoadBalancing` and `UsePassiveHealthChecks` yourself, otherwise the corresponding feature does not work.

## Updating configuration at run time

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

A custom `IProxyConfigProvider` reads routes from a database or service discovery.

## ASP.NET Core policies on routes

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

A route's `AuthorizationPolicy`, `CorsPolicy`, `OutputCachePolicy` and `TimeoutPolicy` plug in the same way. In-memory rate limiting is per proxy instance: with three replicas the total limit is three times higher.

## Internals and pitfalls

- Forwarding is done by `IHttpForwarder`: it sends the request through an `HttpMessageInvoker` and streams bodies both ways without buffering them whole. It can be used directly without routes (`MapForwarder`).
- Hence a request cannot be replayed once its body started streaming, and there are no automatic retries: they are dangerous for non-idempotent operations.
- HTTP/1.1, HTTP/2, gRPC and WebSockets are supported; the version towards the backend is set in `HttpRequest`.
- The proxy is a single point of failure: run several replicas behind a load balancer.
- Do not turn the gateway into a home for business logic: composing responses from several services is already a BFF and couples the gateway to all of them.
- Authentication at the gateway does not remove permission checks in the services.

> ⚠️ Check: `MapForwarder`, gRPC, WebSockets, `RequestHeaderOriginalHost`, `AuthorizationPolicy`, `CorsPolicy`, `OutputCachePolicy`, `TimeoutPolicy` and running behind another proxy were not exercised.

## Interview questions

<details><summary>1. What is a cluster?</summary>

A set of destinations with their policies.

→ [basics](basics.en.md#configuration-from-a-file)

</details>

<details><summary>2. What does the proxy return when no route matches?</summary>

404\.

→ [basics](basics.en.md#the-first-proxy)

</details>

<details><summary>3. Which `Host` does the backend see?</summary>

Its own, not the client's.

→ [advanced](advanced.en.md#transforms-and-headers)

</details>

<details><summary>4. The default balancing policy?</summary>

`PowerOfTwoChoices`.

→ [advanced](advanced.en.md#load-balancing-policies)

</details>

<details><summary>5. Why do passive checks let errors reach the client?</summary>

They learn from real requests.

→ [advanced](advanced.en.md#passive-health-checks)

</details>

<details><summary>6. What do 502, 503 and 504 mean?</summary>

No connection, no destination, timeout.

→ [advanced](advanced.en.md#timeouts-and-error-codes)

</details>

<details><summary>7. What must a custom pipeline add?</summary>

Affinity, load balancing and passive checks.

→ [expert](expert.en.md#a-custom-proxy-pipeline)

</details>

<details><summary>8. Does YARP retry?</summary>

No.

→ [expert](expert.en.md#internals-and-pitfalls)

</details>

<details><summary>9. What is needed to read routes from a database?</summary>

A custom `IProxyConfigProvider`.

→ [expert](expert.en.md#updating-configuration-at-run-time)

</details>

<details><summary>10. What does in-memory rate limiting cover?</summary>

A single proxy instance only.

→ [expert](expert.en.md#aspnet-core-policies-on-routes)

</details>

<details><summary>11. What must you not rely on with session affinity?</summary>

That the node and its state stay.

→ [advanced](advanced.en.md#session-affinity)

</details>

<details><summary>12. What does a route define?</summary>

Match conditions and a cluster.

→ [basics](basics.en.md#configuration-from-a-file)

</details>


## Code review checklist

- [ ] Configuration is validated before it is applied, and a broken one does not replace a working one.
- [ ] Client headers the backend trusts (`X-Forwarded-*`, user identity) are overwritten at the proxy.
- [ ] Timeouts and request size limits are set.
- [ ] Health checks do not take all nodes out at once because of a shared dependency.
- [ ] A route that requires sign-in has an authorisation policy.
- [ ] Retries are not applied to non-idempotent requests.

## Related materials

- [Quiz](quiz.en.md)
- [02 · Scalability and load balancing](../../modules/02-scalability-and-load-balancing/overview.en.md)
- [05 · API design](../../modules/05-api-design/overview.en.md)
- [09 · Reliability patterns](../../modules/09-reliability-patterns/overview.en.md)
- [ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)
- [Ingress and Gateway API](../../../kubernetes/modules/09-ingress-and-gateway-api/overview.en.md)
- [Orleans](../../libraries/orleans/overview.en.md)

## Sources

- [YARP overview](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/yarp-overview)
- [YARP configuration files](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/config-files)
- [Transforms](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/transforms)
- [Destination health checks](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/dests-health-checks)
- [Load balancing](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/load-balancing)
- [Timeouts](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/timeouts)
