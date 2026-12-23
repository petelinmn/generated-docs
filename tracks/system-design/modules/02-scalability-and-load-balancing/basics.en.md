---
title: "Scaling and load balancing: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 02-scalability-and-load-balancing
part: 1
tags: [scalability, load-balancing, stateless, yarp, round-robin, reverse-proxy]
versions: ".NET 11, C# 15, YARP 2.3.0 (code checked by running on the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Scaling and load balancing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Design process](../01-design-process/basics.en.md), HTTP, ASP.NET Core at the Minimal API level · **Time:** ~2 h

## What this module is about

The calculation in [module 01](../01-design-process/basics.en.md) showed about 35 thousand reads and 7 thousand writes per second at the peak for the messenger. One server cannot withstand that, and if it fails nothing works at all. The solution is several copies of the application and a component that distributes requests among them.

The module answers these questions:

1. **How to increase capacity**: buy a bigger server or run several.
2. **What this demands of the application**: what a stateless service is and what breaks without it.
3. **How a balancer chooses an instance** and how to build a simple balancer with YARP.

After the module you will be able to explain why application instances must not keep sessions in their own memory, choose between an L4 and an L7 balancer, compare request distribution algorithms and run a gateway that spreads requests over two servers. The next step is [caching](../03-caching/basics.en.md): how to take part of the load off a storage that does not scale by itself either.

## Vertical and horizontal scaling

An analogy: a cafe with a queue at the door. You can buy a more powerful stove and hire a faster cook (**vertical** scaling, scale up). Or you can open a second kitchen and put a person at the entrance who directs guests (**horizontal**, scale out). The first is simpler but the stove has a ceiling; the second gives headroom and survives the breakdown of one kitchen, but needs someone to distribute the guests.

```mermaid
flowchart LR
    C[Clients] --> LB[Load balancer]
    LB --> A[Instance 1]
    LB --> B[Instance 2]
    LB --> D[Instance 3]
    A & B & D --> S[(Shared storage: database, cache)]
```

| | Vertical (scale up) | Horizontal (scale out) |
|---|---|---|
| What we do | more CPU and memory on one node | more instances |
| Code changes | usually none | a stateless service is needed |
| Ceiling | the biggest available machine | coordination and shared resources |
| Machine failure | the whole service is down | the other instances keep working |
| Cost | grows faster than capacity | grows almost linearly |

In practice they are combined: it is usually simpler to grow vertically at first, and to move to horizontal when you hit the ceiling or need fault tolerance.

## Preparation

