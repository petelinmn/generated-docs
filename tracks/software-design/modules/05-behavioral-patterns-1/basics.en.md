---
title: "Behavioural patterns, part 1: basics"
lang: en
track: software-design
kind: module
doc: basics
slug: 05-behavioral-patterns-1
part: 1
tags: [gof,behavioral-patterns,strategy,observer,command,state,template-method]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: draft
updated: 2026-12-24
---

# Behavioural patterns, part 1: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Behavioral patterns describe how objects share duties and exchange messages. Without them the shipping-choice algorithm becomes a chain of `if`, notifications are hard-wired into order placement and order statuses into nested conditions. The module analyzes five patterns: strategy, observer, command, state and template method; the through scenario on orders shows switching delivery on the fly, subscribers to an order event, undoing an action, a table of status transitions and an import skeleton. It builds on [module 01](../01-solid/basics.en.md) (openness to extension, dependence on abstractions) and [module 04](../04-structural-patterns/basics.en.md) (a common interface and nesting of objects).

By the end of the module the reader can:

- replace a chain of conditions with a strategy;
- notify subscribers without tying the source to them;
- express an action as an object with undo;
- describe allowed status transitions by a table;
- extract the common skeleton of an algorithm with a template method.

## How the code was verified

All fragments were run: C# — .NET 11 (C# 15), Python — 3.15; outputs are copied from the runs.

## Why behavioural patterns exist

Structural patterns answer "how to connect objects", behavioural ones — "who does what and how they communicate". They remove overgrown `if`/`switch` on a type or state and rigid "who calls whom" links. They rely on [open/closed](../01-solid/basics.en.md) and [dependency inversion](../01-solid/basics.en.md).

| Pattern | The question it answers |
|---|---|
| Strategy | how to swap an algorithm without an `if` on a type |
| Observer | how to notify many about a change without knowing whom |
| Command | how to turn an action into an object: queue, log, undo |
| State | how behaviour depends on a state without a big `switch` |
| Template Method | how to fix the order of steps and let details be supplied |

## Strategy — interchangeable algorithms

An order does not decide how to calculate shipping: the method is passed in. A new method is a new class (or function), `Order` does not change:
```csharp
public interface IShipping { decimal Cost(decimal weightKg); }
public class Standard : IShipping { public decimal Cost(decimal weightKg) => 5 + weightKg; }
public class Express : IShipping { public decimal Cost(decimal weightKg) => 15 + weightKg * 2; }

public class Order(IShipping shipping)                    // the strategy is injected, the order does not choose it
{
    public decimal ShippingCost(decimal weightKg) => shipping.Cost(weightKg);
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine($"standard: {new Order(new Standard()).ShippingCost(3)}");
        Console.WriteLine($"express:  {new Order(new Express()).ShippingCost(3)}");

        // for a one-method strategy a delegate is enough
        Func<decimal, decimal> pickup = _ => 0;
        Console.WriteLine($"pickup:   {pickup(3)}");
    }
}
```

```python
from typing import Callable

# a strategy is just a function: no class hierarchy needed
def standard(weight_kg: float) -> float:
    return 5 + weight_kg


def express(weight_kg: float) -> float:
    return 15 + weight_kg * 2


class Order:
    def __init__(self, shipping: Callable[[float], float]) -> None:
        self._shipping = shipping                # injected, the order does not choose it

    def shipping_cost(self, weight_kg: float) -> float:
        return self._shipping(weight_kg)


print(f"standard: {Order(standard).shipping_cost(3)}")
print(f"express:  {Order(express).shipping_cost(3)}")
print(f"pickup:   {Order(lambda w: 0).shipping_cost(3)}")
```

```text
standard: 8
express:  21
pickup:   0
```

For a one-method strategy a delegate (`Func`) or a Python function is enough. A classic example in libraries is a sort comparer: `List<T>.Sort(IComparer<T>)` and the `key` parameter of `sorted`.

## Observer — notifying subscribers

