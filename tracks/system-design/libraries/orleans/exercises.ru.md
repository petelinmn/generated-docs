---
title: "Упражнения: Orleans"
lang: ru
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

# Упражнения: Orleans

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Ограничитель на пользователя

**Задача:** разрешите каждому пользователю три вызова.

**Ожидаемый результат:** `True True True False`, затем `True` для другого.

<details><summary>Подсказка</summary>

Ключ grain — пользователь.

</details>

<details><summary>Решение</summary>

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

## 2. Идемпотентная команда

**Задача:** зачисление с одинаковым идентификатором применяется один раз.

**Ожидаемый результат:** `True False 100`.

<details><summary>Подсказка</summary>

Храните идентификаторы вместе с балансом.

</details>

<details><summary>Решение</summary>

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

**Задача:** соберите значения пяти grain'ов параллельно и сложите.

**Ожидаемый результат:** `15`.

<details><summary>Подсказка</summary>

`Task.WhenAll`.

</details>

<details><summary>Решение</summary>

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
