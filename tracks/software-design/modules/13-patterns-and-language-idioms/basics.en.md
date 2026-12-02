---
title: "Patterns and language idioms: basics"
lang: en
track: software-design
kind: module
doc: basics
slug: 13-patterns-and-language-idioms
part: 3
tags: [design-patterns,idioms,first-class-functions,closure,decorator,iterator,generator,pattern-matching,strategy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Patterns and language idioms: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## How the code was verified

All fragments were run: C# — .NET 11 (C# 15), Python — 3.15; outputs are copied from the runs.

## A pattern and its form

A pattern answers "how to solve a recurring problem". GoF answered with classes and interfaces because there was nothing else. In a language with first-class functions the same solution is shorter.

| Pattern | Classic form | Idiomatic form |
|---|---|---|
| Strategy | an interface and a class per algorithm | a function or delegate |
| Command | a class with `Execute` | a function or closure |
| Decorator | a wrapper class | a higher-order function, `@decorator` |
| Iterator | a class with `MoveNext` | `yield` (a generator) |
| Visitor | `Accept` and `Visit` | pattern matching |

## Strategy as a function

A class with a single stateless method is a function. Pass it as a parameter or put it in a dictionary by name:
```csharp
// Classic Strategy: an interface and a class per algorithm
public interface IDiscount { decimal Apply(decimal price); }
public class TenPercent : IDiscount { public decimal Apply(decimal p) => p * 0.9m; }

// Idiomatic: a delegate is the strategy
public static class Demo
{
    static decimal Checkout(decimal price, Func<decimal, decimal> discount) => discount(price);

    public static void Run()
    {
        Console.WriteLine($"class: {Checkout(100m, new TenPercent().Apply)}");
        Console.WriteLine($"lambda: {Checkout(100m, p => p - 5m)}");
        var rules = new Dictionary<string, Func<decimal, decimal>>
        {
            ["ten"] = p => p * 0.9m,
            ["flat"] = p => p - 5m,
        };
        Console.WriteLine($"by name: {Checkout(100m, rules["flat"])}");
    }
}
```

```python
# Classic Strategy: a class per algorithm
class TenPercent:
    def apply(self, price): return price * 0.9

# Idiomatic: a function is the strategy
def checkout(price, discount): return discount(price)

print(f"class: {checkout(100, TenPercent().apply)}")
print(f"lambda: {checkout(100, lambda p: p - 5)}")
rules = {"ten": lambda p: p * 0.9, "flat": lambda p: p - 5}
print(f"by name: {checkout(100, rules['flat'])}")
```

```text
class: 90.0
lambda: 95
by name: 95
```

The `TenPercent` class and the lambda `p => p - 5` are interchangeable for `Checkout`. Choosing by name from a dictionary replaces a factory. This is [Strategy](../06-behavioral-patterns-2/basics.en.md) without a hierarchy. The Python output differs only in number type (`90.0` and `95`), because `*` with `0.9` gives a `float`.

## Decorator as a higher-order function

A wrapper around a function adds behavior without changing it. Python has the `@` syntax for this; in C# the wrapper is written as a function returning a function:
```csharp
// Decorator as a higher-order function: wrap any Func with timing-like logging
public static class Demo
{
    static Func<int, int> WithLog(Func<int, int> inner, List<string> log) => x =>
    {
        log.Add($"call({x})");
        var r = inner(x);
        log.Add($"result={r}");
        return r;
    };

    public static void Run()
    {
        var log = new List<string>();
        var square = WithLog(x => x * x, log);
        square(4);
        Console.WriteLine(string.Join(" | ", log));
    }
}
```

```python
import functools

# Decorator as a higher-order function: the language has syntax for it
def with_log(log):
    def deco(fn):
        @functools.wraps(fn)
        def wrapper(x):
            log.append(f"call({x})")
            r = fn(x)
            log.append(f"result={r}")
            return r
        return wrapper
    return deco

log = []

@with_log(log)
def square(x): return x * x

square(4)
print(" | ".join(log), "| name:", square.__name__)
```

```text
call(4) | result=16
```

Python output:

```text
call(4) | result=16 | name: square
```

`functools.wraps` keeps the name and docs of the original function (`square.__name__` stayed `square`). Without it `__name__` would be `wrapper`. This is [Decorator](../04-structural-patterns/basics.en.md) without a wrapper class.

## Iterator as a generator

A method with `yield return` (C#) or `yield` (Python) turns itself into an iterator that keeps state. Execution is **lazy**: the body does not start until iteration begins and stops when the consumer has had enough:
```csharp
// Iterator pattern: yield return writes the state machine for you
public static class Demo
{
    static IEnumerable<int> Evens(int limit)
    {
        for (var i = 0; i < limit; i++)
        {
            if (i % 2 == 0) { Console.WriteLine($"  producing {i}"); yield return i; }
        }
    }

    public static void Run()
    {
        var seq = Evens(6);                       // nothing runs yet: iteration is lazy
        Console.WriteLine("created");
        foreach (var x in seq.Take(2)) Console.WriteLine($"got {x}");
    }
}
```

```python
# Iterator pattern: a generator keeps its state between yields
def evens(limit):
    for i in range(limit):
        if i % 2 == 0:
            print(f"  producing {i}")
            yield i

seq = evens(6)                       # nothing runs yet: iteration is lazy
print("created")
for n, x in zip(range(2), seq):
    print(f"got {x}")
```

```text
created
  producing 0
got 0
  producing 2
got 2
```

The `created` line was printed before `producing 0`, and `producing 4` never appeared: the consumer took two elements. This is [Iterator](../06-behavioral-patterns-2/basics.en.md) without a class.

## Common beginner mistakes

- ❌ An interface and a class for every strategy in Python → ✅ a function.
- ❌ Forgetting `functools.wraps` in a decorator → ✅ use it to keep the name and docs.
- ❌ Expecting a generator to run on creation → ✅ remember laziness.
- ❌ Reusing an exhausted generator → ✅ create a new one.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [04 · Structural patterns](../04-structural-patterns/basics.en.md), [06 · Behavioral patterns, part 2](../06-behavioral-patterns-2/basics.en.md)
- In C#: [Delegates, events, lambdas](../../../csharp/modules/09-delegates-events-lambdas/basics.en.md)

## Sources

- [Lambda expressions — C# reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/lambda-expressions)
- [yield statement — C# reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/yield)
- [Generator expressions and yield — Python Glossary](https://docs.python.org/3/glossary.html#term-generator)
- [functools.wraps — Python docs](https://docs.python.org/3/library/functools.html#functools.wraps)
