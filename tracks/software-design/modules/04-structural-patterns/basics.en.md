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
status: verified
updated: 2026-12-02
---

# Structural patterns: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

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
