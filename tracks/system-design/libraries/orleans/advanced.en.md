---
title: "Orleans: advanced"
lang: en
track: system-design
kind: library
doc: advanced
slug: orleans
part: 3
tags: [orleans, actor-model, virtual-actors, distributed-systems, concurrency]
versions: "Orleans 10.4.2, .NET 11"
status: draft
updated: 2026-12-08
---

# Orleans: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Concurrency is the main thing to understand before designing grains.

## One request at a time

```csharp
using var host = await Demo.Start();
var safe = host.Grains().GetGrain<ISafe>(1);
await Task.WhenAll(Enumerable.Range(0, 50).Select(_ => safe.Add()));
Console.WriteLine($"non-reentrant: {await safe.Get()}");

var racy = host.Grains().GetGrain<IRacy>(1);
await Task.WhenAll(Enumerable.Range(0, 50).Select(_ => racy.Add()));
Console.WriteLine($"reentrant lost updates: {await racy.Get() < 50}");
await host.StopAsync();

public interface ISafe : IGrainWithIntegerKey { Task Add(); Task<int> Get(); }
public interface IRacy : IGrainWithIntegerKey { Task Add(); Task<int> Get(); }

public sealed class Safe : Grain, ISafe
{
    private int _value;
    public async Task Add() { var v = _value; await Task.Delay(5); _value = v + 1; }
    public Task<int> Get() => Task.FromResult(_value);
}

[Reentrant]
public sealed class Racy : Grain, IRacy
{
    private int _value;
    public async Task Add() { var v = _value; await Task.Delay(5); _value = v + 1; }
    public Task<int> Get() => Task.FromResult(_value);
}
```

```text
non-reentrant: 50
reentrant lost updates: True
```

By default the next request does not start until the current one completes, awaits included: no locks needed. `[Reentrant]` allows interleaving at every `await`, and read-then-write loses updates. Narrower options are `[AlwaysInterleave]` on a method and `[ReadOnly]` for reading methods.

## Call deadlocks

```csharp
using var host = await Demo.Start(silo =>
    silo.Configure<SiloMessagingOptions>(o => o.ResponseTimeout = TimeSpan.FromSeconds(2)));

try { await host.Grains().GetGrain<IPing>("a").Start("b", allow: false); }
catch (TimeoutException) { Console.WriteLine("a -> b -> a: TimeoutException"); }

var result = await host.Grains().GetGrain<IPing>("c").Start("d", allow: true);
Console.WriteLine($"c -> d -> c with call chain reentrancy: {result}");
await host.StopAsync();

public interface IPing : IGrainWithStringKey
{
    Task<string> Start(string other, bool allow);
    Task<string> Forward(string back);
    Task<string> Name();
}

public sealed class Ping : Grain, IPing
{
    public async Task<string> Start(string other, bool allow)
    {
        using var scope = allow ? RequestContext.AllowCallChainReentrancy() : default;
        return await GrainFactory.GetGrain<IPing>(other).Forward(this.GetPrimaryKeyString());
    }

    public Task<string> Forward(string back) => GrainFactory.GetGrain<IPing>(back).Name();
    public Task<string> Name() => Task.FromResult(this.GetPrimaryKeyString());
}
```

```text
a -> b -> a: TimeoutException
c -> d -> c with call chain reentrancy: c
```

`a` waits for `b`, and `b` calls the busy `a`: nothing progresses until the timeout. The best fix is to have no call cycles; if you need one, allow reentrancy for your own call chain only with `RequestContext.AllowCallChainReentrancy()`.

## Timers and reminders

```csharp
using var host = await Demo.Start(silo => silo.UseInMemoryReminderService());
var clock = host.Grains().GetGrain<IClock>(0);
await clock.StartTimer();
await Task.Delay(700);
Console.WriteLine($"at least 3 ticks: {await clock.Ticks() >= 3}");
Console.WriteLine(await clock.TryReminder(TimeSpan.FromSeconds(5)));
Console.WriteLine(await clock.TryReminder(TimeSpan.FromMinutes(1)));
await host.StopAsync();

public interface IClock : IGrainWithIntegerKey
{
    Task StartTimer();
    Task<int> Ticks();
    Task<string> TryReminder(TimeSpan period);
}

public sealed class Clock : Grain, IClock, IRemindable
{
    private int _ticks;

    public Task StartTimer()
    {
        this.RegisterGrainTimer(_ => { _ticks++; return Task.CompletedTask; },
            TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(100));
        return Task.CompletedTask;
    }

    public Task<int> Ticks() => Task.FromResult(_ticks);

    public async Task<string> TryReminder(TimeSpan period)
    {
        try { await this.RegisterOrUpdateReminder("check", period, period); return $"registered {period}"; }
        catch (ArgumentException e) { return e.Message; }
    }

    public Task ReceiveReminder(string name, TickStatus status) => Task.CompletedTask;
}
```

