---
title: "Architectural patterns: basics"
lang: en
track: software-design
kind: module
doc: basics
slug: 10-architectural-patterns
part: 2
tags: [layered-architecture,hexagonal-architecture,onion-architecture,clean-architecture,ports-and-adapters,dependency-rule]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Architectural patterns: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## How the code was verified

All fragments were run: C# — .NET 11 (C# 15), Python — 3.15; outputs are copied from the runs. The examples are cut down to a few classes: the goal is to show the direction of dependencies, not a full application.

## Why architectural patterns exist

As an application grows, the main question is not "how is a class built" but "what depends on what". If business rules import the ORM and the web framework, changing the database or testing the domain affects the whole application. Architectural patterns fix the structure and the direction of dependencies in advance.

| Pattern | Key idea |
|---|---|
| Layered | layers top to bottom: presentation → business logic → data |
| Hexagonal (ports and adapters) | the core defines ports, the outside world implements them |
| Onion | the domain in the centre, rings depend only inward |
| Clean | concentric rings and the dependency rule |

## Layered architecture

The most common pattern. Each layer knows only about the layer below. A page calls a service, a service calls a store:
```csharp
// Data layer: the lowest, knows nothing about the layers above
public class OrderStore
{
    private readonly Dictionary<int, decimal> _rows = new() { [1] = 120m, [2] = 40m };
    public decimal? Find(int id) => _rows.TryGetValue(id, out var total) ? total : null;
}

// Business layer: depends only on the data layer
public class OrderService(OrderStore store)
{
    public string Describe(int id) => store.Find(id) switch
    {
        null => "unknown order",
        > 100m and var total => $"big order: {total}",
        var total => $"small order: {total}",
    };
}

// Presentation layer: depends only on the business layer (never on OrderStore directly)
public class OrderPage(OrderService service)
{
    public string Render(int id) => $"<p>{service.Describe(id)}</p>";
}

public static class Demo
{
    public static void Run()
    {
        var page = new OrderPage(new OrderService(new OrderStore()));
        foreach (var id in new[] { 1, 2, 3 }) Console.WriteLine(page.Render(id));
    }
}
```

```python
class OrderStore:                                # data layer: the lowest, knows nothing about the layers above
    def __init__(self) -> None:
        self._rows = {1: 120, 2: 40}

    def find(self, id: int):
        return self._rows.get(id)


class OrderService:                              # business layer: depends only on the data layer
    def __init__(self, store: OrderStore) -> None:
        self._store = store

    def describe(self, id: int) -> str:
        total = self._store.find(id)
        if total is None:
            return "unknown order"
        return f"big order: {total}" if total > 100 else f"small order: {total}"


class OrderPage:                                 # presentation layer: depends only on the business layer
    def __init__(self, service: OrderService) -> None:
        self._service = service

    def render(self, id: int) -> str:
        return f"<p>{self._service.describe(id)}</p>"


page = OrderPage(OrderService(OrderStore()))
for id in (1, 2, 3):
    print(page.render(id))
```

```text
<p>big order: 120</p>
<p>small order: 40</p>
<p>unknown order</p>
```

Simple and clear, but with a drawback: the business layer depends on the data layer (`OrderService` takes an `OrderStore`). The domain cannot be checked without storage, and changing the storage affects the logic. The following patterns remove this drawback.

## Ports and adapters (hexagonal architecture)

The core of the application (the domain and scenarios) describes **ports** — interfaces of what it needs from the outside world (storage, notifications). **Adapters** outside implement the ports: SQL, console, a queue. The dependency points into the core, not out of it:
```csharp
// ---- the core (domain + use case): knows only ports, i.e. interfaces it defines itself
public interface IOrderRepository { void Save(string id, decimal total); int Count(); }   // outgoing port
public interface INotifier { void Notify(string message); }                              // outgoing port

public class PlaceOrder(IOrderRepository orders, INotifier notifier)                      // the use case (incoming port)
{
    public string Execute(string id, decimal total)
    {
        if (total <= 0) throw new ArgumentException("total must be positive");
        orders.Save(id, total);
        notifier.Notify($"order {id} placed");
        return id;
    }
}

// ---- adapters: live outside the core and implement its ports
public class InMemoryOrders : IOrderRepository
{
    private readonly Dictionary<string, decimal> _rows = new();
    public void Save(string id, decimal total) => _rows[id] = total;
    public int Count() => _rows.Count;
}
public class ConsoleNotifier : INotifier { public void Notify(string message) => Console.WriteLine($"[console] {message}"); }
public class RecordingNotifier : INotifier
{
    public List<string> Messages { get; } = new();
    public void Notify(string message) => Messages.Add(message);
}

public static class Demo
{
    public static void Run()
    {
        new PlaceOrder(new InMemoryOrders(), new ConsoleNotifier()).Execute("A-1", 50m);     // "production" wiring

        var recorder = new RecordingNotifier();                                              // the test wiring: no console, no database
        var orders = new InMemoryOrders();
        new PlaceOrder(orders, recorder).Execute("A-2", 10m);
        Console.WriteLine($"test: saved={orders.Count()}, messages={string.Join("|", recorder.Messages)}");
    }
}
```

