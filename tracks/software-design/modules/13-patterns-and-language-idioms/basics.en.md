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
status: draft
updated: 2026-12-24
---

# Patterns and language idioms: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The patterns from the Gang of Four (GoF) book appeared for languages without first-class functions and therefore describe everything through classes and interfaces. In modern languages many of them reduce to a function, a closure or a generator. The module shows what strategy, decorator, iterator and command look like in an idiomatic form and when a class is still needed; the through scenario on discounts and repeated requests compares the classic and functional notations. It builds on the patterns from modules [04](../04-structural-patterns/basics.en.md), [05](../05-behavioral-patterns-1/basics.en.md) and [06](../06-behavioral-patterns-2/basics.en.md): here the same ideas are written shorter.

By the end of the module the reader can:

- replace a strategy class with a function or a dictionary of functions;
- write a decorator with parameters and keep the function name;
- replace an iterator class with a generator;
- name cases where a class remains better than a function.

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

## An analogy: a recipe and a recipe card

The idea "how to cook a soup" can be written in twenty pages with chapters and appendices or on one card. The essence is the same and the form depends on what the cook has at hand. A pattern is the essence; a class is only one form of the record.

```mermaid
flowchart LR
    P[pattern idea] --> C[class form: interface + classes]
    P --> F[function form: lambda, closure, generator]
    C --> U1[state or several methods]
    F --> U2[one stateless action]
```

## A scenario: discounts, retries and a countdown

`Discount` and `TenPercent` are a classic strategy and next to them a `lambda` and the dictionary `RULES` are the same with functions. `counted` and `retry` are decorators: the first counts calls and the second repeats on `ConnectionError`. `CountDown` and `countdown` are an iterator as a class and as a generator. `make_command` returns a command as a closure. The script `idioms.py` uses only the standard library (Python 3.13):

```python
import functools
from abc import ABC, abstractmethod

# Strategy: classic class vs a function.
class Discount(ABC):
    @abstractmethod
    def apply(self, price): ...
class TenPercent(Discount):
    def apply(self, price): return price * 0.9
def checkout(price, discount): return discount(price)
print("class:", checkout(100, TenPercent().apply))
print("lambda:", checkout(100, lambda p: p - 5))
RULES = {"ten": lambda p: p * 0.9, "flat": lambda p: p - 5}
print("by name:", checkout(100, RULES["flat"]))

# Decorator: a higher-order function with a closure.
def counted(fn):
    @functools.wraps(fn)
    def wrapper(*a, **k):
        wrapper.calls += 1
        return fn(*a, **k)
    wrapper.calls = 0
    return wrapper
def retry(times):
    def deco(fn):
        @functools.wraps(fn)
        def wrapper(*a, **k):
            for i in range(times):
                try: return fn(*a, **k)
                except ConnectionError:
                    if i == times - 1: raise
        return wrapper
    return deco
state = {"n": 0}
@retry(3)
@counted
def fetch():
    state["n"] += 1
    if state["n"] < 3: raise ConnectionError
    return "ok"
print("retry:", fetch(), "| name kept:", fetch.__name__)

# Iterator: a generator instead of a class with __next__.
class CountDown:
    def __init__(self, n): self.n = n
    def __iter__(self): return self
    def __next__(self):
        if self.n == 0: raise StopIteration
        self.n -= 1; return self.n + 1
def countdown(n):
    while n:
        yield n; n -= 1
print("class vs generator:", list(CountDown(3)), list(countdown(3)))
g = (x * x for x in range(10**9))                  # lazy: no billion-item list
print("lazy first three:", [next(g) for _ in range(3)])

# Command as a closure.
log = []
def make_command(msg): return lambda: log.append(msg)
for c in (make_command("a"), make_command("b")): c()
print("closures:", log)
```

```text
class: 90.0
lambda: 95
by name: 95
retry: ok | name kept: fetch
class vs generator: [3, 2, 1] [3, 2, 1]
lazy first three: [0, 1, 4]
closures: ['a', 'b']
```

### Walkthrough

- The strategy: three notations give the same kind of result — `checkout` accepts any callable. The class `TenPercent` would be needed if the discount had state or several related methods; for one formula it is extra boilerplate. The result `90.0` for the class and `95` for the function differs only by the formula.
- The decorator: `@retry(3)` over `@counted` repeats the call until it succeeds (`retry: ok`, two attempts failed on `ConnectionError`). Thanks to `functools.wraps` the function name was kept (`name kept: fetch`), otherwise a faceless `wrapper` would appear in logs and the debugger.
- The iterator: a class and a generator give the same result `[3, 2, 1]` but the generator is shorter and keeps its state itself. The generator expression `x * x for x in range(10**9)` does not create a billion items — three values were obtained lazily (`[0, 1, 4]`). A command as a closure: `make_command("a")` remembers the argument so `log` contains `['a', 'b']`.

## When to use what

| Pattern | Function form | When a class is needed |
|---|---|---|
| strategy | a function, a lambda, a dictionary | the algorithm has state or several methods |
| command | a closure | undo and history are needed |
| decorator | a higher-order function | state must be kept between calls |
| iterator | a generator | complex behavior, several ways of traversal |
| visitor | pattern matching | the set of operations is open for extension by third parties |

Comparison: in Java before lambdas and in C# before delegates classes were the only way; in Python, JavaScript and modern C# functions suffice. One need not mechanically turn every pattern into a function: if an object has state and several operations a class remains clear. See also [higher-order functions in Python](../../../python/modules/08-comprehensions-and-functional/basics.en.md).

## Try it yourself

1. Remove `@functools.wraps` from a decorator. What happens to `fetch.__name__`?
2. Build `fs = [lambda: i for i in range(3)]` and call each. What do you get?
3. When is `TenPercent` better than a lambda?

<details>
<summary>Answers</summary>

1. The name will be replaced by the name of the inner function (`w` or `wrapper`) and the docstring is lost; debugging and logs become less clear.
2. `[2, 2, 2]`: a closure keeps the variable and not its value at creation time and all lambdas see the last `i`. The fix is `lambda i=i: i` or `functools.partial`.
3. When the discount has state (for example a limit of applications), several related methods or the type must be checked via `isinstance`; a lambda expresses only one computation.

</details>

## Summary

- A pattern is an idea and a class is one form; in languages with first-class functions the forms are shorter.
- A strategy and a command reduce to a function or a closure, a decorator to a higher-order function and an iterator to a generator.
- Closures keep variables and not values: remember late binding.
- A class is needed when there is state or several related operations.

**Next:** techniques inside a program are described; how to design the web interface of a program by the rules of REST is in the module [REST architecture](../15-rest-architecture/basics.en.md) and how to write code that is easy to check is in the module [Designing for testability](../14-designing-for-testability/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [04 · Structural patterns](../04-structural-patterns/basics.en.md), [06 · Behavioral patterns, part 2](../06-behavioral-patterns-2/basics.en.md)
- In C#: [Delegates, events, lambdas](../../../csharp/modules/09-delegates-events-lambdas/basics.en.md)

## Sources

- [Lambda expressions — C# reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/lambda-expressions)
- [yield statement — C# reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/yield)
- [Generator expressions and yield — Python Glossary](https://docs.python.org/3/glossary.html#term-generator)
- [functools.wraps — Python docs](https://docs.python.org/3/library/functools.html#functools.wraps)