```text
at least 3 ticks: True
Cannot register reminder check as requested period (00:00:05) is less than minimum allowed reminder period (00:01:00)
registered 00:01:00
```

| | Timer | Reminder |
|---|---|---|
| Lives in | the activation | a definition in storage |
| After deactivation | gone | reactivates the grain |
| Minimum period | not bounded like reminders | 1 minute |
| Prevents deactivation | no, unless `KeepAlive` is set | receiving a reminder counts as activity |

Reminder ticks missed while the cluster was down are not replayed.

## Streams

```csharp
using var host = await Demo.Start(silo => silo.AddMemoryStreams("mem").AddMemoryGrainStorage("PubSubStore"));
var client = host.Services.GetRequiredService<IClusterClient>();
var stream = client.GetStreamProvider("mem").GetStream<int>(StreamId.Create("orders", "shop-1"));
for (var i = 1; i <= 3; i++) await stream.OnNextAsync(i);

var consumer = client.GetGrain<IConsumer>("shop-1");
for (var i = 0; i < 100 && (await consumer.Received()).Count < 3; i++) await Task.Delay(100);
Console.WriteLine(string.Join(",", await consumer.Received()));
await host.StopAsync();

public interface IConsumer : IGrainWithStringKey { Task<List<int>> Received(); }

[ImplicitStreamSubscription("orders")]
public sealed class Consumer : Grain, IConsumer, IAsyncObserver<int>, IStreamSubscriptionObserver
{
    private readonly List<int> _items = [];

    public Task OnSubscribed(IStreamSubscriptionHandleFactory factory) => factory.Create<int>().ResumeAsync(this);
    public Task OnNextAsync(int item, StreamSequenceToken? token = null) { _items.Add(item); return Task.CompletedTask; }
    public Task OnErrorAsync(Exception ex) => Task.CompletedTask;
    public Task<List<int>> Received() => Task.FromResult(_items.ToList());
}
```

```text
1,2,3
```

An implicit subscription, `[ImplicitStreamSubscription]`, activates the grain whose key matches the stream's. Delivery guarantees and ordering depend on the provider; a memory stream does not survive a cluster stop.

## Stateless workers and filters

```csharp
using var host = await Demo.Start(silo => silo.AddIncomingGrainCallFilter(async context =>
{
    if (context.Grain is Slow) Console.WriteLine($"filter: {context.MethodName}");
    await context.Invoke();
}));

var worker = host.Grains().GetGrain<IWorker>(0);
var ids = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => worker.Work()));
Console.WriteLine($"activations for one key: {ids.Distinct().Count()}");

var slow = host.Grains().GetGrain<ISlow>(0);
var running = slow.Long();
await Task.Delay(100);
Console.WriteLine($"ping while busy: {await slow.Ping()}, long finished: {running.IsCompleted}");
await running;
await host.StopAsync();

public interface IWorker : IGrainWithIntegerKey { Task<Guid> Work(); }

[StatelessWorker(4)]
public sealed class Worker : Grain, IWorker
{
    private readonly Guid _id = Guid.NewGuid();
    public async Task<Guid> Work() { await Task.Delay(200); return _id; }
}

public interface ISlow : IGrainWithIntegerKey
{
    Task Long();
    [AlwaysInterleave] Task<string> Ping();
}

public sealed class Slow : Grain, ISlow
{
    public Task Long() => Task.Delay(1000);
    public Task<string> Ping() => Task.FromResult("pong");
}
```

```text
activations for one key: 4
filter: Long
filter: Ping
ping while busy: pong, long finished: False
```

`[StatelessWorker]` allows several activations per key — for stateless computation. A call filter is the analogue of middleware: logging, checks, tracing.

## Related materials

- [Expert theory](expert.en.md)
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
