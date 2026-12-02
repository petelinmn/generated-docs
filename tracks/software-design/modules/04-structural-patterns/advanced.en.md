---
title: "Structural patterns: advanced"
lang: en
track: software-design
kind: module
doc: advanced
slug: 04-structural-patterns
part: 1
tags: [gof,structural-patterns,adapter,bridge,composite,decorator,facade,flyweight,proxy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Structural patterns: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md).

## Decorator, Proxy and Adapter: three "wrappers"

All three hold another object and delegate calls to it. They are told apart by **intent**:

| | Wrapper interface | Intent | Who creates the wrapped object |
|---|---|---|---|
| Adapter | **different** from the wrapped one | reconcile incompatible interfaces | the client passes a ready one |
| Decorator | **the same** | add behaviour, wrappers can be stacked in a chain | the client passes a ready one |
| Proxy | **the same** | control access: lazily, with a cache, with permission checks | a proxy often creates it itself or manages its lifetime |

A practical sign: if you can build a chain of several wrappers, it is a decorator; if the wrapper is responsible for *access* to one specific object, it is a proxy.

## The order of decorators matters

Decorators are often treated as commutative, but this is not always true. A percentage discount and a fixed fee give different results depending on the order:
```csharp
public interface IPrice { decimal Total(); }
public class BasePrice(decimal amount) : IPrice { public decimal Total() => amount; }
public class Discount(IPrice inner, decimal percent) : IPrice { public decimal Total() => inner.Total() * (1 - percent / 100); }
public class Fee(IPrice inner, decimal amount) : IPrice { public decimal Total() => inner.Total() + amount; }   // a fixed fee

public static class Demo
{
    public static void Run()
    {
        IPrice price = new BasePrice(100m);
        Console.WriteLine($"discount, then fee: {new Fee(new Discount(price, 10), 5).Total():0.00}");   // 100*0.9 + 5
        Console.WriteLine($"fee, then discount: {new Discount(new Fee(price, 5), 10).Total():0.00}");   // (100+5)*0.9
    }
}
```

```python
class BasePrice:
    def __init__(self, amount): self.amount = amount
    def total(self): return self.amount


class Discount:
    def __init__(self, inner, percent): self.inner, self.percent = inner, percent
    def total(self): return self.inner.total() * (1 - self.percent / 100)


class Fee:                                       # a fixed fee
    def __init__(self, inner, amount): self.inner, self.amount = inner, amount
    def total(self): return self.inner.total() + self.amount


price = BasePrice(100)
print(f"discount, then fee: {Fee(Discount(price, 10), 5).total():.2f}")   # 100*0.9 + 5
print(f"fee, then discount: {Discount(Fee(price, 5), 10).total():.2f}")   # (100+5)*0.9
```

```text
discount, then fee: 95.00
fee, then discount: 94.50
```

In the example from the [basics](basics.en.md) a percentage discount and a percentage tax commute (multiplication), so the result matched; with a fixed amount they do not. If the order matters, fix it in one place (a factory or a container) and cover it with a test.

## Composite: transparency or safety

Where to declare the child-management methods (`Add`, `Remove`)?

| Option | Plus | Minus |
|---|---|---|
| in the shared interface ("transparency") | the client does not tell a leaf from a branch | a leaf has methods that make no sense: they throw or stay silent |
| only in the composite class ("safety") | calling `Add` on a leaf is a compile-time error | the client sometimes needs a type check |

The examples above choose safety: children are passed to the constructor and a leaf has no add method. For immutable trees it is the cleanest option. Two more remarks: recursion over a tree with cycles (a node contains itself) never ends, and for very deep trees you should traverse iteratively ([Iterator](../06-behavioral-patterns-2/overview.en.md)).

## Dynamic proxies

Writing a proxy class by hand for every interface is tedious, especially when you need the same cross-cutting behaviour (logging, timing, transactions). Runtimes offer a **dynamic proxy**: one class intercepts the calls of any interface.

