---
title: "Orleans: basics"
lang: en
track: system-design
kind: library
doc: basics
slug: orleans
part: 3
tags: [orleans, actor-model, virtual-actors, distributed-systems, concurrency]
versions: "Orleans 10.4.2, .NET 11"
status: draft
updated: 2026-12-08
---

# Orleans: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The package is `Microsoft.Orleans.Server`; the stream and reminder examples add `Microsoft.Orleans.Streaming` and `Microsoft.Orleans.Reminders`. A source generator processes grain code, so grains are declared right in the project.

## The helper code

`Demo.cs`:

```csharp
using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Orleans.Hosting;

public static class Demo
{
    public static async Task<IHost> Start(Action<ISiloBuilder>? configure = null)
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Logging.ClearProviders();
        builder.UseOrleans(silo =>
        {
            // Free ports instead of the default 11111 and 30000.
            silo.UseLocalhostClustering(FreePort(), FreePort());
            configure?.Invoke(silo);
        });
        var host = builder.Build();
        await host.StartAsync();
        return host;
    }

    public static IGrainFactory Grains(this IHost host) => host.Services.GetRequiredService<IGrainFactory>();

    private static int FreePort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }
}
```

Every `Program.cs` below assumes:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Orleans.Concurrency;
using Orleans.Configuration;
using Orleans.Runtime;
using Orleans.Streams;
using Orleans.Streams.Core;
```

## The first grain

```csharp
using var host = await Demo.Start();
var a = host.Grains().GetGrain<ICounter>("a");
Console.WriteLine(await a.Add());
Console.WriteLine(await host.Grains().GetGrain<ICounter>("a").Add()); // same grain
Console.WriteLine(await host.Grains().GetGrain<ICounter>("b").Add()); // another grain
Console.WriteLine(a.GetGrainId());
try { await a.Fail(); }
catch (InvalidOperationException e) { Console.WriteLine($"caller got: {e.Message}"); }
Console.WriteLine(await a.Add()); // the activation survived the exception
await host.StopAsync();

public interface ICounter : IGrainWithStringKey { Task<int> Add(); Task Fail(); }

public sealed class Counter : Grain, ICounter
{
    private int _value;
    public Task<int> Add() => Task.FromResult(++_value);
    public Task Fail() => throw new InvalidOperationException("boom");
}
```

```text
1
2
1
counter/a
caller got: boom
3
```

The interface fixes the key type: string, `long`, `Guid` or compound. `GetGrain` does not contact the cluster and always succeeds: activation happens on the first call. An exception thrown by a method reaches the caller, and the activation keeps its state — including a half-applied one.

## Serialization and copying

```csharp
using var host = await Demo.Start();
var box = host.Grains().GetGrain<IBox>(0);
var item = new Item { Name = "original" };
await box.Put(item);
item.Name = "changed by the caller";
Console.WriteLine((await box.Get()).Name);

try { host.Grains().GetGrain<IBroken>(0); }
catch (Exception e) { Console.WriteLine($"{e.GetType().Name}: {e.Message}"); }
await host.StopAsync();

[GenerateSerializer]
public sealed class Item { [Id(0)] public string Name { get; set; } = ""; }

public sealed class Plain { public int X { get; set; } } // no [GenerateSerializer]

public interface IBox : IGrainWithIntegerKey { Task Put(Item item); Task<Item> Get(); }
public interface IBroken : IGrainWithIntegerKey { Task Send(Plain value); }

public sealed class Box : Grain, IBox
{
    private Item _item = new();
    public Task Put(Item item) { _item = item; return Task.CompletedTask; }
    public Task<Item> Get() => Task.FromResult(_item);
}

public sealed class Broken : Grain, IBroken { public Task Send(Plain value) => Task.CompletedTask; }
```

```text
original
CodecNotFoundException: Could not find a copier for type Plain.
```

Even within one process, arguments and results are copied: the caller changing its object does not affect the grain. Mark your types with `[GenerateSerializer]` and members with `[Id(n)]`; never reuse a number when evolving a type. A type without a serializer in a signature fails as soon as you obtain the reference, not at the call. `[Immutable]` skips copying — then the promise not to mutate is yours.

## State and lifecycle

```csharp
using var host = await Demo.Start(silo => silo.AddMemoryGrainStorage("store"));
var cart = host.Grains().GetGrain<ICart>("user-1");
await cart.Add("book");
Console.WriteLine(await cart.Describe());
await cart.Deactivate();
await Task.Delay(500);
Console.WriteLine(await cart.Describe());
await host.StopAsync();

[GenerateSerializer]
public sealed class CartState { [Id(0)] public List<string> Items { get; set; } = []; }

public interface ICart : IGrainWithStringKey { Task Add(string item); Task<string> Describe(); Task Deactivate(); }

public sealed class Cart([PersistentState("cart", "store")] IPersistentState<CartState> state) : Grain, ICart
{
    private int _calls; // a plain field: lives only as long as the activation

    public override Task OnActivateAsync(CancellationToken token)
    {
        Console.WriteLine($"activate: items={state.State.Items.Count}, exists={state.RecordExists}");
        return Task.CompletedTask;
    }

    public override Task OnDeactivateAsync(DeactivationReason reason, CancellationToken token)
    {
        Console.WriteLine($"deactivate: {reason.ReasonCode}");
        return Task.CompletedTask;
    }

    public async Task Add(string item) { _calls++; state.State.Items.Add(item); await state.WriteStateAsync(); }
    public Task<string> Describe() => Task.FromResult($"items={string.Join(",", state.State.Items)} calls={_calls}");
    public Task Deactivate() { DeactivateOnIdle(); return Task.CompletedTask; }
}
```

```text
activate: items=0, exists=False
items=book calls=1
deactivate: ApplicationRequested
activate: items=1, exists=True
items=book calls=0
deactivate: ShuttingDown
```

`IPersistentState<T>` is loaded before `OnActivateAsync` and saved only by an explicit `WriteStateAsync`. After deactivation the written state came back, while the plain `_calls` field reset. In-memory storage suits development; production uses a database provider.

## Related materials

- [Advanced theory](advanced.en.md)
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
