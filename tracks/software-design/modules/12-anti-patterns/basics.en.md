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
status: verified
updated: 2026-12-02
---

# Anti-patterns: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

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

## Related materials

- Next: [advanced theory](advanced.en.md) — Service Locator, the golden hammer, over-engineering
- Before: [08 · Code smells and refactoring](../08-code-smells-and-refactoring/basics.en.md), [11 · DDD](../11-domain-driven-design/basics.en.md)

## Sources

- [Anti-pattern (Wikipedia)](https://en.wikipedia.org/wiki/Anti-pattern)
- [God object (Wikipedia)](https://en.wikipedia.org/wiki/God_object)
- [AnemicDomainModel (Fowler)](https://martinfowler.com/bliki/AnemicDomainModel.html)
- [Exception handling best practices — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/standard/exceptions/best-practices-for-exceptions)
