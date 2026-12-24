---
title: "SOLID: basics"
lang: en
track: software-design
kind: module
doc: basics
slug: 01-solid
part: 1
tags: [solid,srp,ocp,lsp,isp,dip,design-principles]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: draft
updated: 2026-12-24
---

# SOLID: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Code lives longer than it seems and is changed almost all the time. The SOLID principles answer the question "what makes change expensive": a class with several reasons to change, a `switch` extended for every new kind, a subclass that breaks the caller, an interface with extra methods, a dependency on a concrete class. The module analyzes the five principles on bad and good examples in C# and Python and in a through scenario shows all five at once on an order checkout service: before and after, and what has to change on a new requirement. The running example of the track is the orders of an online shop. Classes, inheritance and interfaces (abstract classes) of any language are the prerequisite — for example from the [Python track](../../../python/modules/05-oop/basics.en.md) or [C#](../../../csharp/overview.en.md).

By the end of the module the reader can:

- name the five SOLID principles and the violation symptom of each;
- split a class into parts with one reason to change;
- add new kinds of discounts and channels without editing existing code;
- replace dependencies with doubles in tests;
- understand when principles lead to excessive complexity.

## How the code was verified

All fragments were run: C# on .NET 11 (C# 15), Python on 3.15; the outputs are copied from the runs. For each principle a **bad** version with its symptom and a **good** version are shown, in C# and in Python. The code in the document is exactly what was run (for C# only a namespace declaration was added to each fragment).

## Why the principles exist

Code lives longer than it seems and is **changed** almost all the time. SOLID answers "what makes change expensive": a class with several reasons to change, a `switch` edited for every new kind, a subclass that breaks the caller, a dependency on a concrete database in business rules.

| Principle | In one phrase | Violation symptom |
|---|---|---|
| **S**ingle responsibility | a class has one reason to change | editing the report breaks the calculation, a thousand-line class |
| **O**pen–closed | extend without editing proven code | a `switch` on type that is edited every time |
| **L**iskov substitution | a subclass replaces its parent without breaking expectations | `NotSupportedException`, type checks in the caller |
| **I**nterface segregation | narrow interfaces for client roles | empty or throwing methods in an implementation |
| **D**ependency inversion | depend on abstractions, not on details | `new` of a concrete class in business logic, tests without substitution |

## S — one reason to change

The `Invoice` class below calculates the total, formats text, saves and sends: four reasons to change, the calculation rule, the format, the storage and the delivery channel.
```csharp
public class Invoice
{
    public List<(string Name, decimal Price, int Qty)> Lines { get; } = new();

    public decimal Total() => Lines.Sum(l => l.Price * l.Qty);

    // Formatting, persistence and notification live here too: four reasons to change this class.
    public string ToText() =>
        string.Join("\n", Lines.Select(l => $"{l.Name} x{l.Qty} = {l.Price * l.Qty:0.00}")) + $"\nTOTAL {Total():0.00}";

    public void Save(TextWriter storage) => storage.WriteLine(ToText());

    public void Send(string email) => Console.WriteLine($"mail to {email}: invoice, total {Total():0.00}");
}

public static class Demo
{
    public static void Run()
    {
        var invoice = new Invoice();
        invoice.Lines.Add(("Book", 12.5m, 2));
        invoice.Lines.Add(("Pen", 1.2m, 5));
        Console.WriteLine(invoice.ToText());
        invoice.Send("ann@example.com");
    }
}
```

```python
class Invoice:
    def __init__(self):
        self.lines = []                                  # (name, price, qty)

    def total(self):
        return sum(price * qty for _, price, qty in self.lines)

    # Formatting, persistence and notification live here too: four reasons to change this class.
    def to_text(self):
        rows = [f"{n} x{q} = {p * q:.2f}" for n, p, q in self.lines]
        return "\n".join(rows) + f"\nTOTAL {self.total():.2f}"

    def save(self, storage):
        storage.append(self.to_text())

    def send(self, email):
        print(f"mail to {email}: invoice, total {self.total():.2f}")


invoice = Invoice()
invoice.lines += [("Book", 12.5, 2), ("Pen", 1.2, 5)]
print(invoice.to_text())
invoice.send("ann@example.com")
```

```text
Book x2 = 25.00
Pen x5 = 6.00
TOTAL 31.00
mail to ann@example.com: invoice, total 31.00
```

