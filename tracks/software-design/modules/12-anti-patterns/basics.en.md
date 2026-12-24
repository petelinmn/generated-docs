---
title: "Anti-patterns: basics"
lang: en
track: software-design
kind: module
doc: basics
slug: 12-anti-patterns
part: 3
tags: [anti-pattern,god-object,anemic-model,service-locator,golden-hammer,over-engineering,inheritance,exception-handling]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: draft
updated: 2026-12-24
---

# Anti-patterns: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

An anti-pattern is a solution that looks reasonable but systematically leads to problems. It is hard to notice because the code works. The module analyzes four frequent cases: the God Object, the anemic model, inheritance for reuse and swallowed exceptions; the through scenario on orders and a stack shows how each of them hides an error and what the fix looks like. It builds on [module 01](../01-solid/basics.en.md) (single responsibility, substitution), [module 02](../02-core-principles/basics.en.md) (composition over inheritance) and [module 11](../11-domain-driven-design/basics.en.md) (a rich domain model).

By the end of the module the reader can:

- recognize a God Object by the number of reasons to change;
- tell an anemic model from a rich one;
- choose composition over inheritance for reuse;
- handle exceptions so that an error is not lost.

## How the code was verified

All fragments were run: C# — .NET 11 (C# 15), Python — 3.15; outputs are copied from the runs.

## What an anti-pattern is

An anti-pattern is a "pattern in reverse": a repeated solution that does more harm than good. Its danger is that at the moment of choice it looks convenient and fast. Its signs: repetition, a visible benefit at the start, a cost that grows with time and a known fix.

| Anti-pattern | Why it is harmful | The cure |
|---|---|---|
| God Object | everything depends on one class, tests are heavy | split by reasons to change |
| Anemic model | rules can be bypassed | move logic next to the data |
| Inheritance for code | extra operations leak into the class | composition |
| Swallowed exceptions | a failure becomes a wrong value | an explicit error |

## The God Object

A **God Object** (God Class) knows and does too much: calculation, storage and notifications in one class. Any change touches it, and a test has to build the whole environment. The fix is to extract the responsibilities and connect them through dependency injection ([07](../07-dependency-injection/basics.en.md)):
```csharp
// Anti-pattern: one class does pricing, persistence and notification
public class OrderManager
{
    public List<string> Log = new();
    public decimal Price(decimal net) => net * 1.2m;                   // pricing rule
    public void Save(int id) => Log.Add($"saved {id}");                // persistence
    public void Notify(int id) => Log.Add($"mailed {id}");             // notification
}

// Better: each reason to change lives in its own small class
public class PriceCalculator { public decimal Price(decimal net) => net * 1.2m; }
public interface IOrderStore { void Save(int id); }
public interface INotifier { void Notify(int id); }

public class PlaceOrder(PriceCalculator calc, IOrderStore store, INotifier notifier)
{
    public decimal Run(int id, decimal net)
    {
        var price = calc.Price(net);
        store.Save(id);
        notifier.Notify(id);
        return price;
    }
}

public class FakeStore : IOrderStore { public void Save(int id) => Console.WriteLine($"store: saved {id}"); }
public class FakeNotifier : INotifier { public void Notify(int id) => Console.WriteLine($"notifier: mailed {id}"); }

public static class Demo
{
    public static void Run()
    {
        var god = new OrderManager();
        god.Save(1); god.Notify(1);
        Console.WriteLine($"god object log: {string.Join(", ", god.Log)}");
        var price = new PlaceOrder(new PriceCalculator(), new FakeStore(), new FakeNotifier()).Run(2, 100m);
        Console.WriteLine($"split version price: {price}");
    }
}
```

```python
# Anti-pattern: one class does pricing, persistence and notification
class OrderManager:
    def __init__(self): self.log = []
    def price(self, net): return net * 1.2
    def save(self, id): self.log.append(f"saved {id}")
    def notify(self, id): self.log.append(f"mailed {id}")

# Better: each reason to change lives in its own small class
class PriceCalculator:
    def price(self, net): return net * 1.2

class PlaceOrder:
    def __init__(self, calc, store, notifier):
        self.calc, self.store, self.notifier = calc, store, notifier
    def run(self, id, net):
        price = self.calc.price(net)
        self.store.save(id)
        self.notifier.notify(id)
        return price

class FakeStore:
    def save(self, id): print(f"store: saved {id}")

class FakeNotifier:
    def notify(self, id): print(f"notifier: mailed {id}")

god = OrderManager()
god.save(1); god.notify(1)
print(f"god object log: {', '.join(god.log)}")
price = PlaceOrder(PriceCalculator(), FakeStore(), FakeNotifier()).run(2, 100)
print(f"split version price: {price}")
```