```python
from typing import Protocol


# ---- the core (domain + use case): knows only ports, i.e. protocols it defines itself
class OrderRepository(Protocol):                 # outgoing port
    def save(self, id: str, total: float) -> None: ...
    def count(self) -> int: ...


class Notifier(Protocol):                        # outgoing port
    def notify(self, message: str) -> None: ...


class PlaceOrder:                                # the use case (incoming port)
    def __init__(self, orders: OrderRepository, notifier: Notifier) -> None:
        self._orders, self._notifier = orders, notifier

    def execute(self, id: str, total: float) -> str:
        if total <= 0:
            raise ValueError("total must be positive")
        self._orders.save(id, total)
        self._notifier.notify(f"order {id} placed")
        return id


# ---- adapters: live outside the core and implement its ports
class InMemoryOrders:
    def __init__(self) -> None:
        self._rows = {}

    def save(self, id: str, total: float) -> None:
        self._rows[id] = total

    def count(self) -> int:
        return len(self._rows)


class ConsoleNotifier:
    def notify(self, message: str) -> None:
        print(f"[console] {message}")


class RecordingNotifier:
    def __init__(self) -> None:
        self.messages = []

    def notify(self, message: str) -> None:
        self.messages.append(message)


PlaceOrder(InMemoryOrders(), ConsoleNotifier()).execute("A-1", 50)      # "production" wiring

recorder, orders = RecordingNotifier(), InMemoryOrders()               # the test wiring: no console, no database
PlaceOrder(orders, recorder).execute("A-2", 10)
print(f"test: saved={orders.count()}, messages={'|'.join(recorder.messages)}")
```

```text
[console] order A-1 placed
test: saved=1, messages=order A-2 placed
```

The same `PlaceOrder` scenario works with "production" adapters (console) and test ones (message recording) — the core did not change. Ports are **incoming** (a scenario called by the UI or API) and **outgoing** (storage, notifications: what the core calls). This is the same dependency injection ([DI](../07-dependency-injection/basics.en.md)) and dependency inversion.

## Onion architecture

Concentric rings: in the centre the **domain model**, around it domain services, then application services, outside — infrastructure and the UI. Dependencies point only inward. In essence it is the same idea of ports and adapters laid out as rings.

## Clean architecture

Robert Martin's version: the rings **entities → use cases → interface adapters → frameworks and drivers**. The main thing is the **dependency rule**: source code depends only inward; inner rings know nothing about outer ones. A use case defines the input-output boundaries and the details (the UI, the database) implement them:
```csharp
// innermost ring: entities (enterprise rules)
public class Account
{
    public decimal Balance { get; private set; }
    public Account(decimal balance) => Balance = balance;
    public void Withdraw(decimal amount)
    {
        if (amount > Balance) throw new InvalidOperationException("insufficient funds");
        Balance -= amount;
    }
}

// use case ring: input/output boundaries are defined here, implementations live outside
public record WithdrawRequest(decimal Amount);
public record WithdrawResponse(bool Ok, string Message, decimal Balance);
public interface IWithdrawOutput { void Present(WithdrawResponse response); }   // output boundary

public class WithdrawUseCase(Account account, IWithdrawOutput output)
{
    public void Execute(WithdrawRequest request)
    {
        try { account.Withdraw(request.Amount); output.Present(new(true, "done", account.Balance)); }
        catch (InvalidOperationException e) { output.Present(new(false, e.Message, account.Balance)); }
    }
}

// outer ring: a presenter (the UI detail) implements the boundary; the use case never knows it
public class TextPresenter : IWithdrawOutput
{
    public void Present(WithdrawResponse r) => Console.WriteLine($"{(r.Ok ? "OK" : "FAIL")}: {r.Message} (balance {r.Balance})");
}

public static class Demo
{
    public static void Run()
    {
        var useCase = new WithdrawUseCase(new Account(100m), new TextPresenter());
        useCase.Execute(new(30m));
        useCase.Execute(new(500m));
    }
}
```

```python
from dataclasses import dataclass
from typing import Protocol


class Account:                                   # innermost ring: entities (enterprise rules)
    def __init__(self, balance: float) -> None:
        self.balance = balance

    def withdraw(self, amount: float) -> None:
        if amount > self.balance:
            raise ValueError("insufficient funds")
        self.balance -= amount


@dataclass(frozen=True)                          # use case ring: boundaries are defined here
class WithdrawResponse:
    ok: bool
    message: str
    balance: float


class WithdrawOutput(Protocol):                  # output boundary
    def present(self, response: WithdrawResponse) -> None: ...


class WithdrawUseCase:
    def __init__(self, account: Account, output: WithdrawOutput) -> None:
        self._account, self._output = account, output

    def execute(self, amount: float) -> None:
        try:
            self._account.withdraw(amount)
            self._output.present(WithdrawResponse(True, "done", self._account.balance))
        except ValueError as e:
            self._output.present(WithdrawResponse(False, str(e), self._account.balance))


class TextPresenter:                             # outer ring: the UI detail implements the boundary
    def present(self, r: WithdrawResponse) -> None:
        print(f"{'OK' if r.ok else 'FAIL'}: {r.message} (balance {r.balance})")


use_case = WithdrawUseCase(Account(100), TextPresenter())
use_case.execute(30)
use_case.execute(500)
```

