---
title: "YARP: advanced"
lang: en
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

# YARP: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Headers, load balancing and resilience.

## Transforms and headers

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

- The prefix is removed from the path.
- The backend sees its own `Host`; the original travels in `X-Forwarded-Host`.
- The client's `X-Forwarded-For` was replaced with the real connection address.

If another proxy sits in front of YARP, configure forwarded headers handling with trusted addresses or change the transform action. The `RequestHeaderOriginalHost` transform forwards the original `Host`.

## Load balancing policies

| Policy | Choice |
|---|---|
| `PowerOfTwoChoices` (default) | of two random ones, the one with fewer requests |
| `RoundRobin` | in turn |
| `LeastRequests` | the least busy, examining all |
| `Random` | random |
| `FirstAlphabetical` | the first by name — for active and standby |

A custom policy implements `ILoadBalancingPolicy`.

## Active health checks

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

The proxy polls `/health` itself and excludes a destination after the set number of consecutive failures.

## Passive health checks

Here the second destination is dead:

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

Conclusions come from real requests, so the client receives errors for the first ones. The default policy evaluates the failure rate only after a minimum number of requests (lowered to 3 here): with default settings light traffic may keep a dead node in rotation for long.

## Session affinity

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

Affinity rests on a cookie, so a client without cookies is balanced as usual. It is an optimisation (a local cache), not a guarantee: a destination may disappear, so it must not be the only holder of state.

## Timeouts and error codes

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

502 — the connection failed, 504 — `ActivityTimeout` was exceeded (idle time with no data flowing, 100 seconds by default), 503 — no destination available, 404 — no route matched. To bound total duration there are ASP.NET Core request timeouts and the route's `TimeoutPolicy`.

## Related materials

- [Expert theory](expert.en.md)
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
