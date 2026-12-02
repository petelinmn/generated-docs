---
title: "Structural patterns: expert"
lang: en
track: software-design
kind: module
doc: expert
slug: 04-structural-patterns
part: 1
tags: [gof,structural-patterns,adapter,bridge,composite,decorator,facade,flyweight,proxy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Structural patterns: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory. The GoF catalogue has seven structural patterns.

## Reference

### Patterns of the group

| Pattern | Purpose | Participants | When |
|---|---|---|---|
| **Adapter** | bring an interface to the expected one | `Target`, `Adaptee`, `Adapter` | integrating foreign code |
| **Bridge** | separate an abstraction from its implementation | `Abstraction`, `Implementor` | two axes of change |
| **Composite** | one interface for a leaf and a composite | `Component`, `Leaf`, `Composite` | part–whole trees |
| **Decorator** | add behaviour dynamically | `Component`, `Decorator` | combinable behaviour |
| **Facade** | simplify access to a subsystem | `Facade`, subsystem classes | a module boundary |
| **Flyweight** | share small objects | `Flyweight`, `FlyweightFactory` | a very large number of objects |
| **Proxy** | control access to an object | `Subject`, `RealSubject`, `Proxy` | laziness, cache, permissions, a remote call |

### Similarities and differences

| Pair | What they share | What differs |
|---|---|---|
| Adapter and Decorator | both wrap an object | an adapter changes the interface, a decorator keeps it |
| Decorator and Proxy | the same interface, a wrapper | a decorator adds behaviour, a proxy controls access |
| Adapter and Bridge | both separate the client from an implementation | an adapter is applied after the fact, a bridge is designed in advance |
| Decorator and Composite | recursive composition | a decorator wraps one object, a composite contains many |
| Facade and Adapter | both simplify use | a facade simplifies a subsystem, an adapter reconciles an interface |

### Idioms: C# and Python

| Pattern | C# | Python |
|---|---|---|
| Adapter | a class implementing the target interface | a wrapper class, `functools.partial` for functions |
| Bridge | the implementation interface is injected into the constructor | an implementation object is passed to `__init__` |
| Composite | an interface with a recursive `Size` | a shared method on leaf and composite, `dataclass` |
| Decorator | a wrapper class, `Stream` chains | a wrapper class and the `@decorator` syntax for functions |
| Facade | a service class | a facade module (`__init__.py` re-exports the API) |
| Flyweight | `record` and a dictionary cache, `string.Intern` | a `frozen` `dataclass`, `sys.intern`, `__slots__` |
| Proxy | a class, `DispatchProxy` | a class, `__getattr__`, `functools.lru_cache` |

## Internals

- **Decorator and Proxy are built the same way:** a class holds a reference to an object with the same interface and calls its method. The difference is intent, not code.
- **A decorator chain is nested calls:** at depth N the stack has N frames; the "outer–inner" order defines who acts before and after.
- **Flyweight is a pool of immutable objects looked up by key** (a dictionary; verified in the example: 10,000 trees — 2 shared types).
- **`DispatchProxy` creates a type at run time** and routes all interface methods into `Invoke` (verified).
- **In Python `__getattr__` is called only when the normal attribute lookup did not find the name** — so special methods (`__len__`, `__iter__`) are not intercepted through it (verified below).

## Gotchas

### 1. The order of decorators changes the result

A 10% discount and a fee of 5 on a price of 100: "discount, then fee" gives 95.00, "fee, then discount" gives 94.50 (verified, see the [advanced theory](advanced.en.md)).

### 2. A shared mutable Flyweight

If the shared object is mutable, "repainting" one tree repaints them all:
```csharp
public class TreeType(string name, string color)             // BUG: mutable shared state
{
    public string Name { get; } = name;
    public string Color { get; set; } = color;
}

public record Tree(int X, TreeType Type);

public static class Demo
{
    public static void Run()
    {
        var oak = new TreeType("oak", "green");
        var forest = new List<Tree> { new(1, oak), new(2, oak) };

        forest[0].Type.Color = "red";                          // meant to repaint only one tree
        Console.WriteLine($"second tree: {forest[1].Type.Color}");
    }
}
```

```python
from dataclasses import dataclass


@dataclass
class TreeType:                                  # BUG: mutable shared state (no frozen=True)
    name: str
    color: str


oak = TreeType("oak", "green")
forest = [(1, oak), (2, oak)]

forest[0][1].color = "red"                       # meant to repaint only one tree
print(f"second tree: {forest[1][1].color}")
```

```text
second tree: red
```

The output is the same in C# and Python: `second tree: red`. The cure is an immutable shared object (`record`, `frozen=True`) and keeping the extrinsic state (the colour of a specific tree) in the tree itself.

### 3. A Python proxy does not intercept special methods
```python
class Proxy:
    def __init__(self, target) -> None:
        self._target = target

    def __getattr__(self, name):                 # only for regular attribute lookup
        return getattr(self._target, name)


proxy = Proxy([1, 2, 3])
print(proxy.count(2))                            # works: a regular method lookup
try:
    print(len(proxy))                            # special methods are looked up on the type, not the instance
except TypeError as e:
    print("TypeError:", e)
```

```text
1
TypeError: object of type 'Proxy' has no len()
```

An ordinary method (`count`) went through `__getattr__`, but `len(proxy)` did not: special methods are looked up on the **type**, not on the instance. To make a proxy support `len`, define `__len__` explicitly. A dynamic proxy in Python is therefore not fully transparent.

### 4. An adapter hides information loss

Fahrenheit to Celsius is a lossless conversion (apart from rounding), but adapters often "cut" a rich interface down to a poor one: the missing capabilities disappear silently. Document what the adapter does not support.

### 5. Composite recursion and cycles

`Size()` over a tree where a node (directly or indirectly) contains itself calls itself endlessly. A tree must be a tree: check this on construction or keep children immutable.

## Trade-offs and alternatives

- **Decorator against inheritance:** a decorator is more flexible (combinations at run time) but produces many small objects and the order becomes part of the contract.
- **Facade against direct access:** a facade simplifies but adds a layer; if a subsystem is simple it is not needed.
- **Proxy against `lru_cache` and middleware:** for functions Python has a built-in cache; for HTTP handling .NET has a handler pipeline.
- **Flyweight against ordinary objects:** the gain exists only with a very large number of objects with shared state.
- **Bridge against Strategy:** the structure is almost the same; a bridge is designed for two hierarchies, a strategy replaces one algorithm ([05 · Behavioural patterns](../05-behavioral-patterns-1/overview.en.md)).

## Interview questions

<details><summary>1. Which structural patterns do you know?</summary>

Adapter, Bridge, Composite, Decorator, Facade, Flyweight, Proxy — seven of the 23 GoF patterns.

→ [Basics](basics.en.md#why-structural-patterns-exist)

</details>

<details><summary>2. How does Adapter differ from Facade?</summary>

An adapter brings the interface of one class to the expected one; a facade provides a simple interface to a set of classes (a subsystem).

→ [Basics](basics.en.md#adapter--adapting-an-interface)

</details>

<details><summary>3. How does Decorator differ from Proxy?</summary>

The structure is the same (the same interface, a reference to an object). A decorator adds behaviour and usually forms a chain; a proxy controls access to an object (lazy creation, cache, permissions, a remote call).

→ [Advanced theory](advanced.en.md#decorator-proxy-and-adapter-three-wrappers)

</details>

<details><summary>4. Gotcha: is the order of decorators always irrelevant?</summary>

No. A percentage discount and a fixed fee give 95.00 or 94.50 depending on the order.

→ [Advanced theory](advanced.en.md#the-order-of-decorators-matters)

</details>

<details><summary>5. When is Bridge needed?</summary>

When there are two independent axes of variants (for example the notification type and the delivery channel) and subclasses for every combination would blow up the number of classes.

→ [Basics](basics.en.md#bridge--two-independent-axes)

</details>

<details><summary>6. What is "transparency against safety" in Composite?</summary>

Child management in the shared interface makes a leaf and a branch interchangeable but the leaf's methods are meaningless. Only in the composite class is safer, but the client sometimes needs a type check.

→ [Advanced theory](advanced.en.md#composite-transparency-or-safety)

</details>

<details><summary>7. What are intrinsic and extrinsic state in Flyweight?</summary>

Intrinsic is shared immutable state kept in the shared object. Extrinsic is unique per use and is kept outside or passed as a parameter.

→ [Basics](basics.en.md#flyweight--shared-state)

</details>

<details><summary>8. Gotcha: why must a shared Flyweight object be immutable?</summary>

It is shared by many owners: a change through one changes it for all (in the example "repainting" one tree repainted the second).

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>9. What kinds of Proxy are there?</summary>

Virtual (lazy creation), protection (permissions), remote (hides a network call), caching, logging.

→ [Basics](basics.en.md#proxy--a-stand-in)

</details>

<details><summary>10. Gotcha: why does `len(proxy)` fail on a `__getattr__` proxy?</summary>

Python special methods are looked up on the type, not the instance, so `__getattr__` is not called. Define `__len__` in the proxy class.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>11. Where do Decorator and Chain appear in .NET?</summary>

Streams (`GZipStream` wraps another `Stream`) and the `HttpClient` pipeline of `DelegatingHandler`s.

→ [Advanced theory](advanced.en.md#best-practices)

</details>

<details><summary>12. Is a Python decorator (`@logged`) the Decorator pattern?</summary>

The idea is similar (a wrapper around a callable) but it is a language syntax for functions. The GoF pattern wraps objects with a shared interface; Python can implement both.

→ [Basics](basics.en.md#decorator--a-wrapper-with-the-same-interface)

</details>

## Cheat sheet

| Pattern | In one phrase |
|---|---|
| Adapter | a different interface for the same object |
| Bridge | the abstraction holds the implementation |
| Composite | a leaf and a branch share one interface |
| Decorator | the same interface + new behaviour |
| Facade | a simple entry to a complex subsystem |
| Flyweight | shared immutable objects |
| Proxy | the same interface + access control |

## Related materials

- Before: [basic](basics.en.md) and [advanced theory](advanced.en.md)
- Next module: [05 · Behavioural GoF patterns, part 1](../05-behavioral-patterns-1/overview.en.md)
- Earlier in the track: [03 · Creational patterns](../03-creational-patterns/expert.en.md)

## Sources

- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [DispatchProxy — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.reflection.dispatchproxy)
- [Data model — special method lookup](https://docs.python.org/3/reference/datamodel.html#special-method-lookup)
- [Stream class — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream)