```text
OK: done (balance 70)
FAIL: insufficient funds (balance 70)
```

The `WithdrawUseCase` scenario does not know how the result is shown: it calls the `IWithdrawOutput` port and `TextPresenter` from the outer ring implements it. Replacing the console with a web page means writing another presenter.

## The dependency rule and architecture tests

The rule is easy to break unnoticed (with one `import` or `using`). So it is checked by code. In the example a test finds that a domain class refers to infrastructure:
```csharp
using System.Reflection;

[AttributeUsage(AttributeTargets.Class)]
public class LayerAttribute(string name) : Attribute { public string Name { get; } = name; }

[Layer("Infrastructure")] public class SqlRepo { }
[Layer("Domain")] public class Order { public SqlRepo? Leak; }                 // BUG: the domain knows infrastructure
[Layer("Application")] public class Handler { public Order? Order; }           // fine: application -> domain

public static class Demo
{
    static string? LayerOf(Type t) => t.GetCustomAttribute<LayerAttribute>()?.Name;

    // an architecture test: the dependency rule is checked by code, not by code review
    public static void Run()
    {
        var forbidden = new Dictionary<string, string[]> { ["Domain"] = ["Infrastructure", "Application"] };
        foreach (var type in Assembly.GetExecutingAssembly().GetTypes().Where(t => LayerOf(t) is not null))
        {
            var layer = LayerOf(type)!;
            foreach (var field in type.GetFields())
                if (forbidden.TryGetValue(layer, out var bad) && LayerOf(field.FieldType) is { } other && bad.Contains(other))
                    Console.WriteLine($"violation: {type.Name} ({layer}) depends on {field.FieldType.Name} ({other})");
        }
        Console.WriteLine("check finished");
    }
}
```

```python
import ast

# the sources of two modules; in a real test they are read from files
SOURCES = {
    "domain.order": "from infrastructure.sql import SqlRepo\n\nclass Order: ...\n",      # BUG: the domain imports infrastructure
    "application.handler": "from domain.order import Order\n\nclass Handler: ...\n",    # fine: application -> domain
}
FORBIDDEN = {"domain": {"infrastructure", "application"}}                                 # the dependency rule


def imports_of(source: str) -> set[str]:
    tree = ast.parse(source)
    return {node.module.split(".")[0] for node in ast.walk(tree) if isinstance(node, ast.ImportFrom) and node.module}


# an architecture test: the dependency rule is checked by code, not by code review
for module, source in SOURCES.items():
    layer = module.split(".")[0]
    for imported in sorted(imports_of(source) & FORBIDDEN.get(layer, set())):
        print(f"violation: {module} ({layer}) imports {imported}")
print("check finished")
```

```text
violation: Order (Domain) depends on SqlRepo (Infrastructure)
check finished
```

Python output: `violation: domain.order (domain) imports infrastructure`, then `check finished`. In practice ready libraries are used for this (in .NET — NetArchTest, ArchUnitNET; in Python — import-linter) and the check runs in CI.

## Common beginner mistakes

- ❌ The domain imports the ORM, a web framework or a cloud SDK → ✅ the domain defines a port, infrastructure implements it.
- ❌ Layers that only pass a call along → ✅ a layer is justified if it does something of its own.
- ❌ A port interface that repeats the API of a concrete library → ✅ a port describes a need of the domain, not a foreign API.
- ❌ ORM entities as domain objects and an API response at once → ✅ separate the models and use DTOs ([09](../09-data-access-patterns/basics.en.md)).
- ❌ "Clean" architecture for simple CRUD → ✅ a proportionate structure.

## Related materials

- Next: [advanced theory](advanced.en.md) — comparing the patterns, migration, boundaries
- Before: [09 · Data access patterns](../09-data-access-patterns/basics.en.md), [07 · Dependency injection](../07-dependency-injection/basics.en.md), [01 · SOLID](../01-solid/basics.en.md)
- Next module: [11 · Domain-driven design](../11-domain-driven-design/overview.en.md)
- In C#: [Application architecture](../../../csharp/modules/21-architecture/basics.en.md)

## Sources

- [The Clean Architecture (Robert C. Martin)](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Hexagonal architecture (Alistair Cockburn)](https://alistair.cockburn.us/hexagonal-architecture/)
- [Common web application architectures — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)
