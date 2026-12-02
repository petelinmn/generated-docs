---
title: "Patterns and language idioms: advanced"
lang: en
track: software-design
kind: module
doc: advanced
slug: 13-patterns-and-language-idioms
part: 3
tags: [design-patterns,idioms,first-class-functions,closure,decorator,iterator,generator,pattern-matching,strategy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Patterns and language idioms: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md).

## Visitor and pattern matching

[Visitor](../06-behavioral-patterns-2/advanced.en.md) adds operations over a **closed** set of types without changing them. Pattern matching (a type `switch` in C#, `match` in Python) solves the same task in one place:
```csharp
// Visitor replaced by pattern matching over a closed set of types
public abstract record Shape;
public record Circle(double R) : Shape;
public record Rect(double W, double H) : Shape;

public static class Demo
{
    static double Area(Shape s) => s switch
    {
        Circle c => Math.Round(Math.PI * c.R * c.R, 2),
        Rect r => r.W * r.H,
        _ => throw new ArgumentException("unknown shape"),
    };

    public static void Run()
    {
        foreach (var s in new Shape[] { new Circle(1), new Rect(2, 3) })
            Console.WriteLine($"{s.GetType().Name}: {Area(s)}");
    }
}
```

```python
import math
from dataclasses import dataclass

# Visitor replaced by structural pattern matching
@dataclass
class Circle: r: float

@dataclass
class Rect:
    w: float
    h: float

def area(s):
    match s:
        case Circle(r=r): return round(math.pi * r * r, 2)
        case Rect(w=w, h=h): return w * h
        case _: raise ValueError("unknown shape")

for s in (Circle(1), Rect(2, 3)):
    print(f"{type(s).__name__}: {area(s)}")
```

```text
Circle: 3.14
Rect: 6
```

Python output:

```text
Circle: 3.14
Rect: 6
```

A new operation (perimeter) is another function with a `switch`, without changing the classes. The price: a new type requires fixing every `switch`. Visitor and matching are good when the types are stable and operations grow; polymorphism — when the types grow (the **expression problem**).

## The pattern-to-construct mapping

| Pattern | C# | Python |
|---|---|---|
| Strategy, Command | `Func<>`, `Action<>`, a lambda | a function, `lambda` |
| Decorator | a higher-order function | `@decorator`, `functools.wraps` |
| Iterator | `yield return`, `IEnumerable<T>` | `yield`, the iterator protocol |
| Observer | `event`, delegates | a list of handler functions |
| Visitor | a type `switch` | `match`/`case` |
| Template Method | a method with a delegate parameter | a function with a function parameter |
| Singleton | a DI container, `static` | a module |
| Factory | a static method, a factory delegate | a function, a class as a callable |
| Adapter | a wrapper or extension methods | an adapter function, `Protocol` |

A module in Python is a natural Singleton: its code runs once on first import. A classic Singleton is almost never needed in Python.

## When a class is better than a function

- **There is state and several operations** that together maintain an invariant.
- **An interface with several implementations is needed,** and the caller uses several methods.
- **Registration and a lifecycle are needed** (creation, releasing resources).
- **An explicit form is easier for the team:** a pattern by name is easier to discuss in review.

A closure with mutable state (a counter in `nonlocal` or a captured variable) is a reason to pause: it is a class that was not given a name.

## How to choose

| Task | Choice |
|---|---|
| One algorithm is substituted | a function |
| An algorithm has several methods | an interface or `Protocol` |
| Operations grow, types are stable | pattern matching |
| Types grow, operations are stable | polymorphism |
| A lazy sequence is needed | a generator |

## Best practices

- Name the pattern in a comment or a name even if the implementation is a function.
- Prefer a function until state appears.
- Keep metadata in decorators (`functools.wraps`).
- Do not mix styles: stick to the language's idioms.

## Common mistakes

- ❌ A Visitor with `Accept` in C# for a closed set of records → ✅ a `switch`.
- ❌ Capturing a mutable loop variable in a closure → ✅ copy the value explicitly.
- ❌ A Singleton class in Python → ✅ a module or passing the dependency.

## Related materials

- Before: [basic theory](basics.en.md), [06 · Behavioral patterns, part 2](../06-behavioral-patterns-2/advanced.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Pattern matching — C# reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns)
- [match statement — Python docs](https://docs.python.org/3/reference/compound_stmts.html#the-match-statement)
- [Expression problem (Wikipedia)](https://en.wikipedia.org/wiki/Expression_problem)
