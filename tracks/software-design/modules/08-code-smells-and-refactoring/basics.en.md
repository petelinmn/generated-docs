---
title: "Code smells and refactoring: basics"
lang: en
track: software-design
kind: module
doc: basics
slug: 08-code-smells-and-refactoring
part: 2
tags: [code-smells,refactoring,characterization-test,extract-method,primitive-obsession,technical-debt]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: draft
updated: 2026-12-24
---

# Code smells and refactoring: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Working code over time acquires "smells": a hundred-line method, an `if` on a type, bare numbers and strings instead of concepts, the same three parameters in every function. A smell is a sign and not an error. Refactoring is changing structure without changing behavior. The module analyzes four techniques: extract method, replace conditional with polymorphism, replace primitive with an object and a parameter object; the through scenario on an order invoice compares the "before" and "after" versions and shows that the result did not change. It builds on [module 01](../01-solid/basics.en.md) (responsibility and openness to extension) and [module 02](../02-core-principles/basics.en.md) (DRY, KISS).

By the end of the module the reader can:

- name a code smell and pick a refactoring technique;
- replace an `if` on a type with a set of classes with one method;
- wrap a primitive in an object that checks itself;
- make sure that behavior is preserved by comparing "before" and "after".

## How the code was verified

All fragments were run: C# — .NET 11 (C# 15), Python — 3.15; outputs are copied from the runs. The differences "4.00" and "4.0" are the number formats of the languages.

## Why refactoring is needed

Code is read far more often than written, and requirements change. If the design is not improved, every change gets more expensive. Smells hint where the design "stinks". Below are the most common smells and the technique that cures each.

| Smell | Sign | Technique |
|---|---|---|
| Long method | a method does several things, separator comments are needed | Extract Method |
| `switch` on a type | grows with every new variant | Replace Conditional with Polymorphism |
| Primitive obsession | money is a `decimal`, an email is a `string` | Replace Primitive with Object |
| Data clumps | the same 2–3 parameters travel together | Introduce Parameter Object |
| Feature envy | a method works more with another class's data | Move Method |
| Duplication | the same code in several places | Extract Method, pull up into a base |

## Extract Method — a long method

Three actions (counting, discount, formatting) are extracted into short methods, and the main method reads like a table of contents:
```csharp
public record Item(string Name, decimal Price, int Qty);

public static class Before
{
    public static string Receipt(List<Item> items, bool member)          // a long method doing three things
    {
        decimal total = 0;
        foreach (var i in items) total += i.Price * i.Qty;
        if (member) total *= 0.9m;
        var lines = new List<string>();
        foreach (var i in items) lines.Add($"{i.Name} x{i.Qty} = {i.Price * i.Qty:0.00}");
        lines.Add($"TOTAL {total:0.00}");
        return string.Join("\n", lines);
    }
}

public static class After
{
    public static string Receipt(List<Item> items, bool member) =>        // reads like a table of contents
        string.Join("\n", Lines(items).Append($"TOTAL {Total(items, member):0.00}"));

    private static decimal Subtotal(List<Item> items) => items.Sum(i => i.Price * i.Qty);
    private static decimal Total(List<Item> items, bool member) => member ? Subtotal(items) * 0.9m : Subtotal(items);
    private static IEnumerable<string> Lines(List<Item> items) => items.Select(i => $"{i.Name} x{i.Qty} = {i.Price * i.Qty:0.00}");
}

public static class Demo
{
    public static void Run()
    {
        var items = new List<Item> { new("pen", 1.5m, 4), new("book", 12m, 1) };
        Console.WriteLine(After.Receipt(items, member: true));
        Console.WriteLine($"same as before: {Before.Receipt(items, true) == After.Receipt(items, true)}");
    }
}
```

```python
def receipt_before(items, member):               # a long function doing three things
    total = 0
    for name, price, qty in items:
        total += price * qty
    if member:
        total *= 0.9
    lines = [f"{name} x{qty} = {price * qty:.2f}" for name, price, qty in items]
    lines.append(f"TOTAL {total:.2f}")
    return "\n".join(lines)


def subtotal(items):
    return sum(price * qty for _, price, qty in items)


def total(items, member):
    return subtotal(items) * 0.9 if member else subtotal(items)


def lines(items):
    return [f"{name} x{qty} = {price * qty:.2f}" for name, price, qty in items]


def receipt_after(items, member):                # reads like a table of contents
    return "\n".join([*lines(items), f"TOTAL {total(items, member):.2f}"])


items = [("pen", 1.5, 4), ("book", 12, 1)]
print(receipt_after(items, member=True))
print(f"same as before: {receipt_before(items, True) == receipt_after(items, True)}")
```