```text
god object log: saved 1, mailed 1
store: saved 2
notifier: mailed 2
split version price: 120.0
```

The split version is tested by replacing the store and the notifications. This is [SRP](../01-solid/basics.en.md) in practice.

## The anemic model

An **anemic domain model** is entities made of properties alone, with the rules living in services. Any code can write an invalid value into a field bypassing the service. Compare with an aggregate that protects its invariant ([11](../11-domain-driven-design/basics.en.md)):
```csharp
// Anti-pattern: a bag of data, rules live in a service and can be bypassed
public class AnemicAccount { public decimal Balance { get; set; } }

public class AccountService
{
    public void Withdraw(AnemicAccount a, decimal amount)
    {
        if (amount > a.Balance) throw new InvalidOperationException("insufficient funds");
        a.Balance -= amount;
    }
}

// Better: the object guards its own invariant
public class Account(decimal balance)
{
    public decimal Balance { get; private set; } = balance;
    public void Withdraw(decimal amount)
    {
        if (amount > Balance) throw new InvalidOperationException("insufficient funds");
        Balance -= amount;
    }
}

public static class Demo
{
    public static void Run()
    {
        var a = new AnemicAccount { Balance = 10 };
        a.Balance -= 50;                                              // nothing stops this
        Console.WriteLine($"anemic balance after bypass: {a.Balance}");
        var rich = new Account(10);
        try { rich.Withdraw(50); }
        catch (InvalidOperationException e) { Console.WriteLine($"rich account: {e.Message}, balance {rich.Balance}"); }
    }
}
```

```python
# Anti-pattern: a bag of data, rules live in a service and can be bypassed
class AnemicAccount:
    def __init__(self, balance): self.balance = balance

# Better: the object guards its own invariant
class Account:
    def __init__(self, balance): self._balance = balance
    @property
    def balance(self): return self._balance
    def withdraw(self, amount):
        if amount > self._balance:
            raise ValueError("insufficient funds")
        self._balance -= amount

a = AnemicAccount(10)
a.balance -= 50                                   # nothing stops this
print(f"anemic balance after bypass: {a.balance}")
rich = Account(10)
try:
    rich.withdraw(50)
except ValueError as e:
    print(f"rich account: {e}, balance {rich.balance}")
```

```text
anemic balance after bypass: -40
rich account: insufficient funds, balance 10
```

The balance went negative because the invariant lived outside the data. A rich model rejects the operation and keeps its state. For simple data without rules an anemic model is acceptable: the problem is only where rules exist.

## Inheritance for reuse

If you inherit from `List` to get a stack quickly, the class exposes every list operation, including those that break the stack's contract. Inheritance expresses "is a", not "I want to reuse code" ([Composition over Inheritance](../02-core-principles/basics.en.md)):
```csharp
// Anti-pattern: inheriting to reuse code breaks the contract
public class BadStack<T> : List<T>
{
    public void Push(T x) => Add(x);
    public T Pop() { var x = this[^1]; RemoveAt(Count - 1); return x; }
}

// Better: compose and expose only what a stack allows
public class Stack2<T>
{
    private readonly List<T> _items = new();
    public int Count => _items.Count;
    public void Push(T x) => _items.Add(x);
    public T Pop() { var x = _items[^1]; _items.RemoveAt(_items.Count - 1); return x; }
}

public static class Demo
{
    public static void Run()
    {
        var bad = new BadStack<int>();
        bad.Push(1); bad.Push(2); bad.Push(3);
        bad.Insert(0, 99);                                            // not a stack operation, but allowed
        Console.WriteLine($"bad stack: {string.Join(",", bad)}");
        var good = new Stack2<int>();
        good.Push(1); good.Push(2);
        Console.WriteLine($"good stack pop: {good.Pop()}, count {good.Count}");
    }
}
```

```python
# Anti-pattern: inheriting to reuse code breaks the contract
class BadStack(list):
    def push(self, x): self.append(x)

# Better: compose and expose only what a stack allows
class Stack:
    def __init__(self): self._items = []
    def __len__(self): return len(self._items)
    def push(self, x): self._items.append(x)
    def pop(self): return self._items.pop()

bad = BadStack()
bad.push(1); bad.push(2); bad.push(3)
bad.insert(0, 99)                                 # not a stack operation, but allowed
print(f"bad stack: {','.join(map(str, bad))}")
good = Stack()
good.push(1); good.push(2)
print(f"good stack pop: {good.pop()}, count {len(good)}")
```

