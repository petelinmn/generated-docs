---
title: "Orleans: expert"
lang: en
track: system-design
kind: library
doc: expert
slug: orleans
part: 3
tags: [orleans, actor-model, virtual-actors, distributed-systems, concurrency]
versions: "Orleans 10.4.2, .NET 11"
status: draft
updated: 2026-12-25
---

# Orleans: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). The cluster, defaults and internals.

## A silo failure

Here a two-silo cluster is started with `TestCluster` from `Microsoft.Orleans.TestingHost`, and the silo hosting the grain is stopped:

```csharp
using Orleans.TestingHost;

var cluster = new TestClusterBuilder(2).Build();
await cluster.DeployAsync();
Console.WriteLine($"silos: {cluster.Silos.Count}");

var grain = cluster.GrainFactory.GetGrain<IHome>(7);
Console.WriteLine(await grain.Add());
Console.WriteLine(await grain.Add());

var before = await grain.Silo();
await cluster.StopSiloAsync(cluster.Silos.Single(s => s.SiloAddress.ToString() == before));
await cluster.WaitForLivenessToStabilizeAsync();

Console.WriteLine($"moved to another silo: {await grain.Silo() != before}");
Console.WriteLine(await grain.Add()); // the field is gone with the old silo
await cluster.StopAllSilosAsync();

public interface IHome : IGrainWithIntegerKey { Task<int> Add(); Task<string> Silo(); }

public sealed class Home(ILocalSiloDetails silo) : Grain, IHome
{
    private int _value;
    public Task<int> Add() => Task.FromResult(++_value);
    public Task<string> Silo() => Task.FromResult(silo.SiloAddress.ToString());
}
```

```text
silos: 2
1
2
moved to another silo: True
1
```

The grain reference kept working and the activation appeared on another silo. Field contents are gone — everything important must be written to storage. This shows a graceful stop; after a crash, calls may fail until the cluster declares the silo dead.

## Defaults

```csharp
using var host = await Demo.Start();
var messaging = host.Services.GetRequiredService<IOptions<SiloMessagingOptions>>().Value;
var collection = host.Services.GetRequiredService<IOptions<GrainCollectionOptions>>().Value;
Console.WriteLine($"ResponseTimeout: {messaging.ResponseTimeout}");
Console.WriteLine($"CollectionAge: {collection.CollectionAge}");
Console.WriteLine($"CollectionQuantum: {collection.CollectionQuantum}");
await host.StopAsync();
```

```text
ResponseTimeout: 00:00:30
CollectionAge: 00:15:00
CollectionQuantum: 00:01:00
```

| Setting | Meaning |
|---|---|
| `ResponseTimeout` | how long a caller waits; a timeout does not cancel the grain's work |
| `CollectionAge` | idle time before deactivation; timer ticks do not count as activity |
| `CollectionQuantum` | how often idle activations are looked for |

## The grain scheduler

```csharp
using var host = await Demo.Start();
Console.WriteLine(await host.Grains().GetGrain<IWhere>(0).Check());
await host.StopAsync();

public interface IWhere : IGrainWithIntegerKey { Task<string> Check(); }

public sealed class Where : Grain, IWhere
{
    public async Task<string> Check()
    {
        var grainScheduler = TaskScheduler.Current;
        await Task.Delay(10);
        var plain = TaskScheduler.Current == grainScheduler;
        await Task.Delay(10).ConfigureAwait(false);
        var configured = TaskScheduler.Current == grainScheduler;
        return $"on the grain scheduler: after await {plain}, after ConfigureAwait(false) {configured}";
    }
}
```

```text
Program.cs: warning ORLEANS0014: ConfigureAwait in grain code must not use 'false' and must include ConfigureAwaitOptions.ContinueOnCapturedContext (https://aka.ms/orleans/diagnostics#orleans0014)
on the grain scheduler: after await True, after ConfigureAwait(false) False
```

Single-threadedness comes from the activation's own `TaskScheduler`. `ConfigureAwait(false)` moves the continuation to the thread pool and the guarantee is lost — the analyzer warns about it. Blocking `.Result` and `Wait()` occupy silo threads and are equally unacceptable.

## Placement and the grain directory

| Strategy | Activates on |
|---|---|
| resource-optimized (default since Orleans 9.2) | a silo chosen by load |
| `[RandomPlacement]` | a random silo |
| `[PreferLocalPlacement]` | near the caller when possible |
| `[HashBasedPlacement]` | by identity hash |
| `[ActivationCountBasedPlacement]` | where there are fewer activations |