Let us split the responsibilities: the invoice holds data and calculates the total (the business rule), formatting and notification are separate classes:
```csharp
// Each class has one reason to change.
public record Line(string Name, decimal Price, int Qty);

public class Invoice
{
    public List<Line> Lines { get; } = new();
    public decimal Total() => Lines.Sum(l => l.Price * l.Qty);          // business rule
}

public class InvoiceTextFormatter                                        // presentation
{
    public string Format(Invoice invoice) =>
        string.Join("\n", invoice.Lines.Select(l => $"{l.Name} x{l.Qty} = {l.Price * l.Qty:0.00}"))
        + $"\nTOTAL {invoice.Total():0.00}";
}

public interface IInvoiceNotifier { void Notify(string email, Invoice invoice); }

public class ConsoleNotifier : IInvoiceNotifier                          // delivery
{
    public void Notify(string email, Invoice invoice) =>
        Console.WriteLine($"mail to {email}: invoice, total {invoice.Total():0.00}");
}

public static class Demo
{
    public static void Run()
    {
        var invoice = new Invoice();
        invoice.Lines.Add(new Line("Book", 12.5m, 2));
        invoice.Lines.Add(new Line("Pen", 1.2m, 5));
        Console.WriteLine(new InvoiceTextFormatter().Format(invoice));
        new ConsoleNotifier().Notify("ann@example.com", invoice);
    }
}
```

```python
from dataclasses import dataclass, field
from typing import Protocol


@dataclass(frozen=True)
class Line:
    name: str
    price: float
    qty: int


@dataclass
class Invoice:                                           # business rule
    lines: list[Line] = field(default_factory=list)

    def total(self) -> float:
        return sum(l.price * l.qty for l in self.lines)


def format_text(invoice: Invoice) -> str:                # presentation
    rows = [f"{l.name} x{l.qty} = {l.price * l.qty:.2f}" for l in invoice.lines]
    return "\n".join(rows) + f"\nTOTAL {invoice.total():.2f}"


class Notifier(Protocol):
    def notify(self, email: str, invoice: Invoice) -> None: ...


class ConsoleNotifier:                                   # delivery
    def notify(self, email: str, invoice: Invoice) -> None:
        print(f"mail to {email}: invoice, total {invoice.total():.2f}")


invoice = Invoice([Line("Book", 12.5, 2), Line("Pen", 1.2, 5)])
print(format_text(invoice))
ConsoleNotifier().notify("ann@example.com", invoice)
```

```text
Book x2 = 25.00
Pen x5 = 6.00
TOTAL 31.00
mail to ann@example.com: invoice, total 31.00
```

The behaviour is the same, but now changing the letter format does not touch the calculation, and the calculation is tested without formatting and mail. Robert Martin's modern formulation: a module answers to **one actor** (one group of people who demand changes: accounting, marketing, administrators), not "does one thing".

## O — open for extension, closed for modification

Every new customer type needs an edit of the method, and with it a re-check of all the old branches:
```csharp
public enum CustomerType { Regular, Vip, Student }

public class PriceCalculator
{
    // Every new customer type means editing this method (and re-testing all of it).
    public decimal Final(CustomerType type, decimal amount) => type switch
    {
        CustomerType.Regular => amount,
        CustomerType.Vip => amount * 0.8m,
        CustomerType.Student => amount * 0.9m,
        _ => throw new ArgumentOutOfRangeException(nameof(type)),
    };
}

public static class Demo
{
    public static void Run()
    {
        var calc = new PriceCalculator();
        foreach (var type in Enum.GetValues<CustomerType>())
            Console.WriteLine($"{type}: {calc.Final(type, 100m):0.00}");
    }
}
```

```python
from enum import Enum


class CustomerType(Enum):
    REGULAR = "regular"
    VIP = "vip"
    STUDENT = "student"


def final_price(kind: CustomerType, amount: float) -> float:
    # Every new customer type means editing this function (and re-testing all of it).
    if kind is CustomerType.REGULAR:
        return amount
    if kind is CustomerType.VIP:
        return amount * 0.8
    if kind is CustomerType.STUDENT:
        return amount * 0.9
    raise ValueError(kind)


for kind in CustomerType:
    print(f"{kind.name}: {final_price(kind, 100):.2f}")
```

```text
Regular: 100.00
Vip: 80.00
Student: 90.00
```