The source (a thermometer) does not know who is subscribed: it simply calls the subscribers when it changes. C# has `event` for this, in Python subscribers are kept in a list:
```csharp
public class Thermometer
{
    public event Action<double>? Changed;                 // subscribers register here

    public void Set(double value) => Changed?.Invoke(value);
}

public static class Demo
{
    public static void Run()
    {
        var thermometer = new Thermometer();
        Action<double> display = v => Console.WriteLine($"display: {v}");
        thermometer.Changed += display;
        thermometer.Changed += v => { if (v > 30) Console.WriteLine("alarm: too hot"); };

        thermometer.Set(21);
        thermometer.Set(35);

        thermometer.Changed -= display;                   // unsubscribe: otherwise the subject keeps the subscriber alive
        thermometer.Set(36);
    }
}
```

```python
from typing import Callable


class Thermometer:
    def __init__(self) -> None:
        self._subscribers: list[Callable[[float], None]] = []

    def subscribe(self, callback: Callable[[float], None]) -> None:
        self._subscribers.append(callback)

    def unsubscribe(self, callback: Callable[[float], None]) -> None:
        self._subscribers.remove(callback)

    def set(self, value: float) -> None:
        for callback in self._subscribers:
            callback(value)


def display(v: float) -> None:
    print(f"display: {v}")


def alarm(v: float) -> None:
    if v > 30:
        print("alarm: too hot")


thermometer = Thermometer()
thermometer.subscribe(display)
thermometer.subscribe(alarm)

thermometer.set(21)
thermometer.set(35)

thermometer.unsubscribe(display)                 # otherwise the subject keeps the subscriber alive
thermometer.set(36)
```

```text
display: 21
display: 35
alarm: too hot
alarm: too hot
```