```text
pen x4 = 6.00
book x1 = 12.00
TOTAL 16.20
same as before: True
```

The last line shows the main property of refactoring: the result before and after is **the same**. The new methods are not for their number but so that a name explains the intent.

## Replace Conditional with Polymorphism — a `switch` on a type

A `switch` branch per payment method forces you to edit one function for every new method. Polymorphism moves each branch into its own class ([OCP](../01-solid/basics.en.md)):
```csharp
public static class Before
{
    public static decimal Fee(string type, decimal amount) => type switch      // grows with every new type
    {
        "card" => amount * 0.02m,
        "transfer" => 1m,
        "cash" => 0m,
        _ => throw new ArgumentException($"unknown {type}")
    };
}

public interface IPayment { decimal Fee(decimal amount); }
public class Card : IPayment { public decimal Fee(decimal amount) => amount * 0.02m; }
public class Transfer : IPayment { public decimal Fee(decimal amount) => 1m; }
public class Cash : IPayment { public decimal Fee(decimal amount) => 0m; }

public static class Demo
{
    public static void Run()
    {
        IPayment[] payments = [new Card(), new Transfer(), new Cash()];
        string[] names = ["card", "transfer", "cash"];
        for (int i = 0; i < payments.Length; i++)
            Console.WriteLine($"{names[i]}: {payments[i].Fee(200m)} (before: {Before.Fee(names[i], 200m)})");
    }
}
```

```python
def fee_before(kind: str, amount: float) -> float:   # grows with every new type
    if kind == "card":
        return amount * 0.02
    if kind == "transfer":
        return 1
    if kind == "cash":
        return 0
    raise ValueError(f"unknown {kind}")


class Card:
    def fee(self, amount): return amount * 0.02


class Transfer:
    def fee(self, amount): return 1


class Cash:
    def fee(self, amount): return 0


for name, payment in [("card", Card()), ("transfer", Transfer()), ("cash", Cash())]:
    print(f"{name}: {payment.fee(200)} (before: {fee_before(name, 200)})")
```

```text
card: 4.00 (before: 4.00)
transfer: 1 (before: 1)
cash: 0 (before: 0)
```

If there are two or three variants and they do not grow, a `switch` is simpler: polymorphism is justified when variants multiply or each has its own behaviour ([Strategy](../05-behavioral-patterns-1/overview.en.md), [State](../05-behavioral-patterns-1/overview.en.md)).

## Replace Primitive with Object — primitive obsession

Money is not just a number: it has a currency and rules. An email address is not any string. A small value object keeps the rule in one place and does not let you add euros to dollars:
```csharp
public record Money(decimal Amount, string Currency)         // instead of passing decimal and string separately
{
    public Money Add(Money other) =>
        Currency == other.Currency ? this with { Amount = Amount + other.Amount }
                                   : throw new InvalidOperationException($"cannot add {other.Currency} to {Currency}");
}

public record Email
{
    public string Value { get; }
    public Email(string value)
    {
        if (!value.Contains('@')) throw new ArgumentException($"not an email: {value}");   // validated once, at creation
        Value = value;
    }
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine(new Money(10, "EUR").Add(new Money(5, "EUR")));
        try { new Money(10, "EUR").Add(new Money(5, "USD")); }
        catch (InvalidOperationException e) { Console.WriteLine(e.Message); }
        try { _ = new Email("not-an-email"); }
        catch (ArgumentException e) { Console.WriteLine(e.Message); }
    }
}
```

```python
from dataclasses import dataclass


@dataclass(frozen=True)
class Money:                                     # instead of passing a number and a string separately
    amount: float
    currency: str

    def add(self, other: "Money") -> "Money":
        if self.currency != other.currency:
            raise ValueError(f"cannot add {other.currency} to {self.currency}")
        return Money(self.amount + other.amount, self.currency)


@dataclass(frozen=True)
class Email:
    value: str

    def __post_init__(self) -> None:
        if "@" not in self.value:
            raise ValueError(f"not an email: {self.value}")   # validated once, at creation


print(Money(10, "EUR").add(Money(5, "EUR")))
for action in (lambda: Money(10, "EUR").add(Money(5, "USD")), lambda: Email("not-an-email")):
    try:
        action()
    except ValueError as e:
        print(e)
```

```text
Money { Amount = 15, Currency = EUR }
cannot add USD to EUR
not an email: not-an-email
```

The check runs once at creation, and an object with an invalid value does not exist. The output differs in the format of `record` in C# and `dataclass` in Python.

## Introduce Parameter Object — data clumps