```text
bad stack: 99,1,2,3
good stack pop: 2, count 1
```

`Insert(0, 99)` put an element "under" the stack — not a stack operation. Composition shows only `Push`, `Pop` and `Count`.

## Swallowed exceptions

An empty `catch` hides the error: the caller cannot distinguish a real zero from a failure. Either handle the error meaningfully or rethrow it with context:
```csharp
// Anti-pattern: an empty catch hides the failure
public static class Demo
{
    static int ParseSwallow(string s)
    {
        try { return int.Parse(s); }
        catch { return 0; }                                           // "0" is now ambiguous: real zero or failure?
    }

    static int ParseSafe(string s) =>
        int.TryParse(s, out var n) ? n : throw new ArgumentException($"not a number: '{s}'");

    public static void Run()
    {
        Console.WriteLine($"swallowed: {ParseSwallow("abc")}, real zero: {ParseSwallow("0")}");
        try { ParseSafe("abc"); }
        catch (ArgumentException e) { Console.WriteLine($"explicit: {e.Message}"); }
    }
}
```

```python
# Anti-pattern: a bare except hides the failure
def parse_swallow(s):
    try:
        return int(s)
    except Exception:
        return 0                                  # 0 is now ambiguous: real zero or failure?

def parse_safe(s):
    try:
        return int(s)
    except ValueError as e:
        raise ValueError(f"not a number: '{s}'") from e

print(f"swallowed: {parse_swallow('abc')}, real zero: {parse_swallow('0')}")
try:
    parse_safe("abc")
except ValueError as e:
    print(f"explicit: {e}")
```

```text
swallowed: 0, real zero: 0
explicit: not a number: 'abc'
```

`ParseSwallow("abc")` and `ParseSwallow("0")` returned the same thing. An explicit error makes the failure visible.

## Common beginner mistakes

- ❌ A "Manager" or "Utils" class for everything → ✅ classes with one reason to change.
- ❌ All rules in `*Service`, an entity as a set of properties → ✅ rules next to the data.
- ❌ Inheriting from a collection for a few methods → ✅ a collection field inside.
- ❌ `catch { }` or `except Exception: pass` → ✅ a specific exception and a meaningful reaction.

## An analogy: a house with a crack

A crack in a wall can be painted over and the house looks whole — this is what a swallowed exception looks like. A "universal" box where everything is put quickly becomes a dump (a God Object). A door glued to a wall because "it is simpler" is convenient at first and gets in the way during repair (inheritance for reuse). An anti-pattern is like paint on a crack: the problem did not disappear, it became invisible.

```mermaid
flowchart TD
    A[code works] --> B{hides a problem?}
    B -->|catch Exception, return 0| C[swallowed error]
    B -->|one class does everything| D[God Object]
    B -->|data without behavior| E[anemic model]
    B -->|extends for convenience| F[leaky inheritance]
```

## A scenario: four anti-patterns next to their fixes

The script shows "bad — good" pairs. `BadStack` inherits `list` and `Stack` contains a list inside. `parse_bad` swallows any exception and `parse_good` replaces it with a clear error with a cause. `anemic_pay` changes the order status without checking the sum and `RichOrder.pay` protects the rule. `GodOrder` counts its responsibilities. The script `anti.py` uses only the standard library (Python 3.13):

```python
import logging

# 1. Inheritance for reuse: a Stack that "is a" list leaks the whole list API.
class BadStack(list):
    def push(self, x): self.append(x)
    def pop_top(self): return self.pop()
class Stack:
    def __init__(self): self._items = []
    def push(self, x): self._items.append(x)
    def pop(self): return self._items.pop()
    def __len__(self): return len(self._items)
bad, good = BadStack(), Stack()
for s in (bad, good): s.push(1); s.push(2)
bad.insert(0, 99)                              # breaks the stack discipline
print("bad stack sees:", list(bad), "| good has insert:", hasattr(good, "insert"))

# 2. Swallowed exceptions.
def parse_bad(s):
    try: return int(s)
    except Exception: return 0                 # hides the problem
def parse_good(s):
    try: return int(s)
    except ValueError as e:
        raise ValueError(f"bad quantity {s!r}") from e
print("swallowed:", parse_bad("abc"), "(looks like a real zero)")
try: parse_good("abc")
except ValueError as e: print("explicit:", e, "| cause:", type(e.__cause__).__name__)

# 3. Anemic model vs rich model.
class AnemicOrder:
    def __init__(self): self.lines, self.status = [], "new"
def anemic_pay(o, amount, total):              # rule lives outside, can be skipped
    o.status = "paid"
class RichOrder:
    def __init__(self, total): self.total, self.status = total, "new"
    def pay(self, amount):
        if amount < self.total: raise ValueError("underpayment")
        self.status = "paid"
a = AnemicOrder(); anemic_pay(a, 1, 100)
r = RichOrder(100)
try: r.pay(1)
except ValueError: pass
print("anemic status:", a.status, "| rich status:", r.status)

# 4. God object: one class with many reasons to change (counted).
class GodOrder:
    def calc_total(self): ...
    def send_email(self): ...
    def save_to_db(self): ...
    def render_pdf(self): ...
    def audit(self): ...
reasons = [m for m in vars(GodOrder) if not m.startswith("__")]
print("god object responsibilities:", len(reasons), reasons)
```

