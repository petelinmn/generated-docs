---
title: "Designing for testability: advanced"
lang: en
track: software-design
kind: module
doc: advanced
slug: 14-designing-for-testability
part: 3
tags: [testability,test-double,seam,pure-function,functional-core,dependency-injection,stub,spy,mock]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Designing for testability: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md).

## Pure functions and the functional core

A **pure function** returns a result only from its arguments and changes nothing outside. It is tested without doubles. The idea of the **"functional core, imperative shell"**: the rules are gathered in a pure core, and reading, writing and printing are in a thin shell at the edges:
```csharp
// Functional core: pure decision, no I/O, trivially testable
public record Item(string Name, decimal Price);

public static class Demo
{
    static decimal Total(IEnumerable<Item> items, bool vip)
    {
        var sum = items.Sum(i => i.Price);
        return vip ? sum * 0.9m : sum;
    }

    // Imperative shell: reads input and prints, contains no rules
    public static void Run()
    {
        var items = new[] { new Item("a", 10m), new Item("b", 30m) };
        Console.WriteLine($"regular: {Total(items, false)}");
        Console.WriteLine($"vip: {Total(items, true)}");
    }
}
```

```python
# Functional core: pure decision, no I/O, trivially testable
def total(prices, vip):
    s = sum(prices)
    return s * 0.9 if vip else s

# Imperative shell: reads input and prints, contains no rules
prices = [10, 30]
print(f"regular: {total(prices, False)}")
print(f"vip: {total(prices, True)}")
```

```text
regular: 40
vip: 36.0
```

`Total` is checked with one call on ready data, without a database and without a clock. The Python output differs in number type (`36.0`): `0.9` gives a `float`. [Ports and adapters](../10-architectural-patterns/advanced.en.md) work the same way: the core knows nothing about I/O.

## What to replace and what not

| Dependency | Approach |
|---|---|
| Time, randomness | replace behind a seam |
| An external service over the network | a double or a test server |
| A database | a fake for logic, a real DB in an integration test |
| Your own pure logic | do not replace: call directly |
| Standard library types (a list, a string) | do not replace |

The rule: **replace the boundaries of the system, not your own classes.** A double of an internal class ties the test to the implementation.

## The test pyramid

| Level | Speed | Quantity | What it checks |
|---|---|---|---|
| Unit | milliseconds | many | the logic of a class or function |
| Integration | seconds | fewer | joints with the DB, network |
| End-to-end | tens of seconds | few | a whole scenario |

The larger the share of logic in the pure core, the more fast unit tests and the fewer slow ones.

## A mock or a fake

- **A mock** fixes the expectations of calls and breaks on refactoring that does not change behavior.
- **A fake** (for example an in-memory repository) checks the result and is resistant to implementation changes.

For stateful dependencies (a repository, a queue) prefer a fake; to check the fact of an external effect a spy is enough ([09](../09-data-access-patterns/advanced.en.md)).

## How to choose

| Task | Technique |
|---|---|
| The result depends on time | a clock behind a seam |
| Logic is mixed with I/O | a pure core and a thin shell |
| You need to check a call to an external effect | a spy |
| You need to replace storage | an in-memory fake |
| You need to check the joint with a DB | an integration test |

## Best practices

- Expose hidden dependencies as parameters or interfaces.
- Keep rules in pure functions.
- Replace system boundaries, not internal classes.
- Name tests by behavior: "registration with an invalid email is rejected".
- One test — one reason to fail.

## Common mistakes

- ❌ A mock for every call → ✅ a fake or checking the result.
- ❌ A test repeats the implementation code → ✅ a test describes behavior.
- ❌ Shared mutable state between tests → ✅ isolation.
- ❌ A double instead of an integration test where the joint matters → ✅ a real integration.

## Related materials

- Before: [basic theory](basics.en.md), [07 · Dependency injection](../07-dependency-injection/advanced.en.md), [10 · Architectural patterns](../10-architectural-patterns/advanced.en.md)
- Next: [expert theory](expert.en.md)
- In C#: [Unit testing](../../../csharp/modules/16-testing-unit/advanced.en.md), [Integration testing](../../../csharp/modules/17-testing-integration/overview.en.md)

## Sources

- [Mocks Aren't Stubs (Fowler)](https://martinfowler.com/articles/mocksArentStubs.html)
- [TestPyramid (Fowler)](https://martinfowler.com/bliki/TestPyramid.html)
- [Functional core, imperative shell (Destroy All Software)](https://www.destroyallsoftware.com/screencasts/catalog/functional-core-imperative-shell)
