---
title: "Architecture styles: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 11-architecture-styles
part: 2
tags: [architecture-styles, monolith, modular-monolith, microservices, serverless, fitness-function]
versions: ".NET 11, C# 15 (code checked by running on the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Architecture styles: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [10 · Distributed transactions](../10-distributed-transactions/basics.en.md), experience building a web application · **Time:** ~2 h

## What this module is about

The previous modules showed the price of boundaries between services: the network fails, transactions break into sagas, events get duplicated ([module 10](../10-distributed-transactions/basics.en.md)). So before cutting a system apart one must understand whether it is needed at all. An **architecture style** is a general scheme of splitting a system into parts and of how they communicate. Badly drawn boundaries are expensive to change, and the style determines what each next change will cost and what can break independently of the rest.

The module answers these questions:

1. **Which styles exist** and what each suits.
2. **How a monolith differs from microservices** and why there is a "golden mean" between them: the modular monolith.
3. **What it costs to turn a method call into a network call** and how to keep module boundaries from blurring.

After the module you will be able to choose a style for a team size and requirements, organise code into modules with clear contracts and check the boundaries with a test. The next step is [consensus and coordination](../12-consensus-and-coordination/basics.en.md): how cluster nodes agree when parts of the system are distributed after all.

## Styles

An analogy: the layout of a shop. One supermarket with all departments under one roof (a monolith) is easier to run while it is small. A mall of independent shops (microservices) gives each its own life but needs shared infrastructure, security and rules. A supermarket with clear departments and counters between them (a modular monolith) is a compromise.

| Style | Essence | When it fits |
|---|---|---|
| N-tier | layers (interface, logic, data), each calls only the lower ones | a typical business application |
| Web-Queue-Worker | a web part, a queue and a background worker | an application with long tasks |
| Monolith | one application, one deployment | a small team, unclear boundaries |
| Modular monolith | one process with strict modules and contracts | a growing product, one or several teams |
| Microservices | small autonomous services with their own data | many teams, different load and speed of change |
| Event-driven | publishers and consumers through a broker ([module 08](../08-messaging-and-events/basics.en.md)) | loose coupling, many subscribers |
| Serverless | functions managed by the platform | irregular load, short tasks |

The Azure Architecture Center also describes big data and big compute styles separately. Styles are combined: microservices often communicate by events, and each has its own N-tier inside.

```mermaid
flowchart TD
    Q{How many teams and how often does it change?}
    Q -->|one small| M[Monolith or modular monolith]
    Q -->|several, boundaries are clear| MM[Modular monolith]
    Q -->|many, independent releases| MS[Microservices]
    MM -.->|when boundaries are confirmed| MS
```

## Monolith and microservices

A **monolith** is an application deployed as a whole. **Microservices** are a set of small services, each with its own database and its own deployment.

| | Monolith | Microservices |
|---|---|---|
| Deployment | one | per service |
| Calls between parts | in memory (nanoseconds) | over the network (milliseconds, failures) |
| Transactions | local | saga, outbox ([module 10](../10-distributed-transactions/basics.en.md)) |
| Operations | simpler | need automation and observability ([module 14](../14-observability-and-slo/basics.en.md)) |
| Team independence | low | high |
| Scaling | as a whole | of separate parts |
| Debugging difficulty | lower | higher: a request trace passes through many services |

Microservices solve an organisational problem: when dozens of teams get in each other's way in one code base and release. If the team is one and small, most of their benefits are unavailable while the costs remain. The most frequent mistake is a **distributed monolith**: services are spread over the network but released only together and share one database; you get the costs of both styles.

## Preparation