- In .NET — `System.Reflection.DispatchProxy` (the type is created at run time for an interface).
- In Python — `__getattr__` intercepts attribute access.
```csharp
using System.Reflection;

public interface IGreeter { string Greet(string name); }
public class Greeter : IGreeter { public string Greet(string name) => $"hello, {name}"; }

// A dynamic proxy: one class intercepts every method of any interface (System.Reflection.DispatchProxy)
public class LoggingProxy : DispatchProxy
{
    private object _target = null!;

    public static T Create<T>(T target) where T : class
    {
        var proxy = Create<T, LoggingProxy>();
        ((LoggingProxy)(object)proxy)._target = target;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        Console.WriteLine($"call {method!.Name}({string.Join(", ", args!)})");
        return method.Invoke(_target, args);
    }
}

public static class Demo
{
    public static void Run()
    {
        var greeter = LoggingProxy.Create<IGreeter>(new Greeter());
        Console.WriteLine(greeter.Greet("Ann"));
    }
}
```

```python
class Greeter:
    def greet(self, name: str) -> str:
        return f"hello, {name}"


class LoggingProxy:
    """Intercepts every method of any object through __getattr__."""

    def __init__(self, target) -> None:
        self._target = target

    def __getattr__(self, name):                 # called only for attributes not found on the proxy itself
        attr = getattr(self._target, name)
        if not callable(attr):
            return attr

        def wrapper(*args):
            print(f"call {name}({', '.join(map(str, args))})")
            return attr(*args)
        return wrapper


print(LoggingProxy(Greeter()).greet("Ann"))
```

```text
call Greet(Ann)
hello, Ann
```

Python output: `call greet(Ann)`, then `hello, Ann` — the same behaviour. A dynamic proxy is convenient but slower than a direct call and loses compile-time type checking; the limits in Python are in the [expert theory](expert.en.md).

## Flyweight: when it is justified

The pattern saves memory only when **all** conditions are met: there are very many objects, a significant part of their state is identical and immutable, and the extrinsic state can be passed from outside. Otherwise the overhead of the factory and the lookup outweighs the gain. Measure memory use with a profiler first: a premature Flyweight complicates the code for nothing. In .NET a built-in example is string interning (`string.Intern`), in Python — `sys.intern`.

## Facade and layers

A facade is handy at the boundary of layers and modules: an application service for the UI, an SDK client over a set of HTTP calls. It must not accumulate business logic: then it is no longer a facade but one more "manager" class. If a subsystem has several clients with different needs, make several small facades rather than one universal one.

## How to choose

| Situation | Pattern |
|---|---|
| Third-party code with a foreign interface | Adapter |
| Two dimensions of variants (type × method) | Bridge |
| A part–whole hierarchy | Composite |
| Combinable behaviour (logs, cache, compression) | Decorator |
| Many steps across several subsystems for one scenario | Facade |
| Millions of objects with shared state | Flyweight |
| Laziness, cache, permissions, remote access | Proxy |

## Best practices

- Keep a wrapper thin: it delegates and does not duplicate logic.
- For cross-cutting behaviour (logs, retries, metrics) prefer decorators or interceptors to code inside business classes.
- In .NET the `HttpClient` pipeline is built from `DelegatingHandler`s — this is Decorator/Chain: add behaviour with a handler, not inheritance.
- For Flyweight make shared objects immutable (`record`, `frozen=True`).
- Document the order of a decorator chain if it matters.

## Common mistakes

- ❌ A chain of ten decorators that cannot be debugged → ✅ limit the depth and name wrappers clearly.
- ❌ A proxy that changes the meaning of an operation (hidden side effects) → ✅ a proxy must not change the object's contract.
- ❌ A facade that knows business rules → ✅ move the rules into domain classes.
- ❌ A dynamic proxy where a simple class would do → ✅ dynamics are for cross-cutting behaviour.

## Related materials

- Before: [basic theory](basics.en.md), [01 · SOLID](../01-solid/advanced.en.md), [02 · Core design principles](../02-core-principles/advanced.en.md)
- Next: [expert theory](expert.en.md)
- Neighbouring patterns: [03 · Creational patterns](../03-creational-patterns/advanced.en.md), [05 · Behavioural patterns, part 1](../05-behavioral-patterns-1/overview.en.md)
- In C#: [Dependency injection](../../../csharp/modules/13-di-config-logging/advanced.en.md)

## Sources

- [DispatchProxy — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.reflection.dispatchproxy)
- [String.Intern — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.string.intern)
- [sys.intern — Python documentation](https://docs.python.org/3/library/sys.html#sys.intern)
- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
