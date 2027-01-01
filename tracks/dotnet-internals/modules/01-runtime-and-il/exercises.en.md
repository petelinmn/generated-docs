---
title: "Exercises: 01 · The runtime and IL"
lang: en
track: dotnet-internals
kind: module
doc: exercises
slug: 01-runtime-and-il
part: 1
tags: [dotnet, clr, il, metadata, assemblies]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Exercises: 01 · The runtime and IL

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A stack on paper

**Task:** write the IL instructions for `price * count - discount` and the state of the stack after each of them.

<details>
<summary>Hint</summary>


Both factors are put first.


</details>

<details>
<summary>Solution</summary>

| Instruction | Stack |
|---|---|
| `ldarg.0` | price |
| `ldarg.1` | price, count |
| `mul` | p·c |
| `ldarg.2` | p·c, discount |
| `sub` | the result |
| `ret` | empty |

The depth of the stack is two, `.maxstack` is at least 2.

</details>

## 2. Reading fields by name

**Task:** write a method that for any type returns a dictionary "property name → a fast read". Reflection is allowed once, at creation.

<details>
<summary>Hint</summary>


`Expression.Property` and `Expression.Convert` to `object`.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:property PublishAot=false
using System.Linq.Expressions;
using System.Reflection;

var order = new Order { Number = 1001, City = "Omsk" };
foreach (var (name, get) in Readers<Order>())
    Console.WriteLine($"{name} = {get(order)}");

static Dictionary<string, Func<T, object?>> Readers<T>() => typeof(T).GetProperties().ToDictionary(p => p.Name, p =>
{
    var item = Expression.Parameter(typeof(T));
    return Expression.Lambda<Func<T, object?>>(Expression.Convert(Expression.Property(item, p), typeof(object)), item).Compile();
});

class Order { public int Number { get; init; } public string City { get; init; } = ""; }
```

```text
Number = 1001
City = Omsk
```

`Expression.Convert` for `Number` gives the instruction `box` in IL: the number is returned as `object`. Without it the expression does not compile.


</details>

## 3. An update of a library

**Task:** the shared library of the shop has `public const int FreeDeliveryFrom = 2000;`. The threshold was changed to 3000 and the new library was put on the servers, but the site counts the old way. Explain and suggest a fix.

<details>
<summary>Hint</summary>


Where is the number 2000 after the site is built?


</details>

<details>
<summary>Solution</summary>

The compiler put 2000 into the IL of the site; it does not ask the library for the number. For now rebuilding the site helps. For good: `public static int FreeDeliveryFrom => 3000;` or `static readonly`, and better a setting: the business and not a programmer changes the threshold.

</details>