The pair "start, end" travels through ten methods. It is turned into an object, which also receives the shared rule (the end is not before the start):
```csharp
public record DateRange                                       // the data clump "from, to" becomes an object
{
    public DateOnly From { get; }
    public DateOnly To { get; }

    public DateRange(DateOnly from, DateOnly to)
    {
        if (to < from) throw new ArgumentException("end before start");   // the rule lives in one place
        (From, To) = (from, to);
    }

    public int Days => To.DayNumber - From.DayNumber + 1;
    public bool Contains(DateOnly day) => day >= From && day <= To;
}

public static class Demo
{
    // before: Report(DateOnly from, DateOnly to), Export(DateOnly from, DateOnly to), ... the pair travels everywhere
    public static string Report(DateRange range) => $"report for {range.Days} days";

    public static void Run()
    {
        var range = new DateRange(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 10));
        Console.WriteLine(Report(range));
        Console.WriteLine(range.Contains(new DateOnly(2026, 3, 5)));
        try { _ = new DateRange(new DateOnly(2026, 3, 10), new DateOnly(2026, 3, 1)); }
        catch (ArgumentException e) { Console.WriteLine(e.Message); }
    }
}
```

```python
from dataclasses import dataclass
from datetime import date


@dataclass(frozen=True)
class DateRange:                                 # the data clump "start, end" becomes an object
    start: date
    end: date

    def __post_init__(self) -> None:
        if self.end < self.start:
            raise ValueError("end before start")

    @property
    def days(self) -> int:
        return (self.end - self.start).days + 1

    def contains(self, day: date) -> bool:
        return self.start <= day <= self.end


# before: report(start, end), export(start, end), ... the pair travels everywhere
def report(r: DateRange) -> str:
    return f"report for {r.days} days"


r = DateRange(date(2026, 3, 1), date(2026, 3, 10))
print(report(r))
print(r.contains(date(2026, 3, 5)))
try:
    DateRange(date(2026, 3, 10), date(2026, 3, 1))
except ValueError as e:
    print(e)
```

```text
report for 10 days
True
end before start
```

