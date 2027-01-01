---
title: "Exercises: 11 · Native AOT and trimming"
lang: en
track: dotnet-internals
kind: module
doc: exercises
slug: 11-native-aot-and-trimming
part: 3
tags: [dotnet, clr, native-aot, trimming, deployment, source-generators]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Exercises: 11 · Native AOT and trimming

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A discount from the settings

**Task:** replace `Type.GetType` and `Activator` so that there are no warnings and an unknown name gives a clear error.

<details>
<summary>Hint</summary>


A dictionary "name → how to create".


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
IDiscount discount = Discounts.Create("winter");
Console.WriteLine(discount.Apply(900));

static class Discounts
{
    private static readonly Dictionary<string, Func<IDiscount>> Known = new() { ["winter"] = () => new Winter(), ["summer"] = () => new Summer() };
    public static IDiscount Create(string name) =>
        Known.TryGetValue(name, out var create) ? create() : throw new ArgumentException($"unknown discount {name}");
}
interface IDiscount { int Apply(int price); }
class Winter : IDiscount { public int Apply(int price) => price - 100; }
class Summer : IDiscount { public int Apply(int price) => price - 50; }
```

```text
800
```

`() => new Winter()` is an explicit mention: the class and the constructor stay.


</details>

## 2. Sort out warnings

**Task:** what to do with each?

1. IL2026 in `JsonSerializer.Serialize(order)`.
2. IL3050 in `typeof(Repository<>).MakeGenericType(type)`.
3. IL2070 in your own `Describe(Type type)` that reads properties.
4. IL2104 "the assembly OldMapper produced warnings".

<details>
<summary>Hint</summary>


Fix, promise, warn, replace.


</details>

<details>
<summary>Solution</summary>

1. Fix: a `JsonSerializerContext` with `[JsonSerializable(typeof(Order))]`.
2. Remove reflection: register `Repository<Order>`, `Repository<Customer>` explicitly. If the types are only classes, the code is shared, but the analyzer gives no guarantee.
3. Promise: `[DynamicallyAccessedMembers(PublicProperties)]` on the parameter.
4. Replace the library or write the mapping by hand; suppressing is not allowed, the code is foreign and unchecked.

</details>

## 3. Choose a way of building

**Task:** choose for (1) a function called 50 times a day; (2) an order service with EF Core under a constant load; (3) a program for cash desks without .NET; (4) a cash desk application on WPF.

<details>
<summary>Hint</summary>


What matters more: the start, the speed in an hour, the size, compatibility?


</details>

<details>
<summary>Solution</summary>

1. Native AOT: almost every call is a cold start.
2. An ordinary build: the JIT with a profile, all diagnostics, EF Core without limits. ReadyToRun speeds up the start.
3. Native AOT or a trimmed single file; the second is simpler if there are warnings.
4. Self-contained without trimming: WPF does not support trimming.

</details>