Let us put the discount rule behind an abstraction: a new rule is a new class (or function), the calculator does not change:
```csharp
public interface IDiscount { decimal Apply(decimal amount); }

public class NoDiscount : IDiscount { public decimal Apply(decimal amount) => amount; }
public class VipDiscount : IDiscount { public decimal Apply(decimal amount) => amount * 0.8m; }
public class StudentDiscount : IDiscount { public decimal Apply(decimal amount) => amount * 0.9m; }

// A new rule is a new class: PriceCalculator is closed for modification.
public class SeasonalDiscount : IDiscount { public decimal Apply(decimal amount) => amount - 5m; }

public class PriceCalculator
{
    public decimal Final(IDiscount discount, decimal amount) => discount.Apply(amount);
}

public static class Demo
{
    public static void Run()
    {
        var calc = new PriceCalculator();
        IDiscount[] rules = { new NoDiscount(), new VipDiscount(), new StudentDiscount(), new SeasonalDiscount() };
        foreach (var rule in rules)
            Console.WriteLine($"{rule.GetType().Name}: {calc.Final(rule, 100m):0.00}");
    }
}
```

```python
from typing import Callable

Discount = Callable[[float], float]

# A rule is just a function: a new rule is a new entry, final_price is closed for modification.
rules: dict[str, Discount] = {
    "regular": lambda amount: amount,
    "vip": lambda amount: amount * 0.8,
    "student": lambda amount: amount * 0.9,
}
rules["seasonal"] = lambda amount: amount - 5          # added without touching the code above


def final_price(rule: Discount, amount: float) -> float:
    return rule(amount)


for name, rule in rules.items():
    print(f"{name}: {final_price(rule, 100):.2f}")
```

```text
NoDiscount: 100.00
VipDiscount: 80.00
StudentDiscount: 90.00
SeasonalDiscount: 95.00
```

The `SeasonalDiscount` rule was added without editing `PriceCalculator`. This is [Strategy](../05-behavioral-patterns-1/basics.en.md): polymorphism instead of conditional branches. In Python the role of a strategy is often played by a plain function.

## L — a subclass replaces its parent

`Square` "is a" rectangle in geometry but not in behaviour: setting one side changes the other, and code written for `Rectangle` breaks:
```csharp
public class Rectangle
{
    public virtual int Width { get; set; }
    public virtual int Height { get; set; }
    public int Area => Width * Height;
}

// A square "is a" rectangle in geometry, but not in behaviour: setting one side changes the other.
public class Square : Rectangle
{
    public override int Width { get => base.Width; set { base.Width = value; base.Height = value; } }
    public override int Height { get => base.Height; set { base.Width = value; base.Height = value; } }
}

public static class Demo
{
    // Written against Rectangle and correct for every Rectangle...
    static int StretchToTen(Rectangle r) { r.Width = 10; r.Height = 5; return r.Area; }

    public static void Run()
    {
        Console.WriteLine($"Rectangle: {StretchToTen(new Rectangle())}");   // 50
        Console.WriteLine($"Square:    {StretchToTen(new Square())}");      // 25, the contract is broken
    }
}
```

```python
class Rectangle:
    def __init__(self, width, height):
        self._w, self._h = width, height

    width = property(lambda s: s._w, lambda s, v: setattr(s, "_w", v))
    height = property(lambda s: s._h, lambda s, v: setattr(s, "_h", v))

    def area(self):
        return self.width * self.height


class Square(Rectangle):                                  # setting one side changes the other
    def __init__(self, side):
        super().__init__(side, side)

    width = property(lambda s: s._w, lambda s, v: (setattr(s, "_w", v), setattr(s, "_h", v)))
    height = property(lambda s: s._h, lambda s, v: (setattr(s, "_w", v), setattr(s, "_h", v)))


def stretch_to_ten(r: Rectangle) -> int:                  # correct for every Rectangle...
    r.width = 10
    r.height = 5
    return r.area()


print("Rectangle:", stretch_to_ten(Rectangle(1, 1)))      # 50
print("Square:   ", stretch_to_ten(Square(1)))            # 25, the contract is broken
```

```text
Rectangle: 50
Square:    25
```

