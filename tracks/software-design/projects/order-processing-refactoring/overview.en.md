---
title: "Project: refactoring an order system"
lang: en
track: software-design
kind: project
doc: overview
slug: order-processing-refactoring
part: 3
tags: [refactoring,legacy-code,characterization-tests,strategy,dependency-injection,validation,domain-events]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-03
---

# Project: refactoring an order system

🌐 [Русский](overview.ru.md) · **English**

> We take a "big ball of mud" — one static method that holds checks, discounts, taxes, stock and emails — and step by step turn it into a testable design with patterns. The behavior does not change by a single cent.

**Uses modules:** [01 · SOLID](../../modules/01-solid/overview.en.md), [05 · Behavioral patterns, part 1](../../modules/05-behavioral-patterns-1/overview.en.md), [07 · Dependency injection](../../modules/07-dependency-injection/overview.en.md), [08 · Code smells and refactoring](../../modules/08-code-smells-and-refactoring/overview.en.md), [09 · Data access patterns](../../modules/09-data-access-patterns/overview.en.md), [12 · Anti-patterns](../../modules/12-anti-patterns/overview.en.md), [14 · Designing for testability](../../modules/14-designing-for-testability/overview.en.md)
**Recipes:** [A validation pipeline](../../recipes/validation-pipeline/overview.en.md)
**Time:** ~8–10 h

## The starting code

Choose the language yourself: C# or Python. Copy the source into `src/legacy` and do not change it until you have written tests. The method calculates an order: validates it, applies a discount, tax and shipping, deducts stock from the warehouse and "sends" an email.

```csharp
// The legacy order processor: static, global state, I/O inside, every rule in one method
public static class OrderProcessor
{
    public static List<string> Log = new();
    public static Dictionary<string, int> Stock = new() { ["book"] = 5, ["pen"] = 100 };

    public static decimal Process(string customerType, string country, List<(string sku, int qty, decimal price)> items, string email, bool express)
    {
        if (items.Count == 0) { Log.Add("error: empty order"); return -1; }
        decimal total = 0;
        foreach (var it in items)
        {
            if (!Stock.ContainsKey(it.sku) || Stock[it.sku] < it.qty) { Log.Add("error: no stock for " + it.sku); return -1; }
            total += it.price * it.qty;
        }
        if (customerType == "vip") total *= 0.8m;
        else if (customerType == "student") total *= 0.9m;
        else if (total > 100) total *= 0.95m;
        if (country == "DE") total *= 1.19m;
        else if (country == "FR") total *= 1.2m;
        else if (country == "US") total *= 1.07m;
        else { Log.Add("error: unsupported country " + country); return -1; }
        if (express) total += 15;
        else if (total < 50) total += 5;
        total = Math.Round(total, 2);
        foreach (var it in items) Stock[it.sku] -= it.qty;
        Log.Add($"mail to {email}: total {total}");
        return total;
    }
}

public static class Demo
{
    public static void Run()
    {
        var scenarios = new (string name, string type, string country, List<(string, int, decimal)> items, bool express)[]
        {
            ("regular small",  "regular", "DE", new() { ("pen", 2, 1.5m) }, false),
            ("regular big",    "regular", "FR", new() { ("book", 4, 30m) }, false),
            ("vip express",    "vip",     "US", new() { ("book", 1, 30m) }, true),
            ("student",        "student", "DE", new() { ("pen", 10, 2m) }, false),
            ("unknown country","regular", "JP", new() { ("pen", 1, 1m) }, false),
            ("no stock",       "regular", "DE", new() { ("book", 9, 30m) }, false),
        };
        foreach (var s in scenarios)
            Console.WriteLine($"{s.name,-16} -> {OrderProcessor.Process(s.type, s.country, s.items, "ann@x.io", s.express)}");
        Console.WriteLine($"stock after: book={OrderProcessor.Stock["book"]}, pen={OrderProcessor.Stock["pen"]}");
        foreach (var l in OrderProcessor.Log) Console.WriteLine("log: " + l);
    }
}
```

```python
# The legacy order processor: global state, I/O inside, every rule in one function
log = []
stock = {"book": 5, "pen": 100}

def process(customer_type, country, items, email, express):
    if not items:
        log.append("error: empty order"); return -1
    total = 0
    for sku, qty, price in items:
        if sku not in stock or stock[sku] < qty:
            log.append("error: no stock for " + sku); return -1
        total += price * qty
    if customer_type == "vip": total *= 0.8
    elif customer_type == "student": total *= 0.9
    elif total > 100: total *= 0.95
    if country == "DE": total *= 1.19
    elif country == "FR": total *= 1.2
    elif country == "US": total *= 1.07
    else:
        log.append("error: unsupported country " + country); return -1
    if express: total += 15
    elif total < 50: total += 5
    total = round(total, 2)
    for sku, qty, _ in items: stock[sku] -= qty
    log.append(f"mail to {email}: total {total}")
    return total

scenarios = [
    ("regular small",   "regular", "DE", [("pen", 2, 1.5)], False),
    ("regular big",     "regular", "FR", [("book", 4, 30)], False),
    ("vip express",     "vip",     "US", [("book", 1, 30)], True),
    ("student",         "student", "DE", [("pen", 10, 2)], False),
    ("unknown country", "regular", "JP", [("pen", 1, 1)], False),
    ("no stock",        "regular", "DE", [("book", 9, 30)], False),
]
for name, kind, country, items, express in scenarios:
    print(f"{name:<16} -> {process(kind, country, items, 'ann@x.io', express)}")
print(f"stock after: book={stock['book']}, pen={stock['pen']}")
for line in log: print("log: " + line)
```