```text
bad stack sees: [99, 1, 2] | good has insert: False
swallowed: 0 (looks like a real zero)
explicit: bad quantity 'abc' | cause: ValueError
anemic status: paid | rich status: new
god object responsibilities: 5 ['calc_total', 'send_email', 'save_to_db', 'render_pdf', 'audit']
```

### Walkthrough

- Inheritance: `BadStack` inherited `insert` and an insertion at the start broke the stack discipline (`[99, 1, 2]`). `Stack` with composition opens only `push`, `pop` and `len` and there is no extra interface (`good has insert: False`). Inherit for an "is a" relation preserving all properties of the parent (the Liskov principle from [module 01](../01-solid/basics.en.md)).
- Exceptions: `parse_bad("abc")` returned `0` and the error cannot be told from a real zero. `parse_good` creates a clear message and keeps the original cause (`cause: ValueError`) via `raise ... from e`.
- The anemic model: `anemic_pay` marked the order paid with a payment of 1 instead of 100 (`anemic status: paid`) because the rule lies outside and may not be called; `RichOrder` rejected the underpayment and the status remained `new`.
- The God Object: five methods — calculation, mail, database, PDF and audit — are five reasons to change one class. Each responsibility is moved to a separate class and the original remains a coordinator or disappears.

## When to use what

| Anti-pattern | Fix | When acceptable |
|---|---|---|
| a God Object | split by responsibility | a short script |
| an anemic model | move rules into the object | simple data transfer (a DTO) |
| inheritance for reuse | composition | a true "is a" relation |
| a swallowed exception | handle, log or re-raise | a deliberate "not critical" recorded in a log |

Comparison: an anti-pattern is not a forbidden technique but a decision with bad consequences in a typical context. An anemic model is acceptable for a DTO ([module 09](../09-data-access-patterns/basics.en.md)) and a short script may be a "God" without harm. The code smells from [module 08](../08-code-smells-and-refactoring/basics.en.md) are symptoms and anti-patterns are persistent causes.

## Try it yourself

1. Check `bad[::-1]` on `BadStack`. What does it show about the interface?
2. In `except` record the error through `logging.exception` and `raise`. Is logging without `raise` enough?
3. Is an anemic model always bad?

<details>
<summary>Answers</summary>

1. The slice works and returned `[3, 2, 1]` on an instance that should be a stack: through inheritance dozens of list methods that do not belong to a stack came out.
2. The exception will be re-raised (`reraised`) and the caller will know about the failure. Logging without `raise` leaves the program continuing with a wrong state; a record is not enough if work cannot go on.
3. No: for transferring data between layers (a DTO) logic is not needed. The problem arises when subject area rules are moved to services and can be bypassed.

</details>

## Summary

- An anti-pattern works but hides a problem: its danger is in being unnoticed.
- Inheritance for reuse exposes extra interface: take composition.
- A swallowed exception turns a failure into a false result; handle the error or re-raise.
- Subject area rules are kept in the object and not in services next to the data.

**Next:** bad decisions are named; how to use patterns taking into account the features of a specific language without repeating them literally is in the module [Patterns and language idioms](../13-patterns-and-language-idioms/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — Service Locator, the golden hammer, over-engineering
- Before: [08 · Code smells and refactoring](../08-code-smells-and-refactoring/basics.en.md), [11 · DDD](../11-domain-driven-design/basics.en.md)

## Sources

- [Anti-pattern (Wikipedia)](https://en.wikipedia.org/wiki/Anti-pattern)
- [God object (Wikipedia)](https://en.wikipedia.org/wiki/God_object)
- [AnemicDomainModel (Fowler)](https://martinfowler.com/bliki/AnemicDomainModel.html)
- [Exception handling best practices — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/standard/exceptions/best-practices-for-exceptions)
