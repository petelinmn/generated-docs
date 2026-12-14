---
title: "Orleans: базовая теория"
lang: ru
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

# Orleans: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Пакет — `Microsoft.Orleans.Server`; для примеров со стримами и напоминаниями добавляются `Microsoft.Orleans.Streaming` и `Microsoft.Orleans.Reminders`. Код grain обрабатывает генератор исходного кода, поэтому grain объявляются прямо в проекте.

## Вспомогательный код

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

В начале каждого `Program.cs` подразумеваются:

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

## Первый grain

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

Интерфейс задаёт тип ключа: строка, `long`, `Guid` или составной. `GetGrain` не обращается к кластеру и всегда успешен: активация происходит при первом вызове. Исключение метода доходит до вызывающего, а состояние активации сохраняется — в том числе наполовину изменённое.

## Сериализация и копирование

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

Даже внутри одного процесса аргумент и результат копируются: изменение объекта вызывающим не затрагивает grain. Свои типы помечают `[GenerateSerializer]`, а члены — `[Id(n)]`; номера нельзя переиспользовать при изменении типа. Тип без сериализатора в сигнатуре обнаруживается уже при получении ссылки, а не при вызове. Атрибут `[Immutable]` отменяет копирование — тогда обещание не менять объект на вас.

## Состояние и жизненный цикл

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

`IPersistentState<T>` читается перед `OnActivateAsync`, а записывается только явным `WriteStateAsync`. После деактивации записанное состояние вернулось, а обычное поле `_calls` обнулилось. Хранилище в памяти годится для разработки; для production подключают провайдер базы.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [06 · Репликация и партиционирование](../../modules/06-replication-and-partitioning/overview.ru.md)
- [08 · Сообщения и события](../../modules/08-messaging-and-events/overview.ru.md)
- [12 · Консенсус и координация](../../modules/12-consensus-and-coordination/overview.ru.md)
- [13 · Event sourcing и CQRS](../../modules/13-event-sourcing-and-cqrs/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [Конкурентность в C#](../../../csharp/modules/18-concurrency/overview.ru.md)
- [YARP](../../libraries/yarp/overview.ru.md)

## Источники

- [Orleans overview](https://learn.microsoft.com/en-us/dotnet/orleans/overview)
- [Request scheduling](https://learn.microsoft.com/en-us/dotnet/orleans/grains/request-scheduling)
- [Grain persistence](https://learn.microsoft.com/en-us/dotnet/orleans/grains/grain-persistence)
- [Timers and reminders](https://learn.microsoft.com/en-us/dotnet/orleans/grains/timers-and-reminders)
- [Grain placement](https://learn.microsoft.com/en-us/dotnet/orleans/grains/grain-placement)
- [Grain directory](https://learn.microsoft.com/en-us/dotnet/orleans/host/grain-directory)
- [Activation collection](https://learn.microsoft.com/en-us/dotnet/orleans/host/configuration-guide/activation-collection)