The problem is not syntax but the contract: in `Rectangle` the sides are independent, in `Square` they are not. The fix is not to inherit what you cannot keep; only what both shapes guarantee stays shared (the area):
```csharp
// Do not inherit behaviour you cannot keep: share only what both really guarantee.
public interface IShape { int Area { get; } }

public record Rectangle(int Width, int Height) : IShape
{
    public int Area => Width * Height;
}

public record Square(int Side) : IShape
{
    public int Area => Side * Side;
}

public static class Demo
{
    public static void Run()
    {
        IShape[] shapes = { new Rectangle(10, 5), new Square(5) };
        foreach (var shape in shapes)
            Console.WriteLine($"{shape}: area {shape.Area}");
        // To "stretch" a shape you create a new one: with Rectangle and Square that is explicit.
        Console.WriteLine(new Rectangle(10, 5) with { Width = 20 });
    }
}
```

```python
from dataclasses import dataclass, replace
from typing import Protocol


class Shape(Protocol):
    def area(self) -> int: ...


@dataclass(frozen=True)
class Rectangle:
    width: int
    height: int

    def area(self) -> int:
        return self.width * self.height


@dataclass(frozen=True)
class Square:
    side: int

    def area(self) -> int:
        return self.side * self.side


shapes: list[Shape] = [Rectangle(10, 5), Square(5)]
for shape in shapes:
    print(shape, "area", shape.area())
print(replace(Rectangle(10, 5), width=20))                # "stretching" creates a new value
```

```text
Rectangle { Width = 10, Height = 5, Area = 50 }: area 50
Square { Side = 5, Area = 25 }: area 25
Rectangle { Width = 20, Height = 5, Area = 100 }
```

## I — narrow interfaces

One "fat" interface forces a simple device to pretend it can do everything, and the error shows up only at run time:
```csharp
// One fat interface: every implementer must support everything.
public interface IMultiFunctionDevice
{
    void Print(string document);
    void Scan(string document);
    void Fax(string document);
}

public class OfficeMachine : IMultiFunctionDevice
{
    public void Print(string d) => Console.WriteLine($"print {d}");
    public void Scan(string d) => Console.WriteLine($"scan {d}");
    public void Fax(string d) => Console.WriteLine($"fax {d}");
}

public class CheapPrinter : IMultiFunctionDevice
{
    public void Print(string d) => Console.WriteLine($"print {d}");
    public void Scan(string d) => throw new NotSupportedException();   // forced to lie
    public void Fax(string d) => throw new NotSupportedException();
}

public static class Demo
{
    public static void Run()
    {
        IMultiFunctionDevice device = new CheapPrinter();
        device.Print("report");
        try { device.Scan("report"); }
        catch (NotSupportedException) { Console.WriteLine("scan: NotSupportedException at run time"); }
    }
}
```

```python
from abc import ABC, abstractmethod


class MultiFunctionDevice(ABC):                           # one fat interface
    @abstractmethod
    def print_doc(self, doc): ...

    @abstractmethod
    def scan(self, doc): ...

    @abstractmethod
    def fax(self, doc): ...


class CheapPrinter(MultiFunctionDevice):
    def print_doc(self, doc):
        print("print", doc)

    def scan(self, doc):
        raise NotImplementedError                         # forced to lie

    def fax(self, doc):
        raise NotImplementedError


device = CheapPrinter()
device.print_doc("report")
try:
    device.scan("report")
except NotImplementedError:
    print("scan: NotImplementedError at run time")
```

```text
print report
scan: NotSupportedException at run time
```

Let us split the interface into roles: a client depends only on what it uses, and an invalid call does not compile (in Python a static checker finds it):
```csharp
// Small role interfaces: a client depends only on what it uses.
public interface IPrinter { void Print(string document); }
public interface IScanner { void Scan(string document); }
public interface IFax { void Fax(string document); }

public class CheapPrinter : IPrinter
{
    public void Print(string d) => Console.WriteLine($"print {d}");
}

public class OfficeMachine : IPrinter, IScanner, IFax
{
    public void Print(string d) => Console.WriteLine($"print {d}");
    public void Scan(string d) => Console.WriteLine($"scan {d}");
    public void Fax(string d) => Console.WriteLine($"fax {d}");
}

public static class Demo
{
    static void Archive(IScanner scanner, string doc) => scanner.Scan(doc);     // needs only scanning

    public static void Run()
    {
        new CheapPrinter().Print("report");
        var machine = new OfficeMachine();
        machine.Print("report");
        Archive(machine, "contract");
        // Archive(new CheapPrinter(), "x");   // does not compile: a printer cannot scan
    }
}
```