The object received the methods `Days` and `Contains`: logic that used to be smeared across the callers now lives next to the data ([Tell, Don't Ask](../02-core-principles/basics.en.md)).

## Refactoring without losing behaviour

The main risk of refactoring is to change behaviour unnoticed. So first the current behaviour is pinned by a test, and only then the structure is changed (more in the [advanced theory](advanced.en.md#characterization-tests)). The short order: tests green → a small step → tests green → commit.

## Common beginner mistakes

- ❌ Refactoring without tests → ✅ pin the behaviour first.
- ❌ Combining refactoring with adding a feature in one commit → ✅ two separate steps.
- ❌ Renaming and moving everything at once → ✅ small steps.
- ❌ Extracting a method without giving it a good name → ✅ the name explains the intent.
- ❌ "Improving" code that does not get in the way → ✅ fix what you touch.

## An analogy: cleaning the kitchen

The kitchen cooks both before and after cleaning and the dishes are the same. Cleaning adds no new dishes: knives are sorted into drawers, spices are labeled and rare tools put away. So it is with refactoring: the outer behavior is the same, and changing the kitchen for a new menu (adding features) becomes easier. One cannot rearrange furniture and change recipes at once: otherwise it is unclear what spoiled the taste.

```mermaid
flowchart LR
    A[smell found] --> B[tests or comparison pass]
    B --> C[one small refactoring]
    C --> D{still the same result?}
    D -->|yes| E[commit]
    D -->|no| F[undo the step]
    E --> A
```

## A scenario: an order invoice before and after

`invoice_before` is the original function: a loop, a chain of `if` on the client kind, a bare currency string and an unused parameter `amount_cents`. After refactoring appear `Money` (primitive → an object that checks the currency), `Line` (a parameter object), the strategies `Retail` and `Wholesale` in the dictionary `PRICING` (conditional → polymorphism) and the function `subtotal` (an extracted method). The script compares the results of the two versions. `refactor.py` uses only the standard library (Python 3.13):

```python
from dataclasses import dataclass

# BEFORE: long method, type switch, primitives, data clump.
def invoice_before(items, kind, currency, amount_cents):
    total = 0
    for name, price, qty in items:
        total += price * qty
    if kind == "retail":
        total = total * 1.2
    elif kind == "wholesale":
        total = total * 0.9
    else:
        raise ValueError(kind)
    return f"{round(total, 2)} {currency}"

# AFTER: each smell removed by a small named refactoring.
@dataclass(frozen=True)
class Money:                                   # primitive -> object
    amount: float
    currency: str
    def __post_init__(self):
        if self.currency not in {"EUR", "USD"}:
            raise ValueError(f"bad currency {self.currency}")
    def __str__(self): return f"{round(self.amount, 2)} {self.currency}"

@dataclass(frozen=True)
class Line:                                    # parameter object
    name: str; price: float; qty: int
    def subtotal(self): return self.price * self.qty

class Retail:
    def apply(self, v): return v * 1.2         # conditional -> polymorphism
class Wholesale:
    def apply(self, v): return v * 0.9
PRICING = {"retail": Retail(), "wholesale": Wholesale()}

def subtotal(lines):                           # extract method
    return sum(l.subtotal() for l in lines)

def invoice(lines, kind, currency):
    if kind not in PRICING:
        raise ValueError(kind)
    return Money(PRICING[kind].apply(subtotal(lines)), currency)

raw = [("pen", 2.5, 4), ("ink", 10.0, 1)]
lines = [Line(*r) for r in raw]
for kind in ("retail", "wholesale"):
    before = invoice_before(raw, kind, "EUR", 0)
    after = str(invoice(lines, kind, "EUR"))
    print(kind, "| before:", before, "| after:", after, "| same:", before == after)

try: Money(1, "EU")
except ValueError as e: print("invalid money rejected:", e)
try: invoice(lines, "gift", "EUR")
except ValueError as e: print("unknown kind:", e)
```

```text
retail | before: 24.0 EUR | after: 24.0 EUR | same: True
wholesale | before: 18.0 EUR | after: 18.0 EUR | same: True
invalid money rejected: bad currency EU
unknown kind: gift
```

### Walkthrough

- The main thing is the first two lines of output: for `retail` and `wholesale` the old and new versions give the same result (`same: True`). This is the criterion of refactoring: behavior did not change. In practice it is ensured by tests and not by eyes.
- Extract method: `subtotal` names the step that was an anonymous loop and can be checked separately. A parameter object: `Line` replaced the triples `(name, price, qty)` and the order of fields can no longer be confused.
- Conditional → polymorphism: a new client kind is a new class in `PRICING` and not one more `elif` branch in the old function. But for two unchanging kinds the `if` chain could have remained: not every smell needs treatment.
- Primitive → object: `Money(1, "EU")` is rejected at once (`invalid money rejected`) while in the old version a wrong currency would reach the printing of the invoice. An unknown kind is now rejected at the beginning of the function (`unknown kind: gift`).

## When to use what

| Smell | Technique | Do not apply if |
|---|---|---|
| a long method | extract method | the extracted piece gets no meaningful name |
| an `if` on a type | polymorphism | there are two kinds and they do not change |
| bare numbers and strings | a value object | the value is used once |
| repeating groups of parameters | a parameter object | the group occurs in one place |

Comparison: refactoring differs from rewriting in that it goes in small steps and always leaves a working program. Tests are the safety net for this ([designing for testability](../14-designing-for-testability/basics.en.md)); in legacy code without tests one first writes tests that fix the current behavior (characterization tests). Automatic IDE tools are safer than manual edits.

## Try it yourself

1. Add a `gift` kind with price `0` only by adding a class. Does `invoice` need editing?
2. Try to assign `Money(1, "EUR").amount = 2`. What happens?
3. Compare `0.1 * 3` with a markup in both versions. Do the results differ?

<details>
<summary>Answers</summary>

1. No: a `class Gift` with the method `apply` and the entry `PRICING["gift"] = Gift()` suffices; the result is `0.0 USD`. This is the gain of polymorphism.
2. `FrozenInstanceError`: `frozen=True` forbids change; a value object is immutable.
3. No: both versions give `0.36 EUR` because rounding is the same. Refactoring must not change rounding either.

</details>

## Summary

- A smell is a reason to look closer and not an order to change; refactoring does not change behavior.
- Extract method, polymorphism, a value object and a parameter object are the four most frequent techniques.
- Every step is small and checked: by tests or by comparing "before" and "after".
- Refactoring and adding features are not mixed in one change.

**Next:** the code is put in order; how access to data is arranged — the repository, unit of work and other patterns — is in the module [Data access patterns](../09-data-access-patterns/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — the process, characterization tests, technical debt
- Before: [07 · Dependency injection](../07-dependency-injection/basics.en.md), [02 · Core design principles](../02-core-principles/basics.en.md), [01 · SOLID](../01-solid/basics.en.md)
- Next module: [09 · Data access patterns](../09-data-access-patterns/overview.en.md)

## Sources

- [Refactoring Catalog (Martin Fowler)](https://refactoring.com/catalog/)
- [Code smell (Wikipedia)](https://en.wikipedia.org/wiki/Code_smell)
- [Records — C# reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record)
- [dataclasses — Data Classes](https://docs.python.org/3/library/dataclasses.html)