After `display` is unsubscribed its lines disappear while `alarm` keeps working. A forgotten subscription is a classic leak: the source keeps the subscriber alive ([advanced theory](advanced.en.md#events-in-c-and-python)).

## Command — an action as an object

A command knows how to perform an action and how to undo it. A command history gives Undo:
```csharp
public class Document { public string Text { get; set; } = ""; }

public interface ICommand { void Execute(); void Undo(); }

public class AppendText(Document doc, string text) : ICommand
{
    public void Execute() => doc.Text += text;
    public void Undo() => doc.Text = doc.Text[..^text.Length];
}

public class History
{
    private readonly Stack<ICommand> _done = new();
    public void Run(ICommand command) { command.Execute(); _done.Push(command); }
    public void Undo() { if (_done.Count > 0) _done.Pop().Undo(); }
}

public static class Demo
{
    public static void Run()
    {
        var doc = new Document();
        var history = new History();
        history.Run(new AppendText(doc, "Hello"));
        history.Run(new AppendText(doc, ", world"));
        Console.WriteLine(doc.Text);
        history.Undo();
        Console.WriteLine(doc.Text);
        history.Undo();
        Console.WriteLine($"[{doc.Text}]");
    }
}
```

```python
class Document:
    def __init__(self) -> None:
        self.text = ""


class AppendText:
    def __init__(self, doc: Document, text: str) -> None:
        self.doc, self.text = doc, text

    def execute(self) -> None:
        self.doc.text += self.text

    def undo(self) -> None:
        self.doc.text = self.doc.text[: -len(self.text)]


class History:
    def __init__(self) -> None:
        self._done = []

    def run(self, command) -> None:
        command.execute()
        self._done.append(command)

    def undo(self) -> None:
        if self._done:
            self._done.pop().undo()


doc, history = Document(), History()
history.run(AppendText(doc, "Hello"))
history.run(AppendText(doc, ", world"))
print(doc.text)
history.undo()
print(doc.text)
history.undo()
print(f"[{doc.text}]")
```

```text
Hello, world
Hello
[]
```

The same idea is behind task queues, macros and UI buttons: the `System.Windows.Input.ICommand` interface is used in XAML frameworks.

## State — behaviour depends on the state

An order has three states. Instead of a `switch` on the state in every method each state is a class that decides what is allowed and which state comes next:
```csharp
public interface IState
{
    IState Pay();
    IState Ship();
    string Name { get; }
}

public class New : IState
{
    public string Name => "New";
    public IState Pay() => new Paid();
    public IState Ship() => throw new InvalidOperationException("cannot ship an unpaid order");
}

public class Paid : IState
{
    public string Name => "Paid";
    public IState Pay() => throw new InvalidOperationException("already paid");
    public IState Ship() => new Shipped();
}

public class Shipped : IState
{
    public string Name => "Shipped";
    public IState Pay() => throw new InvalidOperationException("already paid");
    public IState Ship() => throw new InvalidOperationException("already shipped");
}

public class Order
{
    public IState State { get; private set; } = new New();
    public void Pay() => State = State.Pay();            // the state object decides the transition
    public void Ship() => State = State.Ship();
}

public static class Demo
{
    public static void Run()
    {
        var order = new Order();
        try { order.Ship(); } catch (InvalidOperationException e) { Console.WriteLine($"{order.State.Name}: {e.Message}"); }
        order.Pay();  Console.WriteLine(order.State.Name);
        order.Ship(); Console.WriteLine(order.State.Name);
        try { order.Pay(); } catch (InvalidOperationException e) { Console.WriteLine($"{order.State.Name}: {e.Message}"); }
    }
}
```

```python
class New:
    name = "New"

    def pay(self):
        return Paid()

    def ship(self):
        raise RuntimeError("cannot ship an unpaid order")


class Paid:
    name = "Paid"

    def pay(self):
        raise RuntimeError("already paid")

    def ship(self):
        return Shipped()


class Shipped:
    name = "Shipped"

    def pay(self):
        raise RuntimeError("already paid")

    def ship(self):
        raise RuntimeError("already shipped")


class Order:
    def __init__(self) -> None:
        self.state = New()

    def pay(self) -> None:
        self.state = self.state.pay()            # the state object decides the transition

    def ship(self) -> None:
        self.state = self.state.ship()


order = Order()
try:
    order.ship()
except RuntimeError as e:
    print(f"{order.state.name}: {e}")
order.pay();  print(order.state.name)
order.ship(); print(order.state.name)
try:
    order.pay()
except RuntimeError as e:
    print(f"{order.state.name}: {e}")
```

```text
New: cannot ship an unpaid order
Paid
Shipped
Shipped: already paid
```

Invalid transitions (shipping an unpaid order, paying twice) are impossible by construction. For simple state machines an `enum` and a transition table are handier ([advanced theory](advanced.en.md#strategy-and-state-look-alike-but-differ)).

## Template Method — the skeleton of an algorithm

The base class fixes the order of steps (read → parse → filter → transform), and subclasses define the details. A subclass may override only a "hook" (a step with default behaviour):
```csharp
public abstract class Importer
{
    // the skeleton is fixed and cannot be overridden (non-virtual)
    public IReadOnlyList<string> Import(string source)
    {
        var raw = Read(source);
        var rows = Parse(raw);
        return rows.Where(IsValid).Select(r => r.ToUpperInvariant()).ToList();
    }

    protected abstract string Read(string source);                       // steps that subclasses must define
    protected abstract IEnumerable<string> Parse(string raw);
    protected virtual bool IsValid(string row) => row != "";             // a hook with a default
}

public class CsvImporter : Importer
{
    protected override string Read(string source) => source;
    protected override IEnumerable<string> Parse(string raw) => raw.Split(',');
}

public class StrictCsvImporter : CsvImporter
{
    protected override bool IsValid(string row) => row.Length >= 3;     // overrides only the hook
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine(string.Join("|", new CsvImporter().Import("ab,,cde,f")));
        Console.WriteLine(string.Join("|", new StrictCsvImporter().Import("ab,,cde,f")));
    }
}
```

```python
from abc import ABC, abstractmethod


class Importer(ABC):
    def import_(self, source: str) -> list[str]:
        # the skeleton: Python does not forbid overriding it, only convention does
        raw = self.read(source)
        rows = self.parse(raw)
        return [r.upper() for r in rows if self.is_valid(r)]

    @abstractmethod
    def read(self, source: str) -> str: ...      # steps that subclasses must define

    @abstractmethod
    def parse(self, raw: str) -> list[str]: ...

    def is_valid(self, row: str) -> bool:        # a hook with a default
        return row != ""


class CsvImporter(Importer):
    def read(self, source: str) -> str:
        return source

    def parse(self, raw: str) -> list[str]:
        return raw.split(",")


class StrictCsvImporter(CsvImporter):
    def is_valid(self, row: str) -> bool:        # overrides only the hook
        return len(row) >= 3


print("|".join(CsvImporter().import_("ab,,cde,f")))
print("|".join(StrictCsvImporter().import_("ab,,cde,f")))
```

```text
AB|CDE|F
CDE
```

In C# the skeleton method is not virtual, so a subclass cannot break the order of steps; in Python overriding cannot be forbidden — only agreed upon. The same principle is in `unittest`: `setUp`, the test and `tearDown` are called in the order set by the base.

## Common beginner mistakes

- ❌ A big `switch` on a type instead of Strategy → ✅ move the branches into objects or functions.
- ❌ Subscribing to an event and never unsubscribing → ✅ unsubscribe when the subscriber is no longer needed.
- ❌ An `Undo` command that "computes the inverse action" when it is ambiguous → ✅ save the previous state and restore it.
- ❌ A `switch` on the state in every method when there are more than three states → ✅ State or a transition table.
- ❌ A Template Method with a dozen abstract steps → ✅ keep 2–3 steps and hooks, the rest through Strategy.

## An analogy: a taxi dispatch

A dispatcher picks a way to calculate the price — by the meter or by a tariff (a strategy). Mailing subscribers receive a message without knowing each other (an observer). A ride request is a slip that can be postponed, repeated or cancelled (a command). An order passes the stages "accepted → on the way → finished" and from "finished" there is no return (a state). The order "accept the request → find a car → confirm" is the same for all services and only steps differ (a template method).

```mermaid
stateDiagram-v2
    [*] --> new
    new --> paid: pay
    new --> cancelled: cancel
    paid --> shipped: ship
    paid --> cancelled: cancel
    shipped --> [*]
    cancelled --> [*]
```

## A scenario: shipping cost and the order life cycle

`Standard` and `Express` are shipping strategies with the common interface `Shipping`. `OrderEvents` broadcasts an event to subscribers. `AddItem` is a command with the methods `do` and `undo`. The transitions of `Doc` are in the table `TRANSITIONS`. `Importer.run` is a template method and `CsvImporter` defines the steps. The script `behavioral.py` uses only the standard library (Python 3.13):

```python
from abc import ABC, abstractmethod

# Strategy: interchangeable shipping-cost algorithms.
class Shipping(ABC):
    @abstractmethod
    def cost(self, weight_kg: float) -> float: ...
class Standard(Shipping):
    def cost(self, w): return 5.0 + 1.0 * w
class Express(Shipping):
    def cost(self, w): return 12.0 + 2.5 * w
class Order:
    def __init__(self, weight, shipping: Shipping): self.weight, self.shipping = weight, shipping
    def shipping_cost(self): return self.shipping.cost(self.weight)
o = Order(2, Standard())
print("standard:", o.shipping_cost())
o.shipping = Express()          # swap at runtime
print("express:", o.shipping_cost())

# Observer: subscribers are told about a fact without being known by the subject.
class OrderEvents:
    def __init__(self): self._subs = []
    def subscribe(self, fn): self._subs.append(fn)
    def unsubscribe(self, fn): self._subs.remove(fn)
    def publish(self, order_id):
        for fn in list(self._subs):      # copy: handlers may unsubscribe
            fn(order_id)
events, sent = OrderEvents(), []
email = lambda oid: sent.append(f"email {oid}")
audit = lambda oid: sent.append(f"audit {oid}")
events.subscribe(email); events.subscribe(audit)
events.publish(1)
events.unsubscribe(email)
events.publish(2)
print("observer:", sent)

# Command: an action as an object that can be queued and undone.
class Cart:
    def __init__(self): self.items = []
class AddItem:
    def __init__(self, cart, item): self.cart, self.item = cart, item
    def do(self): self.cart.items.append(self.item)
    def undo(self): self.cart.items.remove(self.item)
cart, history = Cart(), []
for item in ("pen", "ink"):
    cmd = AddItem(cart, item); cmd.do(); history.append(cmd)
print("after adds:", cart.items)
history.pop().undo()
print("after undo:", cart.items)

# State: allowed transitions live in a table, not in nested ifs.
TRANSITIONS = {"new": {"pay": "paid", "cancel": "cancelled"},
               "paid": {"ship": "shipped", "cancel": "cancelled"},
               "shipped": {}, "cancelled": {}}
class Doc:
    def __init__(self): self.state = "new"
    def apply(self, action):
        nxt = TRANSITIONS[self.state].get(action)
        if nxt is None:
            raise ValueError(f"cannot {action} in state {self.state}")
        self.state = nxt
d = Doc(); d.apply("pay"); d.apply("ship")
print("state:", d.state)
try: d.apply("cancel")
except ValueError as e: print("rejected:", e)

# Template method: fixed skeleton, variable steps.
class Importer(ABC):
    def run(self, raw):
        rows = self.parse(raw)
        good = [r for r in rows if self.valid(r)]
        return self.save(good)
    @abstractmethod
    def parse(self, raw): ...
    def valid(self, row): return bool(row)
    def save(self, rows): return len(rows)
class CsvImporter(Importer):
    def parse(self, raw): return [l.split(",") for l in raw.splitlines()]
    def valid(self, row): return len(row) == 2
print("template:", CsvImporter().run("a,1\nbroken\nb,2"))
```

```text
standard: 7.0
express: 17.0
observer: ['email 1', 'audit 1', 'audit 2']
after adds: ['pen', 'ink']
after undo: ['pen']
state: shipped
rejected: cannot cancel in state shipped
template: 2
```

### Walkthrough

- The strategy: `Order` knows no formulas; a weight of 2 kg gives `7.0` with standard delivery and `17.0` after switching to `Express` without recreating the order. A new tariff is a new class and not a new `if` branch.
- The observer: after `unsubscribe(email)` the second event reached only the audit (`audit 2`) and the event source knows nothing about subscribers. The loop runs over a copy of the list (`list(self._subs)`), otherwise a handler that unsubscribed during broadcast would make a neighbor skipped.
- The command: each action keeps both the application and the undo so `history.pop().undo()` returned the cart to `['pen']`. The history of commands is the basis of undo and an operation log.
- The state: the path `new → paid → shipped` passes and `cancel` from `shipped` is rejected with a clear message. Allowed transitions are visible in one table. The template method: `run` fixes the order "parse → filter → save" and `CsvImporter` defines `parse` and `valid`; the row `broken` was dropped and 2 were saved.

## When to use what

| Pattern | Suits | Does not suit, better |
|---|---|---|
| a strategy | several interchangeable algorithms | one algorithm: just a function |
| an observer | an unknown number of event receivers | one receiver: a direct call |
| a command | queue, undo, an action log | the action is simple and not undone |
| a state | behavior depends on status, many transitions | two statuses: a flag suffices |
| a template method | a common skeleton, different steps | steps are entirely different: composition |

Comparison: in languages with first-class functions a strategy often reduces to passing a function and an observer to a list of handlers or a language event. For distributed notifications a message broker is used instead of an observer ([system-design](../../../system-design/modules/08-messaging-and-events/basics.en.md)). A template method relies on inheritance and a strategy on composition; prefer the latter by default.

## Try it yourself

1. Remove `list(...)` in `publish` and unsubscribe a handler inside the handler itself. What happens to the neighboring subscriber?
2. Call `undo` for two commands in a row and then `history.pop()` once more. What results?
3. How can the status `returned` be added after `shipped`?

<details>
<summary>Answers</summary>

1. The neighboring handler is skipped: the list changes during traversal and in the checking run after `h1` the second handler `h2` was not called (the log has only `h1`).
2. After the second undo the cart is empty and the third `history.pop()` on an empty list raises `IndexError`. Before undo, check that the history is not empty.
3. Add `"returned": {}` to the table and the transition `"return": "returned"` to the state `shipped`; the rest of the code does not change.

</details>

## Summary

- A strategy replaces branching with an object that can be swapped.
- An observer decouples the source from receivers; iterate subscribers over a copy.
- A command turns an action into data: a queue, history, undo.
- A state and a transition table protect from invalid statuses.
- A template method fixes the order of steps but ties to inheritance.

**Next:** the remaining behavioral patterns — chain of responsibility, mediator, iterator, visitor and others — are in the module [Behavioral patterns, part 2](../06-behavioral-patterns-2/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — Strategy and State, events, undo, choosing a pattern
- Before: [04 · Structural patterns](../04-structural-patterns/basics.en.md), [01 · SOLID](../01-solid/basics.en.md)
- Next module: [06 · Behavioural GoF patterns, part 2](../06-behavioral-patterns-2/overview.en.md)
- In C#: [OOP basics](../../../csharp/modules/04-oop-basics/basics.en.md)

## Sources

- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [Events — C# programming guide](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/events/)
- [sorted — Python built-in functions](https://docs.python.org/3/library/functions.html#sorted)
- [abc — Abstract Base Classes](https://docs.python.org/3/library/abc.html)