```python
from typing import Protocol


class Printer(Protocol):
    def print_doc(self, doc: str) -> None: ...


class Scanner(Protocol):
    def scan(self, doc: str) -> None: ...


class CheapPrinter:                                       # only what it can do
    def print_doc(self, doc: str) -> None:
        print("print", doc)


class OfficeMachine:
    def print_doc(self, doc: str) -> None:
        print("print", doc)

    def scan(self, doc: str) -> None:
        print("scan", doc)


def archive(scanner: Scanner, doc: str) -> None:          # needs only scanning
    scanner.scan(doc)


CheapPrinter().print_doc("report")
machine = OfficeMachine()
machine.print_doc("report")
archive(machine, "contract")
# archive(CheapPrinter(), "x")   # a static checker such as mypy rejects this call
```

```text
print report
print report
scan contract
```

## D — depend on abstractions

The order service creates the mail sender itself: business logic is tied to a concrete technology and there is nothing to substitute in a test:
```csharp
public class SmtpSender
{
    public void Send(string to, string text) => Console.WriteLine($"SMTP -> {to}: {text}");
}

public class OrderService
{
    private readonly SmtpSender _sender = new();          // high-level policy creates a low-level detail

    public void Place(string customerEmail) => _sender.Send(customerEmail, "order accepted");
}

public static class Demo
{
    public static void Run()
    {
        new OrderService().Place("ann@example.com");
        // To test Place without sending real mail we have no seam: SmtpSender is hard-wired.
    }
}
```

```python
class SmtpSender:
    def send(self, to, text):
        print(f"SMTP -> {to}: {text}")


class OrderService:
    def __init__(self):
        self._sender = SmtpSender()                       # high-level policy creates a low-level detail

    def place(self, email):
        self._sender.send(email, "order accepted")


OrderService().place("ann@example.com")
# To test place() without real mail we would have to patch SmtpSender globally.
```

```text
SMTP -> ann@example.com: order accepted
```

The service receives an abstraction from outside (dependency injection), and the concrete implementation is chosen where the application is assembled; a double is substituted in a test:
```csharp
public interface IMessageSender { void Send(string to, string text); }

public class SmtpSender : IMessageSender
{
    public void Send(string to, string text) => Console.WriteLine($"SMTP -> {to}: {text}");
}

public class OrderService
{
    private readonly IMessageSender _sender;
    public OrderService(IMessageSender sender) => _sender = sender;     // depends on an abstraction

    public void Place(string customerEmail) => _sender.Send(customerEmail, "order accepted");
}

public class FakeSender : IMessageSender                                 // a test double
{
    public List<string> Sent { get; } = new();
    public void Send(string to, string text) => Sent.Add($"{to}: {text}");
}

public static class Demo
{
    public static void Run()
    {
        new OrderService(new SmtpSender()).Place("ann@example.com");     // production wiring
        var fake = new FakeSender();
        new OrderService(fake).Place("bob@example.com");                 // test wiring
        Console.WriteLine($"fake recorded: {string.Join("; ", fake.Sent)}");
    }
}
```

```python
from typing import Protocol


class MessageSender(Protocol):
    def send(self, to: str, text: str) -> None: ...


class SmtpSender:
    def send(self, to: str, text: str) -> None:
        print(f"SMTP -> {to}: {text}")


class FakeSender:                                         # a test double
    def __init__(self):
        self.sent = []

    def send(self, to: str, text: str) -> None:
        self.sent.append(f"{to}: {text}")


class OrderService:
    def __init__(self, sender: MessageSender):            # depends on an abstraction
        self._sender = sender

    def place(self, email: str) -> None:
        self._sender.send(email, "order accepted")


OrderService(SmtpSender()).place("ann@example.com")       # production wiring
fake = FakeSender()
OrderService(fake).place("bob@example.com")               # test wiring
print("fake recorded:", "; ".join(fake.sent))
```

```text
SMTP -> ann@example.com: order accepted
fake recorded: bob@example.com: order accepted
```

Note the difference: **dependency inversion** is a principle (the high level owns the abstraction, details adapt to it), **dependency injection** is a technique, a **DI container** is a tool.

## Common beginner mistakes