A .NET SDK is required (the track's code targets .NET 11, the examples were checked on .NET 10). Create a console project:

```bash
dotnet new console -o architecture
cd architecture
```

Place the files `Ex01_ModularMonolith.cs`, `Ex02_BoundaryRules.cs` and `Ex03_NetworkCost.cs` from the sections below next to `Program.cs`; the finished versions are in [code/Examples/](code/Examples/), the tests in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts. More about the structure of code inside one application is in [Application architecture in C#](../../../csharp/modules/21-architecture/overview.en.md).

## The modular monolith

A **modular monolith** is one process in which code is divided into modules: each owns its data, and they communicate through **contracts** (interfaces and events) without looking into each other's classes. If the boundaries are kept, a module can later be extracted into a separate service without rewriting the others.

The file `Ex01_ModularMonolith.cs` contains three modules in separate namespaces: `Contracts` (events and the bus), `Orders` and `Billing`:

```csharp
// Example: a modular monolith: modules talk through contracts, not through each other's internals.
// Module: system-design/11-architecture-styles (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Modular"
namespace Architecture.Examples.Contracts
{
    public sealed record OrderPlaced(int OrderId, decimal Total);

    public sealed class EventBus
    {
        private readonly Dictionary<Type, List<Action<object>>> _handlers = [];

        public void Subscribe<T>(Action<T> handler)
        {
            if (!_handlers.TryGetValue(typeof(T), out var list)) _handlers[typeof(T)] = list = [];
            list.Add(e => handler((T)e));
        }

        // Synchronous and in process: a failing handler fails the publisher.
        public void Publish<T>(T e) where T : notnull
        {
            foreach (var handler in _handlers.GetValueOrDefault(typeof(T), [])) handler(e);
        }
    }
}

namespace Architecture.Examples.Orders
{
    using Architecture.Examples.Contracts;

    public sealed class OrderService(EventBus bus)
    {
        private int _lastId;

        public int Place(decimal total)
        {
            int id = ++_lastId;
            bus.Publish(new OrderPlaced(id, total));
            return id;
        }
    }
}

namespace Architecture.Examples.Billing
{
    using Architecture.Examples.Contracts;

    public sealed class InvoiceService
    {
        public Dictionary<int, decimal> Invoices { get; } = [];

        public InvoiceService(EventBus bus) =>
            bus.Subscribe<OrderPlaced>(e => Invoices[e.OrderId] = e.Total);
    }
}
```

`OrderService` knows nothing about billing: it publishes the `OrderPlaced` event. `InvoiceService` subscribes to the event and creates an invoice. Both depend only on `Contracts`. The bus in the example is synchronous and in-process: a failing handler fails the publisher, and in a distributed system a message broker would replace it. The start of `Program.cs`:

```csharp
using Architecture.Examples;
using Architecture.Examples.Billing;
using Architecture.Examples.Contracts;
using Architecture.Examples.Orders;

// 1. A modular monolith: orders and billing talk only through the event contract.
var bus = new EventBus();
var invoices = new InvoiceService(bus);
var orders = new OrderService(bus);
int id = orders.Place(120m);
Console.WriteLine($"order {id} placed, invoices: {string.Join(", ", invoices.Invoices.Select(i => $"{i.Key}={i.Value}"))}");
```

```text
order 1 placed, invoices: 1=120
```

An order was created and an invoice issued in another module that orders knows nothing about: a notifications module, for example, can be added by subscribing it to `OrderPlaced` without changing `OrderService`.

## Checking boundaries with a test

Module boundaries blur over time: someone calls a class of the neighbouring module directly for convenience. To keep this from accumulating, the rule is turned into an automatic check, a **fitness function** of the architecture. The file `Ex02_BoundaryRules.cs` looks at type signatures (fields, constructor and method parameters, return values) and finds violations: a type of one module uses a type of a forbidden one.

```csharp
// Example: a fitness function: module boundaries checked by a test.
// Module: system-design/11-architecture-styles (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Boundary"
using System.Reflection;

namespace Architecture.Examples;

public static class BoundaryRules
{
    private const BindingFlags All =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    // Looks at signatures only (fields, constructor and method parameters, return types).
    // A type used only inside a method body is not found: use an IL-based tool for that.
    public static IEnumerable<string> Violations(Assembly assembly, string module, string forbidden) =>
        from type in assembly.GetTypes()
        where type.Namespace == module
        from used in SignatureTypes(type)
        where used.Namespace == forbidden
        select $"{type.Name} -> {used.Name}";

    private static IEnumerable<Type> SignatureTypes(Type type) =>
        type.GetFields(All).Select(f => f.FieldType)
            .Concat(type.GetConstructors(All).SelectMany(c => c.GetParameters()).Select(p => p.ParameterType))
            .Concat(type.GetMethods(All).SelectMany(m => m.GetParameters().Select(p => p.ParameterType).Append(m.ReturnType)))
            .Distinct();
}
```

The continuation of `Program.cs`:

```csharp
// 2. A fitness function: do the modules reference each other's types?
var assembly = typeof(OrderService).Assembly;
Console.WriteLine("Orders -> Billing violations: " + BoundaryRules.Violations(assembly, "Architecture.Examples.Orders", "Architecture.Examples.Billing").Count());
Console.WriteLine("Billing -> Orders violations: " + BoundaryRules.Violations(assembly, "Architecture.Examples.Billing", "Architecture.Examples.Orders").Count());
Console.WriteLine("Orders -> Contracts (allowed): " + string.Join(", ", BoundaryRules.Violations(assembly, "Architecture.Examples.Orders", "Architecture.Examples.Contracts")));
```

```text
Orders -> Billing violations: 0
Billing -> Orders violations: 0
Orders -> Contracts (allowed): OrderService -> EventBus
```

Walk-through: the modules `Orders` and `Billing` do not reference each other (0 violations both ways), while the dependency on `Contracts` is allowed and the rule finds it (`OrderService -> EventBus`): so the check really works rather than staying silent. The check looks only at signatures; a type used solely inside a method body it will not see: IL analysis tools exist for that. In a repository such checks run as a test, and a violation breaks the build.

## The cost of a network call

Turning a method call into a network call costs latency and availability. The file `Ex03_NetworkCost.cs`:

```csharp
// Example: what turning method calls into network calls costs.
// Module: system-design/11-architecture-styles (expert)
// Tests: dotnet test --filter "FullyQualifiedName~NetworkCost"
namespace Architecture.Examples;

public static class NetworkCost
{
    // Sequential calls: latencies add up and availabilities multiply.
    public static (TimeSpan Latency, double Availability) Chain(int hops, TimeSpan perHop, double hopAvailability) =>
        (perHop * hops, Math.Pow(hopAvailability, hops));
}
```

The end of `Program.cs`:

```csharp
// 3. What a network hop costs: latency adds up, availability multiplies.
foreach (int hops in new[] { 1, 5, 10 })
{
    var (latency, availability) = NetworkCost.Chain(hops, TimeSpan.FromMilliseconds(20), 0.999);
    Console.WriteLine($"{hops,2} hops: {latency.TotalMilliseconds} ms, availability {availability:P2}");
}
```

```text
 1 hops: 20 ms, availability 99.90%
 5 hops: 100 ms, availability 99.50%
10 hops: 200 ms, availability 99.00%
```

Walk-through: a chain of ten sequential calls of 20 ms and 99.9% each gives 200 ms and 99.00% ([module 01](../01-design-process/basics.en.md)): every link adds latency and "eats" availability. In a monolith the same ten calls are method calls taking microseconds that do not fail over a network. So a service boundary is drawn when the benefit (independent releases, scaling) outweighs this cost.

## When to use

| Situation | What to choose |
|---|---|
| A new product, one small team, unclear boundaries | a monolith or modular monolith |
| The product grows, several teams, boundaries are settled | a modular monolith, then extract modules as needed |
| Many teams, independent releases, different load on parts | microservices |
| Irregular workload, short tasks | serverless |
| Loose coupling and many subscribers are needed | event-driven architecture |
| The team is only learning and there is no automation | not microservices |

| Criterion | Monolith | Modular monolith | Microservices |
|---|---|---|---|
| Simplicity at the start | high | high | low |
| Boundaries and contracts | blurred | explicit | explicit, over the network |
| Independent deployment | no | no | yes |
| Transactions | local | local | distributed |
| The path to microservices | hard | natural | — |

For architecture inside one application see [Application architecture in C#](../../../csharp/modules/21-architecture/overview.en.md); [Kubernetes](../../../kubernetes/overview.en.md) is often chosen as the platform for microservices.

## Try it yourself

<details>
<summary>1. Add a <code>Notifications</code> module that subscribes to <code>OrderPlaced</code>. Will <code>OrderService</code> have to change?</summary>

No. The new module depends only on `Contracts` and subscribes to the event; `OrderService` does not know about it. This is the loose coupling through a contract.

</details>

<details>
<summary>2. What will the boundary check show if <code>OrderService</code> gets a constructor parameter of type <code>InvoiceService</code>?</summary>

`Orders -> Billing violations` becomes 1 (`OrderService -> InvoiceService`): a constructor parameter is part of the signature. The violation fails the test, and the dependency will not pass unnoticed.

</details>

<details>
<summary>3. Why does "let us split the monolith into services" not solve the problem of tangled code?</summary>

Tangled dependencies do not disappear, they turn into network calls: latencies and partial failures are added to the bad boundaries. Boundaries are first put in order inside the monolith (modules, contracts), and only then extracted.

</details>

## Beginner mistakes

- ❌ A distributed monolith: services are released only together → ✅ independent contracts and data.
- ❌ One database shared by all services → ✅ each service has its own data, access through a contract.
- ❌ Modules that know each other's internals → ✅ interaction only through contracts, checked by a test.
- ❌ Choosing a style by fashion → ✅ by team sizes and requirements.
- ❌ Cutting into microservices before boundaries are clear → ✅ start with a modular monolith.
- ❌ Not counting the cost of network calls → ✅ add latencies and multiply availabilities.

## Summary

- An architecture style sets the boundaries of parts and how they communicate; bad boundaries are expensive to change.
- A monolith is simple to operate; microservices solve an organisational task (many teams) and pay for it with the network, sagas and complex operations.
- A modular monolith is one process with strict modules that communicate through contracts; a good start and a path to microservices.
- Module boundaries are maintained by an automatic check (a fitness function), not by agreement.
- Every network call adds latency and lowers availability; a service boundary is drawn when the gain exceeds this cost.

**Next:** in a distributed architecture nodes have to agree: who is the leader, who holds a lock, in what order events occurred. How this is done is in [module 12 · Consensus and coordination](../12-consensus-and-coordination/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — boundaries, fitness functions, migration, ADR
- Before: [10 · Distributed transactions](../10-distributed-transactions/basics.en.md)
- Next module: [12 · Consensus and coordination](../12-consensus-and-coordination/basics.en.md)
- Analogue: [Application architecture in C#](../../../csharp/modules/21-architecture/overview.en.md)

## Sources

- [Azure: architecture styles](https://learn.microsoft.com/azure/architecture/guide/architecture-styles/)
