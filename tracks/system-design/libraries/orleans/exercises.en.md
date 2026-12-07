---
title: "Exercises: Orleans"
lang: en
track: system-design
kind: library
doc: exercises
slug: orleans
part: 3
tags: [orleans, actor-model, virtual-actors, distributed-systems, concurrency]
versions: "Orleans 10.4.2, .NET 11"
status: draft
updated: 2026-12-07
---

# Exercises: Orleans

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A per-user limiter

**Task:** allow each user three calls.

**Expected result:** `True True True False`, then `True` for another user.

<details><summary>Hint</summary>

The grain key is the user.

</details>

<details><summary>Solution</summary>

```csharp
using var host = await Demo.Start();
var alice = host.Grains().GetGrain<ILimiter>("alice");
var results = new List<bool>();
for (var i = 0; i < 4; i++) results.Add(await alice.TryAcquire());
Console.WriteLine(string.Join(" ", results));
Console.WriteLine(await host.Grains().GetGrain<ILimiter>("bob").TryAcquire());
await host.StopAsync();

public interface ILimiter : IGrainWithStringKey { Task<bool> TryAcquire(); }

public sealed class Limiter : Grain, ILimiter
{
    private int _used;
    public Task<bool> TryAcquire()
    {
        if (_used == 3) return Task.FromResult(false);
        _used++;
        return Task.FromResult(true);
    }
}
```

```text
True True True False
True
```

</details>

## 2. An idempotent command

**Task:** a deposit with the same id applies once.

**Expected result:** `True False 100`.

<details><summary>Hint</summary>

Store ids together with the balance.

</details>

<details><summary>Solution</summary>

```csharp
using var host = await Demo.Start(silo => silo.AddMemoryGrainStorage("store"));
var account = host.Grains().GetGrain<IAccount>("42");
var first = await account.Deposit("op-1", 100);
var second = await account.Deposit("op-1", 100);
Console.WriteLine($"{first} {second} {await account.Balance()}");
await host.StopAsync();

[GenerateSerializer]
public sealed class AccountState
{
    [Id(0)] public decimal Balance { get; set; }
    [Id(1)] public HashSet<string> Applied { get; set; } = [];
}

public interface IAccount : IGrainWithStringKey { Task<bool> Deposit(string operationId, decimal amount); Task<decimal> Balance(); }

public sealed class Account([PersistentState("account", "store")] IPersistentState<AccountState> state) : Grain, IAccount
{
    public async Task<bool> Deposit(string operationId, decimal amount)
    {
        if (!state.State.Applied.Add(operationId)) return false;
        state.State.Balance += amount;
        await state.WriteStateAsync();
        return true;
    }

    public Task<decimal> Balance() => Task.FromResult(state.State.Balance);
}
```

```text
True False 100
```

</details>

## 3. Fan-out

**Task:** collect values from five grains in parallel and sum them.

**Expected result:** `15`.

<details><summary>Hint</summary>

`Task.WhenAll`.

</details>

<details><summary>Solution</summary>

```csharp
using var host = await Demo.Start();
var cells = Enumerable.Range(1, 5).Select(i => host.Grains().GetGrain<ICell>(i)).ToArray();
var values = await Task.WhenAll(cells.Select(cell => cell.Value()));
Console.WriteLine(values.Sum());
await host.StopAsync();

public interface ICell : IGrainWithIntegerKey { Task<long> Value(); }

public sealed class Cell : Grain, ICell
{
    public Task<long> Value() => Task.FromResult(this.GetPrimaryKeyLong());
}
```

```text
15
```

</details>