- ❌ Reading S as "one method in a class" → ✅ one reason to change, one group of interested people.
- ❌ An interface per class "for SOLID" → ✅ an abstraction where there is a second implementation or a substitution is needed.
- ❌ Solving an LSP problem with type checks in the caller → ✅ fix the hierarchy or the contract.
- ❌ Thinking DIP means using a DI container → ✅ the direction of dependencies is what matters.
- ❌ Applying every principle to a twenty-line script → ✅ principles matter where the code will be changed.

## An analogy: a restaurant kitchen

If one cook at once takes orders, cooks, counts discounts and phones clients any change (a new discount, a new way of contact) requires interfering in their work and risks spoiling the rest. If everyone has their own role and cooks are interchangeable by a common "working interface" (take ingredients, return a dish) then a new cook can be added without rebuilding the kitchen. SOLID principles are the separation of roles, an agreement about what can be expected of a replacement and narrow interfaces between them.

```mermaid
classDiagram
    class OrderService {
        +checkout(items)
    }
    class Discount {
        <<interface>>
        +apply(total)
    }
    class Notifier {
        <<interface>>
        +send(total)
    }
    OrderService --> Discount
    OrderService --> Notifier
    Discount <|-- NoDiscount
    Discount <|-- VipDiscount
    Discount <|-- StudentDiscount
    Notifier <|-- EmailNotifier
    Notifier <|-- SmsNotifier
    Notifier <|-- PushNotifier
```

## A scenario: order checkout before and after

`OrderServiceBefore` computes the total, applies a discount by customer kind and forms a message by channel: three reasons for change, two `if` chains. `OrderService` after the split gets a discount and a notifier from outside; the concrete `VipDiscount`, `SmsNotifier` implement common interfaces. Then a student discount and a push channel are added to the project and in a test a double is substituted for a real channel. The example here is in Python; the same techniques in C# are analyzed in the sections below. The script `solid.py` uses only the standard library (Python 3.13):

```python
from abc import ABC, abstractmethod
from dataclasses import dataclass

# ---- Before: one class, one switch, concrete dependencies ----
class OrderServiceBefore:
    def checkout(self, items, customer_kind, channel):
        total = sum(q * p for q, p in items)
        if customer_kind == "regular":
            total *= 1.0
        elif customer_kind == "vip":
            total = round(total * 0.9, 2)
        else:
            raise ValueError(customer_kind)
        if channel == "email":
            message = f"email: your total is {total:.2f}"
        elif channel == "sms":
            message = f"sms: total {total:.2f}"
        else:
            raise ValueError(channel)
        return total, message

# ---- After: each reason to change lives in its own place ----
class Discount(ABC):
    @abstractmethod
    def apply(self, total: float) -> float: ...

class NoDiscount(Discount):
    def apply(self, total): return total

class VipDiscount(Discount):
    def apply(self, total): return round(total * 0.9, 2)

class Notifier(ABC):
    @abstractmethod
    def send(self, total: float) -> str: ...

class EmailNotifier(Notifier):
    def send(self, total): return f"email: your total is {total:.2f}"

class SmsNotifier(Notifier):
    def send(self, total): return f"sms: total {total:.2f}"

@dataclass
class OrderService:
    discount: Discount          # depend on abstractions, injected from outside (D)
    notifier: Notifier
    def checkout(self, items):
        total = self.discount.apply(sum(q * p for q, p in items))
        return total, self.notifier.send(total)

items = [(2, 12.5), (4, 1.5)]
print("before:", OrderServiceBefore().checkout(items, "vip", "sms"))
print("after: ", OrderService(VipDiscount(), SmsNotifier()).checkout(items))

# New requirement: a student discount and a push channel.
class StudentDiscount(Discount):
    def apply(self, total): return total * 0.8

class PushNotifier(Notifier):
    def send(self, total): return f"push: {total:.2f} to pay"

print("new kinds, no edits to OrderService:", OrderService(StudentDiscount(), PushNotifier()).checkout(items))

# Testing without real channels: a fake notifier (L: any Notifier is substitutable).
class FakeNotifier(Notifier):
    def __init__(self): self.sent = []
    def send(self, total):
        self.sent.append(total); return "ok"
fake = FakeNotifier()
OrderService(NoDiscount(), fake).checkout(items)
print("test double saw:", fake.sent)

# The symptom of the 'before' version: an unknown value fails inside a method that mixes concerns.
try:
    OrderServiceBefore().checkout(items, "student", "push")
except ValueError as e:
    print("before fails for a new kind:", e)
```