The output is the **reference behavior**; the new code must produce the same numbers (the C# run):

```text
regular small    -> 8.57
regular big      -> 136.80
vip express      -> 40.68
student          -> 26.42
unknown country  -> -1
no stock         -> -1
stock after: book=0, pen=88
log: mail to ann@x.io: total 8.57
log: mail to ann@x.io: total 136.80
log: mail to ann@x.io: total 40.68
log: mail to ann@x.io: total 26.42
log: error: unsupported country JP
log: error: no stock for book
```

Python prints the same totals, but `136.8` instead of `136.80`: that is number formatting, not a difference in logic.

## Requirements

### Mandatory

- The behavior does not change: all reference scenarios give the same results, stock and log messages.
- Characterization tests are written **before** refactoring and pass on the old code.
- The rules (validation, discount, tax, shipping) are extracted into separate parts, each tested separately.
- Stock, emails and time are not available to the rules directly: they are connected through interfaces.
- Errors are not encoded by the number `-1`: an explicit result or an exception is used.
- There is no static mutable state.

### Extra

- A new country or customer type is added without editing the existing rules.
- The email is sent by a domain event after a successful save.
- An order with two lines of the same product is handled correctly (see the hints).
- The validation pipeline collects all errors, not just the first.
- The same steps are done in the second language.

## Architecture

The goal of the refactoring is a core without I/O and a thin shell, as in [ports and adapters](../../modules/10-architectural-patterns/overview.en.md):

```mermaid
flowchart LR
    Client[Calling code] --> Service[OrderService]
    Service --> Validation[Validation pipeline]
    Service --> Pricing[Price calculation]
    Pricing --> Discount[Discount strategies]
    Pricing --> Tax[Tax strategies]
    Pricing --> Shipping[Shipping rule]
    Service --> Stock[(Stock: an interface)]
    Service --> Events[Domain event OrderPlaced]
    Events --> Mailer[Email: an interface]
```

## Stages

1. **Pin the behavior.** Write characterization tests for the reference scenarios (totals, stock, log), including the error scenarios. Run them on the old code ([08](../../modules/08-code-smells-and-refactoring/advanced.en.md)).
2. **Find the smells.** List 6–8 smells and anti-patterns (magic numbers, `-1`, statics, a God method, strings instead of types).
3. **Introduce types.** Replace the strings for customer type and country with enumerations or value objects, money with a money type, `-1` with a result.
4. **Extract the calculation.** Extract pure price functions: discount, tax, shipping. The tests stay green.
5. **Strategies.** Discounts and taxes go through [Strategy](../../modules/05-behavioral-patterns-1/overview.en.md): a new type or country is a new entry.
6. **A validation pipeline.** Extract the checks into rules ([recipe](../../recipes/validation-pipeline/overview.en.md)).
7. **Ports and dependency injection.** Stock and email are interfaces; assemble the objects in one place ([07](../../modules/07-dependency-injection/overview.en.md)); use fakes in tests ([14](../../modules/14-designing-for-testability/overview.en.md)).
8. **Events.** The email is sent on the `OrderPlaced` event after stock is deducted.
9. **Review.** Go through the [anti-patterns](../../modules/12-anti-patterns/overview.en.md): what remains, what extra was added.

## Definition of done

- The characterization tests pass on the old and on the new code.
- All rules are covered by separate tests; fakes replace stock and email.
- There are no static mutable fields, `-1` or "type" strings.
- `README.md` describes the refactoring steps and the decisions taken.
- Adding a country or a discount does not require editing existing rule files (check it in practice).

## Hints

<details><summary>Where to start the tests</summary>

Feed the test the same arguments as the reference scenarios and compare the total, the stock and the log. Resetting shared state between tests is needed: the old code keeps stock globally and the result of the scenarios depends on the order.

</details>

<details><summary>What oddities the old behavior has</summary>

Only what is visible from the code is stated: the 5% bulk discount applies only to regular customers and only when the amount is strictly above 100; the shipping fee of 5 is added after tax and only without express; express costs 15 and replaces that surcharge; stock is checked line by line, so two lines of one product can go "below zero" (verified: two lines of 3 `book` with stock 5 gave an order and a stock of `-1`). These oddities are part of the reference: preserve them first and fix them in a separate commit.

</details>

<details><summary>How not to lose behavior when replacing strings</summary>

First introduce the enumeration and the conversion from a string at the boundary and leave the rules as they were. Only then split the rules into strategies.

</details>

<details><summary>Money and rounding</summary>

C# uses `decimal`, the Python source uses `float`. Rounding to two places happens once at the end; if you round earlier, the totals diverge from the reference. In Python `decimal.Decimal` suits money, but check that the reference totals match.

</details>

## Solution

Your code goes to [src/](src/).
