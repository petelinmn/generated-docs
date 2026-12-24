---
title: "Structural patterns: basics"
lang: en
track: software-design
kind: module
doc: basics
slug: 04-structural-patterns
part: 1
tags: [gof,structural-patterns,adapter,bridge,composite,decorator,facade,flyweight,proxy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: draft
updated: 2026-12-24
---

# Structural patterns: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Ready-made classes rarely fit each other: a payment library has another interface, a call needs a log and retries, several subsystems should be hidden behind one entry. Structural patterns solve such tasks by composition. The module analyzes the adapter, bridge, composite, decorator, facade, flyweight and proxy; the through scenario on orders shows an adapter of a payment SDK, a chain of decorators, a bundle of goods as a composite, a checkout facade and a lazy proxy. It builds on [module 01](../01-solid/basics.en.md) (openness to extension, dependence on abstractions) and [module 02](../02-core-principles/basics.en.md) (composition over inheritance).

By the end of the module the reader can:

- choose a structural pattern for a task;
- connect a foreign class to your own interface through an adapter;
- build a chain of decorators and explain why order matters;
- treat a tree and a leaf the same way (composite);
- tell a facade from an adapter and a proxy.

## How the code was verified

All fragments were run: C# — .NET 11 (C# 15), Python — 3.15; outputs are copied from the runs. The difference between "37 C" in C# and "37.0 C" in Python is how the languages format numbers, not a difference in logic.

## Why structural patterns exist

Classes almost never fit each other "out of the box": a library has a different interface, behaviour has to be added without touching the class, a tree of objects should be traversed with one call. Structural patterns solve such tasks with **composition**, not inheritance. They rely on the [open/closed principle](../01-solid/basics.en.md) and on ["composition over inheritance"](../02-core-principles/basics.en.md).

| Pattern | The question it answers |
|---|---|
| Adapter | how to use a class with an unsuitable interface |
| Bridge | how to change an abstraction and an implementation independently |
| Composite | how to work with a tree the same way as with a single object |
| Decorator | how to add behaviour without changing the class or multiplying subclasses |
| Facade | how to hide a complex subsystem behind a simple entry |
| Flyweight | how to store many objects without wasting memory |
| Proxy | how to substitute an object that controls access to the real one |

## Adapter — adapting an interface

The application expects an `ITemperatureSensor` interface in degrees Celsius, but a third-party class returns Fahrenheit. The adapter implements the required interface and calls the foreign class inside:
```csharp
public class LegacySensor                        // third-party code we cannot change
{
    public double ReadFahrenheit() => 98.6;
}

public interface ITemperatureSensor              // the interface our application expects
{
    double Celsius();
}

public class SensorAdapter(LegacySensor legacy) : ITemperatureSensor
{
    public double Celsius() => Math.Round((legacy.ReadFahrenheit() - 32) * 5 / 9, 1);
}

public static class Demo
{
    public static void Run()
    {
        ITemperatureSensor sensor = new SensorAdapter(new LegacySensor());
        Console.WriteLine($"{sensor.Celsius()} C");
    }
}
```

```python
class LegacySensor:                              # third-party code we cannot change
    def read_fahrenheit(self) -> float:
        return 98.6


class SensorAdapter:                             # exposes the interface our application expects
    def __init__(self, legacy: LegacySensor) -> None:
        self._legacy = legacy

    def celsius(self) -> float:
        return round((self._legacy.read_fahrenheit() - 32) * 5 / 9, 1)


sensor = SensorAdapter(LegacySensor())
print(f"{sensor.celsius()} C")
```

```text
37 C
```

This is an **object adapter**: it holds the foreign object (composition). A "class adapter" through multiple inheritance is possible in Python but not in C#, where a class has one base class.

## Bridge — two independent axes

Notifications are normal or urgent, and are sent by email or SMS. Subclasses "urgent by email", "urgent by SMS" and so on give a product of the number of variants. Bridge separates the axes: an abstraction (`Notification`) holds a reference to an implementation (`IChannel`):
```csharp
public interface IChannel { string Send(string text); }          // implementation side
public class Email : IChannel { public string Send(string text) => $"email: {text}"; }
public class Sms : IChannel { public string Send(string text) => $"sms: {text}"; }

public abstract class Notification(IChannel channel)             // abstraction side
{
    protected IChannel Channel { get; } = channel;
    public abstract string Notify(string message);
}

public class Normal(IChannel channel) : Notification(channel)
{
    public override string Notify(string message) => Channel.Send(message);
}

public class Urgent(IChannel channel) : Notification(channel)
{
    public override string Notify(string message) => Channel.Send($"URGENT! {message}");
}

public static class Demo
{
    public static void Run()
    {
        // 2 abstractions x 2 channels = 4 combinations, but only 4 classes (not 2 x 2 subclasses)
        foreach (IChannel channel in new IChannel[] { new Email(), new Sms() })
        {
            Console.WriteLine(new Normal(channel).Notify("backup done"));
            Console.WriteLine(new Urgent(channel).Notify("disk full"));
        }
    }
}
```

```python
class Email:
    def send(self, text: str) -> str:
        return f"email: {text}"


class Sms:
    def send(self, text: str) -> str:
        return f"sms: {text}"


class Normal:
    def __init__(self, channel) -> None:
        self.channel = channel

    def notify(self, message: str) -> str:
        return self.channel.send(message)


class Urgent(Normal):
    def notify(self, message: str) -> str:
        return self.channel.send(f"URGENT! {message}")


# 2 abstractions x 2 channels = 4 combinations, but only 4 classes (not 2 x 2 subclasses)
for channel in (Email(), Sms()):
    print(Normal(channel).notify("backup done"))
    print(Urgent(channel).notify("disk full"))
```

```text
email: backup done
email: URGENT! disk full
sms: backup done
sms: URGENT! disk full
```

Adding a third channel is one new class, not a subclass for every notification type.

## Composite — a tree as one object

A file and a folder are a "part" and a "whole". If both have one interface (`Size`), the client does not need to check the type to get the size of any node:
```csharp
public interface INode
{
    string Name { get; }
    long Size();
}

public class FileNode(string name, long size) : INode
{
    public string Name { get; } = name;
    public long Size() => size;
}

public class Folder(string name, params INode[] children) : INode
{
    public string Name { get; } = name;
    public long Size() => children.Sum(c => c.Size());           // the same call for a leaf and a composite

    public void Print(string indent = "")
    {
        Console.WriteLine($"{indent}{Name}/ ({Size()} B)");
        foreach (var child in children)
        {
            if (child is Folder folder) folder.Print(indent + "  ");
            else Console.WriteLine($"{indent}  {child.Name} ({child.Size()} B)");
        }
    }
}

public static class Demo
{
    public static void Run()
    {
        var root = new Folder("src",
            new FileNode("main.cs", 1200),
            new Folder("lib", new FileNode("a.cs", 300), new FileNode("b.cs", 450)));
        root.Print();
    }
}
```

```python
from dataclasses import dataclass, field


@dataclass
class File:
    name: str
    size_bytes: int

    def size(self) -> int:
        return self.size_bytes


@dataclass
class Folder:
    name: str
    children: list = field(default_factory=list)

    def size(self) -> int:                       # the same call for a leaf and a composite
        return sum(child.size() for child in self.children)

    def print(self, indent: str = "") -> None:
        print(f"{indent}{self.name}/ ({self.size()} B)")
        for child in self.children:
            if isinstance(child, Folder):
                child.print(indent + "  ")
            else:
                print(f"{indent}  {child.name} ({child.size()} B)")


root = Folder("src", [File("main.py", 1200), Folder("lib", [File("a.py", 300), File("b.py", 450)])])
root.print()
```

```text
src/ (1950 B)
  main.cs (1200 B)
  lib/ (750 B)
    a.cs (300 B)
    b.cs (450 B)
```

The size of a folder is the sum of the sizes of its children, and it is recursive. Menus, UI trees, expressions and file systems are built this way.

## Decorator — a wrapper with the same interface

A discount and a tax are "add-ons" over a base price. Each decorator implements the same interface and wraps another object, so they can be combined:
```csharp
public interface IPrice { decimal Total(); }

public class BasePrice(decimal amount) : IPrice
{
    public decimal Total() => amount;
}

public abstract class PriceDecorator(IPrice inner) : IPrice    // same interface, wraps another IPrice
{
    protected IPrice Inner { get; } = inner;
    public abstract decimal Total();
}

public class Discount(IPrice inner, decimal percent) : PriceDecorator(inner)
{
    public override decimal Total() => Inner.Total() * (1 - percent / 100);
}

public class Tax(IPrice inner, decimal percent) : PriceDecorator(inner)
{
    public override decimal Total() => Inner.Total() * (1 + percent / 100);
}

public static class Demo
{
    public static void Run()
    {
        IPrice price = new BasePrice(200m);
        Console.WriteLine($"base:             {price.Total():0.00}");
        Console.WriteLine($"discount, tax:    {new Tax(new Discount(price, 10), 20).Total():0.00}");
        Console.WriteLine($"tax, discount:    {new Discount(new Tax(price, 20), 10).Total():0.00}");   // same result here
    }
}
```

```python
import functools


class BasePrice:
    def __init__(self, amount: float) -> None:
        self.amount = amount

    def total(self) -> float:
        return self.amount


class Discount:                                  # same interface, wraps another price object
    def __init__(self, inner, percent: float) -> None:
        self.inner, self.percent = inner, percent

    def total(self) -> float:
        return self.inner.total() * (1 - self.percent / 100)


class Tax:
    def __init__(self, inner, percent: float) -> None:
        self.inner, self.percent = inner, percent

    def total(self) -> float:
        return self.inner.total() * (1 + self.percent / 100)


price = BasePrice(200)
print(f"base:             {price.total():.2f}")
print(f"discount, tax:    {Tax(Discount(price, 10), 20).total():.2f}")


# Python also has the language-level decorator: a function that wraps a function
def logged(func):
    @functools.wraps(func)
    def wrapper(*args):
        result = func(*args)
        print(f"{func.__name__}{args} -> {result}")
        return result
    return wrapper


@logged
def add(a: int, b: int) -> int:
    return a + b


add(2, 3)
```

```text
base:             200.00
discount, tax:    216.00
tax, discount:    216.00
```

Python output (it also contains the language-level function decorator):

```text
base:             200.00
discount, tax:    216.00
add(2, 3) -> 5
```

In Python the word "decorator" also means the `@logged` syntax above a function — a similar idea (a wrapper around a callable) but not the same GoF pattern: the pattern wraps **objects** that share an interface. A classic .NET example is streams: `GZipStream` and `BufferedStream` take another `Stream` and are themselves a `Stream`.

## Facade — a simple entry to a subsystem

To place an order you have to call inventory, payment and shipping in the right order. A facade hides that sequence behind one method:
```csharp
public class Inventory { public bool Reserve(string sku) { Console.WriteLine($"  inventory: reserved {sku}"); return true; } }
public class Payment { public bool Charge(decimal amount) { Console.WriteLine($"  payment: charged {amount}"); return true; } }
public class Shipping { public string Ship(string sku) { Console.WriteLine($"  shipping: sent {sku}"); return "TRACK-1"; } }

public class OrderFacade(Inventory inventory, Payment payment, Shipping shipping)
{
    // one simple call hides the order of calls and the subsystems
    public string Place(string sku, decimal price)
    {
        if (!inventory.Reserve(sku)) return "out of stock";
        if (!payment.Charge(price)) return "payment failed";
        return shipping.Ship(sku);
    }
}

public static class Demo
{
    public static void Run()
    {
        var facade = new OrderFacade(new Inventory(), new Payment(), new Shipping());
        Console.WriteLine(facade.Place("book", 12.5m));
    }
}
```

```python
class Inventory:
    def reserve(self, sku: str) -> bool:
        print(f"  inventory: reserved {sku}")
        return True


class Payment:
    def charge(self, amount: float) -> bool:
        print(f"  payment: charged {amount}")
        return True


class Shipping:
    def ship(self, sku: str) -> str:
        print(f"  shipping: sent {sku}")
        return "TRACK-1"


class OrderFacade:
    def __init__(self, inventory, payment, shipping) -> None:
        self._inventory, self._payment, self._shipping = inventory, payment, shipping

    def place(self, sku: str, price: float) -> str:
        # one simple call hides the order of calls and the subsystems
        if not self._inventory.reserve(sku):
            return "out of stock"
        if not self._payment.charge(price):
            return "payment failed"
        return self._shipping.ship(sku)


print(OrderFacade(Inventory(), Payment(), Shipping()).place("book", 12.5))
```

```text
  inventory: reserved book
  payment: charged 12.5
  shipping: sent book
TRACK-1
```

A facade does not hide the subsystem by force: someone who needs a special scenario can use `Inventory` directly.

## Flyweight — shared state

In a forest of 10,000 trees many share the same species, colour and texture. The shared immutable state (the "intrinsic" one) is moved into shared objects, and each tree keeps only its coordinates (the "extrinsic" state):
```csharp
public record TreeType(string Name, string Color, string Texture);       // shared, immutable state

public static class TreeTypes
{
    private static readonly Dictionary<string, TreeType> Cache = new();
    public static int Created => Cache.Count;

    public static TreeType Get(string name, string color) =>
        Cache.TryGetValue($"{name}/{color}", out var type)
            ? type
            : Cache[$"{name}/{color}"] = new TreeType(name, color, "texture of " + name);
}

public record Tree(int X, int Y, TreeType Type);                          // unique state + a shared reference

public static class Demo
{
    public static void Run()
    {
        var forest = new List<Tree>();
        for (int i = 0; i < 10_000; i++)
            forest.Add(new Tree(i, i * 2, TreeTypes.Get(i % 2 == 0 ? "oak" : "pine", "green")));

        Console.WriteLine($"trees: {forest.Count}, tree types created: {TreeTypes.Created}");
        Console.WriteLine($"same object: {ReferenceEquals(forest[0].Type, forest[2].Type)}");
    }
}
```

```python
from dataclasses import dataclass


@dataclass(frozen=True)
class TreeType:                                  # shared, immutable state
    name: str
    color: str
    texture: str


_cache: dict[tuple[str, str], TreeType] = {}


def tree_type(name: str, color: str) -> TreeType:
    key = (name, color)
    if key not in _cache:
        _cache[key] = TreeType(name, color, "texture of " + name)
    return _cache[key]


@dataclass
class Tree:                                      # unique state + a shared reference
    x: int
    y: int
    type: TreeType


forest = [Tree(i, i * 2, tree_type("oak" if i % 2 == 0 else "pine", "green")) for i in range(10_000)]
print(f"trees: {len(forest)}, tree types created: {len(_cache)}")
print(f"same object: {forest[0].type is forest[2].type}")
```

```text
trees: 10000, tree types created: 2
same object: True
```

There are just two `TreeType` objects for 10,000 trees; `ReferenceEquals` confirms that it is the same object. This is a factory with a cache, like the "simple factory" from the [creational patterns](../03-creational-patterns/basics.en.md).

## Proxy — a stand-in

A proxy has the same interface as the real object and decides **when and how** to reach it. Here a caching proxy stops repeated requests to a "slow" service:
```csharp
public interface IWeather { string Forecast(string city); }

public class SlowWeather : IWeather
{
    public int Calls { get; private set; }
    public string Forecast(string city) { Calls++; return $"sunny in {city}"; }   // imagine a slow network call
}

public class CachingProxy(IWeather real) : IWeather             // same interface as the real service
{
    private readonly Dictionary<string, string> _cache = new();
    public string Forecast(string city)
    {
        if (!_cache.TryGetValue(city, out var value))
            _cache[city] = value = real.Forecast(city);
        return value;
    }
}

public static class Demo
{
    public static void Run()
    {
        var real = new SlowWeather();
        IWeather weather = new CachingProxy(real);
        weather.Forecast("Oslo"); weather.Forecast("Oslo"); weather.Forecast("Rome");
        Console.WriteLine($"calls to the real service: {real.Calls}");
    }
}
```

```python
import functools


class SlowWeather:
    def __init__(self) -> None:
        self.calls = 0

    def forecast(self, city: str) -> str:
        self.calls += 1                          # imagine a slow network call
        return f"sunny in {city}"


class CachingProxy:                              # same interface as the real service
    def __init__(self, real) -> None:
        self._real, self._cache = real, {}

    def forecast(self, city: str) -> str:
        if city not in self._cache:
            self._cache[city] = self._real.forecast(city)
        return self._cache[city]


real = SlowWeather()
weather = CachingProxy(real)
weather.forecast("Oslo"); weather.forecast("Oslo"); weather.forecast("Rome")
print(f"calls to the real service: {real.calls}")


# Python's own caching proxy for functions
calls = []


@functools.lru_cache(maxsize=None)
def forecast(city: str) -> str:
    calls.append(city)
    return f"sunny in {city}"


forecast("Oslo"); forecast("Oslo")
print(f"lru_cache calls: {len(calls)}")
```

```text
calls to the real service: 2
```

Python output (it also shows the built-in function cache):

```text
calls to the real service: 2
lru_cache calls: 1
```

Variants of proxy: **virtual** (defers creating an expensive object), **protection** (checks permissions), **remote** (hides a network call), **caching** and **logging**. Details and the difference from Decorator are in the [advanced theory](advanced.en.md).

## Common beginner mistakes

- ❌ Using Adapter when it is enough to rename a method in your own class → ✅ an adapter is for foreign code that cannot be changed.
- ❌ Building a hierarchy of subclasses "abstraction × implementation" instead of Bridge → ✅ move the implementation into a separate hierarchy.
- ❌ A Composite whose leaf and branch behave differently so the client still checks the type → ✅ the shared interface must make sense for both.
- ❌ Chaining decorators without thinking about order → ✅ the order affects the result (see the [advanced theory](advanced.en.md)).
- ❌ Turning a facade into a "god object" with all the logic → ✅ a facade only delegates to the subsystems.
- ❌ Sharing a mutable object as a Flyweight → ✅ shared state is immutable.

## An analogy: sockets and plug adapters

A plug from another country does not fit a socket — an adapter is needed that changes neither the plug nor the socket (an adapter). An extension cord with a filter and a timer remains an ordinary extension cord but adds behavior (a decorator). One switch on the panel turns on the light in the whole flat (a facade). And a guard at the entrance lets not everyone to the real office (a proxy).

```mermaid
flowchart LR
    C[client] --> I[PaymentGateway]
    I --> L[Logged decorator]
    L --> R[Retrying decorator]
    R --> A[LegacyAdapter]
    A --> S[LegacySdk]
```

## A scenario: payment and checkout

`PaymentGateway` belongs to the shop; `LegacySdk` is a foreign class with the method `make_payment(amount_eur, currency)`. `LegacyAdapter` translates the call `charge(cents)` into an SDK call, `Logged` and `Retrying` are decorators with the same interface. `Bundle` and `Item` form a composite, `Checkout` is a facade over stock, payment and shipping, `LazyReport` is a lazy proxy. The script `structural.py` uses only the standard library (Python 3.13):

```python
from abc import ABC, abstractmethod

# Our port: what the shop needs from any payment provider.
class PaymentGateway(ABC):
    @abstractmethod
    def charge(self, cents: int) -> str: ...

# A third-party SDK with an incompatible interface (we cannot change it).
class LegacySdk:
    def make_payment(self, amount_eur: float, currency: str = "EUR") -> dict:
        return {"status": "OK", "amount": amount_eur, "cur": currency}

# Adapter: translate our call into the SDK's call.
class LegacyAdapter(PaymentGateway):
    def __init__(self, sdk): self._sdk = sdk
    def charge(self, cents):
        r = self._sdk.make_payment(cents / 100)
        return f"{r['status']}:{r['amount']:.2f}{r['cur']}"

# Decorators: same interface, extra behaviour, stackable.
class Logged(PaymentGateway):
    def __init__(self, inner, log): self._inner, self._log = inner, log
    def charge(self, cents):
        self._log.append(f"charge {cents}")
        result = self._inner.charge(cents)
        self._log.append(f"-> {result}")
        return result

class Retrying(PaymentGateway):
    def __init__(self, inner, attempts=3): self._inner, self._attempts = inner, attempts
    def charge(self, cents):
        for i in range(1, self._attempts + 1):
            try:
                return self._inner.charge(cents)
            except ConnectionError:
                if i == self._attempts:
                    raise
        raise AssertionError

class Flaky(PaymentGateway):
    def __init__(self, fail_times): self.calls, self._fail = 0, fail_times
    def charge(self, cents):
        self.calls += 1
        if self.calls <= self._fail:
            raise ConnectionError("network")
        return f"OK:{cents}"

log = []
gateway = Logged(Retrying(LegacyAdapter(LegacySdk())), log)
print("adapter+decorators:", gateway.charge(1999), "|", log)

flaky = Flaky(fail_times=2)
print("retry survives 2 failures:", Retrying(flaky).charge(500), "after", flaky.calls, "calls")
try:
    Retrying(Flaky(fail_times=5)).charge(500)
except ConnectionError as e:
    print("retry gives up:", e)

# Composite: a bundle is priced like a single item.
class Item:
    def __init__(self, name, price): self.name, self.price = name, price
    def total(self): return self.price
class Bundle:
    def __init__(self, name, parts, discount=0.0): self.name, self.parts, self.discount = name, parts, discount
    def total(self): return round(sum(p.total() for p in self.parts) * (1 - self.discount), 2)

kit = Bundle("desk kit", [Item("pen", 1.5), Item("ink", 4.0), Bundle("paper", [Item("a4", 3.0), Item("a5", 2.0)], 0.1)], 0.0)
print("composite total:", kit.total())

# Facade: one simple call over several subsystems.
class Stock:
    def reserve(self, sku): return f"reserved {sku}"
class Shipping:
    def book(self, sku): return f"shipment for {sku}"
class Checkout:
    def __init__(self, stock, shipping, gateway): self._s, self._sh, self._g = stock, shipping, gateway
    def buy(self, sku, cents): return [self._s.reserve(sku), self._g.charge(cents), self._sh.book(sku)]
print("facade:", Checkout(Stock(), Shipping(), Flaky(0)).buy("book-1", 1250))

# Proxy: lazy creation of an expensive object.
class ExpensiveReport:
    created = 0
    def __init__(self): ExpensiveReport.created += 1
    def render(self): return "report"
class LazyReport:
    def __init__(self): self._real = None
    def render(self):
        if self._real is None:
            self._real = ExpensiveReport()
        return self._real.render()
lazy = LazyReport()
print("created before use:", ExpensiveReport.created, "| render:", lazy.render(), lazy.render(), "| created after:", ExpensiveReport.created)
```

```text
adapter+decorators: OK:19.99EUR | ['charge 1999', '-> OK:19.99EUR']
retry survives 2 failures: OK:500 after 3 calls
retry gives up: network
composite total: 10.0
facade: ['reserved book-1', 'OK:1250', 'shipment for book-1']
created before use: 0 | render: report report | created after: 1
```

### Walkthrough

- The adapter: the shop calls `charge(1999)` in cents, the SDK gets `19.99` in euros; the result `OK:19.99EUR` is built from the SDK answer. Neither the shop interface nor the foreign class was changed — the change is localized in `LegacyAdapter`.
- The decorators: `Logged` and `Retrying` implement the same `PaymentGateway`, so they nest. The log has two entries — the call and the result. `Retrying` survived two failures (`after 3 calls`) and gave up when attempts ran out (`retry gives up: network`).
- The composite: `Bundle` computes the total the same way as `Item` and the nested bundle "paper" with a 10% discount enters the total: 1.5 + 4.0 + (3.0 + 2.0) × 0.9 = 10.0. The client does not care whether it faces a leaf or a subtree.
- The facade: `buy` is one call instead of three; the order "stock → payment → shipping" is known only to the facade. The subsystems remain available directly. The proxy: `ExpensiveReport` is not created before the first `render` (`created before use: 0`) and is created once after two calls.

## When to use what

| Pattern | Suits | Does not suit, better |
|---|---|---|
| an adapter | a foreign interface does not match the needed one | the class itself can be changed |
| a decorator | behavior is added in combinations | one behavior: a method suffices |
| a composite | a "part — whole" hierarchy | a flat list |
| a facade | many subsystems, a simple entry | fine control of each is needed |
| a proxy | laziness, access, cache | the behavior of an object must be changed and not intercepted |
| a bridge | abstraction and implementation grow independently | one implementation |
| a flyweight | millions of identical objects | few objects |

Comparison: an adapter changes the interface, a decorator keeps the interface and adds behavior, a proxy keeps the interface and controls access, a facade creates a new simplified interface. Decorators can be replaced by inheritance but then the number of subclasses grows combinatorially. In Python functions have `@` decorators and in ASP.NET Core the same role is played by the middleware pipeline.

## Try it yourself

1. Swap the order: `Retrying(Logged(flaky))` where `flaky` fails twice. What will be in the log?
2. `Retrying(Flaky(3))` with `attempts=3`. What happens and how to fix it?
3. How does `Checkout` differ from `LegacyAdapter` although both wrap other classes?

<details>
<summary>Answers</summary>

1. The log will be `['charge 500', 'charge 500', 'charge 500', '-> OK:500']`: now `Logged` is inside and records each attempt, while with the old order it records one outer call. The order of decorators changes the meaning.
2. All three attempts fail and `ConnectionError` is thrown. Increase attempts (`attempts=4` gives `OK:1`) or fix the cause of the failure; unlimited retries are dangerous.
3. An adapter fits one foreign interface to a known one without adding logic; a facade combines several subsystems and defines a new simpler interface with its own order of steps.

</details>

## Summary

- An adapter translates an interface, a decorator adds behavior, a proxy controls access, a facade simplifies the entry.
- Decorators nest because they share one interface; order changes the result.
- A composite gives the same handling of a tree and a leaf.
- The bridge and flyweight solve rare tasks: independent hierarchies and saving memory.

**Next:** the structure of objects is assembled; how they exchange messages and share duties over time is in the module [Behavioral patterns](../05-behavioral-patterns-1/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — Decorator and Proxy, dynamic proxies, choosing a pattern
- Before: [03 · Creational patterns](../03-creational-patterns/basics.en.md), [02 · Core design principles](../02-core-principles/basics.en.md), [01 · SOLID](../01-solid/basics.en.md)
- Next module: [05 · Behavioural GoF patterns, part 1](../05-behavioral-patterns-1/overview.en.md)
- In C#: [OOP basics](../../../csharp/modules/04-oop-basics/basics.en.md)

## Sources

- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [Stream class — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream)
- [functools — Higher-order functions](https://docs.python.org/3/library/functools.html)
- [dataclasses — Data Classes](https://docs.python.org/3/library/dataclasses.html)