```text
before: (27.9, 'sms: total 27.90')
after:  (27.9, 'sms: total 27.90')
new kinds, no edits to OrderService: (24.8, 'push: 24.80 to pay')
test double saw: [31.0]
before fails for a new kind: student
```

### Walkthrough

- The first two lines show that the behavior is preserved: both before and after for a VIP customer and the SMS channel the result is `27.9` and the same message. A refactoring does not change the result but changes the price of the next edits.
- The principle S (one reason to change): discounts and channels are moved out of `OrderService`; it only assembles the order of calls. The principle O (open for extension, closed for modification): the line "new kinds" — adding `StudentDiscount` and `PushNotifier` required only new classes and `OrderService` did not change. In the "before" version the same request ended with the error `student` (the last line): the method would have to be edited and all the other branches rechecked.
- The principle D (depend on abstractions): `OrderService` knows only the interfaces `Discount` and `Notifier`, they are passed from outside, so in a test `FakeNotifier` is substituted — it recorded the total `[31.0]` without sending letters. The principle L: any implementation must behave as agreed; a discount returning a negative total or zero formally fits but breaks the caller's expectations (see "Try it yourself"). The principle I: interfaces are small — one method each, nobody has to implement extras.
- The price: instead of one class there are seven. For two kinds of discount and two channels "before" is simpler; the benefit appears when kinds keep being added and the code must be tested. Principles are not a goal but a way to make expected changes cheaper.

## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| a SOLID split | kinds of rules are added often, code is tested | two fixed variants, code does not change |
| one class with `if` | a prototype, rules do not change | the number of kinds grows, tests are written |
| functions instead of classes (a strategy as a function) | the language supports first-class functions | state and several methods are needed |
| a rules table (data) | business configures rules | logic is more complex than a value |
| the "Strategy" pattern ([module 06](../06-behavioral-patterns-2/basics.en.md)) | swapping an algorithm | one algorithm |

Comparison: SOLID is not a law but a set of heuristics about the price of changes. The same ideas in other wording: "high cohesion, loose coupling" ([core principles](../02-core-principles/basics.en.md)), dependency injection ([module 07](../07-dependency-injection/basics.en.md)) and their excessive use is in [anti-patterns](../12-anti-patterns/basics.en.md).

## Try it yourself

1. Create `Broken(Discount)` without the method `apply` and create an object. What happens?
2. Make a discount returning `-total` and call `checkout([(1, 10.0)])`. Which principle is violated?
3. How many places have to be edited for a new channel in the "before" and "after" versions?

<details>
<summary>Answers</summary>

1. `TypeError: Can't instantiate abstract class Broken without an implementation for abstract method 'apply'`: the interface checks the contract at object creation and not in the middle of an order.
2. `(-10.0, 'email: your total is -10.00')` is returned: the Liskov substitution principle (L) is violated. The signature matched but the contract "a discount does not increase and does not make the total negative" is violated; such conditions are written in documentation and checked by tests.
3. "Before": an edit of the existing method with `if` (a risk for the other branches). "After": a new notifier class and the place where it is connected; `OrderService` does not change.

</details>

## Summary

- SOLID is five heuristics about making expected changes cheap.
- One reason to change per class, extension through new classes, substitution by contract, narrow interfaces, dependence on abstractions.
- The benefit is in testability and in adding kinds without editing existing code.
- The price is more classes; for stable code a split is not needed.

**Next:** SOLID is a particular wording of general design principles: cohesion, coupling, DRY, KISS, YAGNI. They are analyzed in the module [Core principles](../02-core-principles/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — contracts, covariance, SOLID in Python
- Next module: [02 · Core design principles](../02-core-principles/overview.en.md)
- Patterns: [03 · Creational GoF patterns](../03-creational-patterns/overview.en.md)
- In C#: [Dependency injection](../../../csharp/modules/13-di-config-logging/basics.en.md)

## Sources

- [SOLID (Wikipedia)](https://en.wikipedia.org/wiki/SOLID)
- [Interfaces — C# language reference](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/interfaces)
- [typing.Protocol — Python documentation](https://docs.python.org/3/library/typing.html#typing.Protocol)