A .NET SDK is required (the track's code targets .NET 11, the examples were checked on .NET 10). Create a console project and add the YARP package, and place the files from the sections below next to `Program.cs`:

```bash
dotnet new console -o scaling
cd scaling
dotnet add package Yarp.ReverseProxy --version 2.3.0
```

In `scaling.csproj` add a reference to ASP.NET Core so the console project can start web servers:

```xml
<ItemGroup>
  <FrameworkReference Include="Microsoft.AspNetCore.App" />
</ItemGroup>
```

All examples live in the namespace `Scaling.Examples`; the finished files are in [code/Examples/](code/Examples/), the tests in [code/Tests/](code/Tests/), and `dotnet test` in the `code/` folder runs them. `Program.cs` is assembled in parts: each section below adds its piece.

## A stateless service

**State** is data an instance remembers between requests: whether a user is logged in, what is in the cart, which files were uploaded. If the state lives in the memory of one instance, then with several instances the next request may land on another one that knows nothing. A service that keeps nothing needed by later requests is called **stateless**: any instance can handle any request.

The file `Ex08_StatelessSessions.cs`:

```csharp
// Example: why instances behind a balancer must be stateless.
// Module: system-design/02-scalability-and-load-balancing (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Sessions"
using System.Collections.Concurrent;

namespace Scaling.Examples;

// A store of sessions: user name by session id.
public interface ISessionStore
{
    void Save(string sessionId, string user);
    string? Find(string sessionId);
}

// Lives inside one instance: invisible to the others.
public sealed class LocalSessions : ISessionStore
{
    private readonly ConcurrentDictionary<string, string> _sessions = new();
    public void Save(string sessionId, string user) => _sessions[sessionId] = user;
    public string? Find(string sessionId) => _sessions.GetValueOrDefault(sessionId);
}

// One application instance. It does not know whether its store is local or shared.
public sealed class AppInstance(string name, ISessionStore sessions)
{
    public string Login(string sessionId, string user)
    {
        sessions.Save(sessionId, user);
        return $"{name}: logged in as {user}";
    }

    public string Profile(string sessionId) =>
        sessions.Find(sessionId) is { } user
            ? $"{name}: hello, {user}"
            : $"{name}: please log in";
}
```

`AppInstance` does not know where sessions are kept: it is given an `ISessionStore`. `LocalSessions` keeps them in a dictionary inside the process. The file `Ex01_Balancers.cs` (explained in the next section) contains `RoundRobin`, so put it in the project now. The start of `Program.cs`:

```csharp
using Scaling.Examples;

// 1. Stateful instances: the session lives in the memory of one instance.
var rr = new RoundRobin(["a", "b"]);
var local = new Dictionary<string, AppInstance>
{
    ["a"] = new("a", new LocalSessions()),
    ["b"] = new("b", new LocalSessions()),
};
Console.WriteLine(local[rr.Pick()].Login("s1", "anna"));
Console.WriteLine(local[rr.Pick()].Profile("s1"));

// 2. Stateless instances: the session is in a store shared by all.
var shared = new LocalSessions(); // stands in for a database or a distributed cache
var sa = new AppInstance("a", shared);
var sb = new AppInstance("b", shared);
Console.WriteLine(sa.Login("s2", "boris"));
Console.WriteLine(sb.Profile("s2"));
```

```text
a: logged in as anna
b: please log in
a: logged in as boris
b: hello, boris
```

Walk-through:

- The first pair of lines shows instances with their own memory. Anna logged in through instance `a`, the balancer sent the next request to `b`, which has no session: "please log in". For the user this looks like a random logout.
- The second pair has both instances using one store. Boris logged in through `a`, the profile was requested from `b`, and the session was found.
- In the example the shared store is the same `LocalSessions` class, but one object for both. In a real system it is a database or a distributed cache ([module 03](../03-caching/basics.en.md)): a separate service available to all instances over the network.

State is moved to a shared store: sessions to a cache, files to object storage, counters to a database. A side benefit: an instance can be killed and replaced by a new one at any moment without losing anything, so instances can be added and removed by load automatically.

## L4 and L7 balancers

A **load balancer** is a component that accepts client requests and distributes them among instances. The "levels" are numbers of layers of the network model: L4 is transport (TCP/UDP), L7 is application (HTTP).

| | L4 | L7 |
|---|---|---|
| What it sees | IP addresses and ports, a TCP/UDP stream | HTTP: path, headers, cookies |
| The decision is made | per connection | per request |
| Capabilities | fast and simple | routing by path, TLS termination, retries, request rewriting |
| Cost | minimal CPU load | more work per request |

The difference matters for HTTP/2 and gRPC: one long connection carries many requests, and an L4 balancer, which chooses an instance once per connection, sends all of them to the same node. L7 spreads them one by one. More about network layers is in the [networks track](../../../networks/overview.en.md).

## Request distribution algorithms

The file `Ex01_Balancers.cs` contains algorithms that appear in other modules too:

```csharp
// Example: round robin, weighted round robin, least connections, power of two choices.
// Module: system-design/02-scalability-and-load-balancing (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Balancer"
namespace Scaling.Examples;

public sealed class RoundRobin(IReadOnlyList<string> nodes)
{
    private int _next = -1;

    public string Pick()
    {
        // The uint cast keeps the index non-negative after the counter overflows.
        uint i = unchecked((uint)Interlocked.Increment(ref _next));
        return nodes[(int)(i % (uint)nodes.Count)];
    }
}

// Smooth weighted round robin: heavy nodes are spread out instead of served in bursts.
public sealed class SmoothWeightedRoundRobin(params (string Node, int Weight)[] nodes)
{
    private readonly int[] _current = new int[nodes.Length];
    private readonly int _total = nodes.Sum(n => n.Weight);
    private readonly Lock _gate = new();

    public string Pick()
    {
        lock (_gate)
        {
            int best = 0;
            for (int i = 0; i < nodes.Length; i++)
            {
                _current[i] += nodes[i].Weight;
                if (_current[i] > _current[best]) best = i;
            }
            _current[best] -= _total;
            return nodes[best].Node;
        }
    }
}

public sealed class Backend(string name)
{
    private int _active;
    public string Name { get; } = name;
    public int Active => Volatile.Read(ref _active);
    public void Start() => Interlocked.Increment(ref _active);
    public void Finish() => Interlocked.Decrement(ref _active);
}

public static class LoadAware
{
    public static Backend LeastConnections(IReadOnlyList<Backend> nodes) => nodes.MinBy(n => n.Active)!;

    // Compare two distinct random nodes: much better than one random pick, at O(1) cost.
    public static Backend PowerOfTwoChoices(IReadOnlyList<Backend> nodes, Random random)
    {
        if (nodes.Count == 1) return nodes[0];
        int a = random.Next(nodes.Count);
        int b = random.Next(nodes.Count - 1);
        if (b >= a) b++;
        return nodes[a].Active <= nodes[b].Active ? nodes[a] : nodes[b];
    }
}
```

**Round robin** is the simplest: requests go to nodes in turn. The counter is shared by all threads, so it is incremented atomically (`Interlocked.Increment`); the cast to `uint` keeps the index from going negative after the counter overflows. It works well when requests cost about the same and nodes have about the same power.

**Least connections** picks the node with the fewest active requests. It is better with unequal requests: a node stuck on long requests stops receiving new ones. **Power of two choices** compares only two random nodes and takes the less loaded one: almost as good, without scanning all nodes; **weighted round robin** accounts for different node power (weight 3 against 1 means three times as many requests). The last two are covered in the [advanced theory](advanced.en.md).

The continuation of `Program.cs`:

```csharp
// 3. Round robin spreads 9 requests over 3 nodes.
var three = new RoundRobin(["n1", "n2", "n3"]);
Console.WriteLine(string.Join(" ", Enumerable.Range(0, 9).Select(_ => three.Pick())));

// 4. Least connections picks the node with the fewest active requests.
var backends = new[] { new Backend("n1"), new Backend("n2"), new Backend("n3") };
for (int i = 0; i < 3; i++) backends[0].Start();
backends[1].Start();
for (int i = 0; i < 2; i++) backends[2].Start();
Console.WriteLine("active: " + string.Join(", ", backends.Select(b => $"{b.Name}={b.Active}")));
Console.WriteLine("least connections picks: " + LoadAware.LeastConnections(backends).Name);
```

```text
n1 n2 n3 n1 n2 n3 n1 n2 n3
active: n1=3, n2=1, n3=2
least connections picks: n2
```

Walk-through: round robin spread nine requests evenly, three per node, without looking at load. Least connections saw that `n1` has three active requests, `n3` two and `n2` one, and chose `n2`.

## A balancer on YARP

YARP (Yet Another Reverse Proxy) is a reverse proxy library for ASP.NET Core. A **reverse proxy** accepts requests on behalf of servers and forwards them: the client talks only to it. YARP configuration consists of **routes** (which requests go where) and **clusters** (a set of destination addresses and a selection policy).

The file `Ex04_YarpGateway.cs`:

```csharp
// Example: a YARP reverse proxy balancing two in-process backends over loopback.
// Module: system-design/02-scalability-and-load-balancing (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Yarp"
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.LoadBalancing;

namespace Scaling.Examples;

public static class YarpGateway
{
    private static WebApplicationBuilder LoopbackBuilder()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0"); // port 0: the OS picks a free port
        return builder;
    }

    public static string AddressOf(WebApplication app) =>
        app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();

    public static async Task<WebApplication> StartBackendAsync(string name)
    {
        var app = LoopbackBuilder().Build();
        app.MapGet("/", () => name);
        await app.StartAsync();
        return app;
    }

    public static async Task<WebApplication> StartGatewayAsync(params string[] backendAddresses)
    {
        var builder = LoopbackBuilder();

        var route = new RouteConfig
        {
            RouteId = "all",
            ClusterId = "api",
            Match = new RouteMatch { Path = "{**catch-all}" },
        };
        var cluster = new ClusterConfig
        {
            ClusterId = "api",
            LoadBalancingPolicy = LoadBalancingPolicies.RoundRobin,
            Destinations = backendAddresses
                .Index()
                .ToDictionary(d => $"d{d.Index}", d => new DestinationConfig { Address = d.Item }),
        };
        builder.Services.AddReverseProxy().LoadFromMemory([route], [cluster]);

        var app = builder.Build();
        app.MapReverseProxy();
        await app.StartAsync();
        return app;
    }
}
```

`StartBackendAsync` starts a small server that answers any request with its own name. `StartGatewayAsync` starts the gateway: one route `{**catch-all}` (any path) leads to the cluster `api` with the `RoundRobin` policy and the given addresses. Port `0` in `UseUrls` means "pick a free port", so the examples do not clash with other programs. The end of `Program.cs`:

```csharp
// 5. A YARP gateway in front of two backends.
await using var one = await YarpGateway.StartBackendAsync("one");
await using var two = await YarpGateway.StartBackendAsync("two");
await using var gateway = await YarpGateway.StartGatewayAsync(
    YarpGateway.AddressOf(one), YarpGateway.AddressOf(two));
using var client = new HttpClient { BaseAddress = new Uri(YarpGateway.AddressOf(gateway)) };
for (int i = 0; i < 4; i++)
    Console.WriteLine("gateway answer: " + await client.GetStringAsync("/"));
```

```text
gateway answer: one
gateway answer: two
gateway answer: one
gateway answer: two
```

The client talks only to the gateway and sees the answers alternate: requests go to the two servers in turn. Run the whole program with `dotnet run`. In production the same configuration is usually set in `appsettings.json` and connected via `LoadFromConfig`, and instance addresses are obtained from the platform (for example, from Kubernetes), as the [Services module](../../../kubernetes/modules/06-services/overview.en.md) shows.

## When to use

| Situation | What to choose |
|---|---|
| Load grows and the application is stateless | horizontal scaling behind a balancer |
| Fault tolerance is needed | at least two instances in different availability zones and a redundant balancer |
| Load is many times below one server's ceiling | vertical: simpler and cheaper until you hit the limit |
| The application keeps sessions in memory | first move state out (a shared store), then scale |
| The database is the limit | do not add application instances: the bottleneck is storage ([modules 04](../04-data-storage/basics.en.md), [06](../06-replication-and-partitioning/basics.en.md)) |

| Solution | Pros | Cons |
|---|---|---|
| Cloud load balancer (managed) | nothing to maintain, built-in fault tolerance | provider dependence, price |
| YARP / own gateway on .NET | flexible logic in C#, full control | you are responsible for reliability |
| nginx, HAProxy, Envoy | mature, fast, many features | a different stack and configuration |
| Kubernetes Service / Ingress | built into the platform | fewer features than a specialised gateway |
| DNS round robin | nothing to install | knows nothing about node health, cached by clients |

## Try it yourself

<details>
<summary>1. In the first experiment, change the order: request <code>Profile</code> twice after <code>Login</code>. What happens?</summary>

The first `Profile` lands on the second instance (`b: please log in`), the second one on the first instance again, where the session exists (`a: hello, anna`). The user is alternately "logged out" and "logged in": a typical symptom of a stateful service behind round robin.

</details>

<details>
<summary>2. What does <code>LeastConnections</code> choose if two nodes have the same minimal number of active requests?</summary>

`MinBy` returns the first of them in list order. Real systems often choose randomly on a tie, so as not to overload the "first" node.

</details>

<details>
<summary>3. What happens if one address instead of two is passed to the YARP cluster?</summary>

The gateway sends all requests to that single server: round robin over one node is just a proxy. There is no fault tolerance until a second instance is added.

</details>

## Beginner mistakes

- ❌ Keeping the session in memory with several instances → ✅ a shared store.
- ❌ One balancer without a spare → ✅ the balancer itself must be redundant, or it becomes a new single point of failure.
- ❌ Scaling the application when the database cannot cope → ✅ find the bottleneck first.
- ❌ Relying on request order across instances → ✅ order is not guaranteed once a client's requests are spread across nodes.
- ❌ Balancing gRPC and HTTP/2 at L4 → ✅ use L7, which sees individual requests.
- ❌ Assuming "just add servers" is enough → ✅ check that the instances do not share a resource that becomes the ceiling itself.

## Summary

- Vertical scaling is simpler but limited; horizontal gives headroom and fault tolerance but needs a stateless service.
- State is moved out of instances into a shared store, otherwise the next request on another instance will not find it.
- L4 distributes connections, L7 distributes requests; HTTP/2 and gRPC need L7.
- Round robin is simple, least connections is better when requests cost differently; YARP builds an L7 gateway on .NET from routes and clusters.
- The balancer itself must be redundant, and the bottleneck must be found before scaling.

**Next:** application instances can now be added, but they all go to one database, and it becomes the ceiling. How to take part of the reads off it is in [module 03 · Caching](../03-caching/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — consistent hashing, weighted algorithms, Amdahl's law
- Before: [01 · Design process](../01-design-process/basics.en.md)
- Next module: [03 · Caching](../03-caching/basics.en.md)
- Analogue: [Kubernetes: Services](../../../kubernetes/modules/06-services/overview.en.md)
- Library: [YARP](../../libraries/yarp/overview.en.md)

## Sources

- [YARP: load balancing](https://learn.microsoft.com/aspnet/core/fundamentals/servers/yarp/load-balancing)
- [YARP: overview](https://learn.microsoft.com/aspnet/core/fundamentals/servers/yarp/yarp-overview)