The grain directory remembers where an activation lives. The default directory is eventually consistent and allows duplicate activations while the cluster is unstable. So "exactly one instance" is not a guarantee: a conflicting state write is caught by the ETag (`InconsistentStateException`). A strongly consistent directory is enabled by `AddDistributedGrainDirectory()` and is documented as preview.

## Design pitfalls

- A single "global" grain becomes a bottleneck: every request queues through it.
- Overly fine grains cost many network calls per operation.
- A timeout does not tell whether the operation happened: make commands idempotent.
- A query across many grains (search, reports) belongs in a database or a projection, not in a walk over actors.
- A multi-step change across grains is not atomic without Orleans transactions or a saga.
- `UseLocalhostClustering` is for development only; a real cluster needs a shared membership provider.

> ⚠️ Check: External membership, storage, reminder and stream providers, transactions, observers, interface versioning, a separate client process and a silo crash were not exercised. Placement, directory and ETag facts come from the documentation.

## Interview questions

<details><summary>1. When is a grain activated?</summary>

On the first call, not at `GetGrain`.

→ [basics](basics.en.md#the-first-grain)

</details>

<details><summary>2. Why `[Id(n)]`?</summary>

A stable member number for serialization and type evolution.

→ [basics](basics.en.md#serialization-and-copying)

</details>

<details><summary>3. What survives deactivation?</summary>

Only what was written to storage.

→ [basics](basics.en.md#state-and-lifecycle)

</details>

<details><summary>4. Is `lock` needed in a normal grain?</summary>

No: requests run one at a time.

→ [advanced](advanced.en.md#one-request-at-a-time)

</details>

<details><summary>5. Why does `a → b → a` hang?</summary>

`a` is busy waiting for `b`.

→ [advanced](advanced.en.md#call-deadlocks)

</details>

<details><summary>6. How does a reminder differ from a timer?</summary>

It is durable and reactivates the grain.

→ [advanced](advanced.en.md#timers-and-reminders)

</details>

<details><summary>7. Is a single activation guaranteed?</summary>

No, duplicates are possible during instability.

→ [expert](expert.en.md#placement-and-the-grain-directory)

</details>

<details><summary>8. Why is one global grain bad?</summary>

It processes everything sequentially.

→ [expert](expert.en.md#design-pitfalls)

</details>

<details><summary>9. What happens to an activation when a method throws?</summary>

It stays, including the changed state.

→ [basics](basics.en.md#the-first-grain)

</details>

<details><summary>10. What does `[StatelessWorker]` do?</summary>

Allows several activations per key.

→ [advanced](advanced.en.md#stateless-workers-and-filters)

</details>

<details><summary>11. Does a call timeout cancel the grain's work?</summary>

No.

→ [expert](expert.en.md#defaults)

</details>

<details><summary>12. Why no `.Result` in a grain?</summary>

It blocks a silo thread.

→ [expert](expert.en.md#the-grain-scheduler)

</details>


## Code review checklist

- [ ] A grain makes no blocking calls (`.Result`, `.Wait()`, `Thread.Sleep`).
- [ ] There are no call cycles between grains that lead to deadlock.
- [ ] State is written explicitly and a write failure is handled.
- [ ] Actions that must survive deactivation use a reminder, not a timer.
- [ ] Repeating a call after a timeout is safe.
- [ ] No single grain carries the whole load.

## Related materials

- [Quiz](quiz.en.md)
- [06 · Replication and partitioning](../../modules/06-replication-and-partitioning/overview.en.md)
- [08 · Messaging and events](../../modules/08-messaging-and-events/overview.en.md)
- [12 · Consensus and coordination](../../modules/12-consensus-and-coordination/overview.en.md)
- [13 · Event sourcing and CQRS](../../modules/13-event-sourcing-and-cqrs/overview.en.md)
- [C# async/await](../../../csharp/modules/10-async-await/overview.en.md)
- [C# concurrency](../../../csharp/modules/18-concurrency/overview.en.md)
- [YARP](../../libraries/yarp/overview.en.md)

## Sources

- [Orleans overview](https://learn.microsoft.com/en-us/dotnet/orleans/overview)
- [Request scheduling](https://learn.microsoft.com/en-us/dotnet/orleans/grains/request-scheduling)
- [Grain persistence](https://learn.microsoft.com/en-us/dotnet/orleans/grains/grain-persistence)
- [Timers and reminders](https://learn.microsoft.com/en-us/dotnet/orleans/grains/timers-and-reminders)
- [Grain placement](https://learn.microsoft.com/en-us/dotnet/orleans/grains/grain-placement)
- [Grain directory](https://learn.microsoft.com/en-us/dotnet/orleans/host/grain-directory)
- [Activation collection](https://learn.microsoft.com/en-us/dotnet/orleans/host/configuration-guide/activation-collection)
