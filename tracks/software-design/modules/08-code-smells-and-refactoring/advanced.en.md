---
title: "Code smells and refactoring: advanced"
lang: en
track: software-design
kind: module
doc: advanced
slug: 08-code-smells-and-refactoring
part: 2
tags: [code-smells,refactoring,characterization-test,extract-method,primitive-obsession,technical-debt]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Code smells and refactoring: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md).

## The refactoring process

1. **Pin the behaviour** with tests (characterization tests if needed).
2. **Make one small step** (a rename, an extraction, a move).
3. **Run the tests.** If red, roll the step back instead of fixing "on the fly".
4. **Commit.** Every commit is a working state.
5. Repeat until the smell is gone.

The "two hats" rule: at any moment you are either adding functionality or refactoring, but not both at once.

## Characterization tests

When legacy code has no tests, they are written not from a specification but from the **actual behaviour**: feed inputs, record what the code returned and pin it as expected (the "golden master" method). The goal is not to prove correctness but to notice any change during refactoring:
```csharp
public static class Legacy
{
    public static string Grade(int score)                       // legacy code with a quirk: 90 is a "B", not an "A"
    {
        if (score > 100 || score < 0) return "invalid";
        if (score > 90) return "A";
        if (score >= 80) return "B";
        if (score >= 60) return "C";
        return "F";
    }
}

public static class Refactored
{
    private static readonly (int Min, string Grade)[] Bands = [(91, "A"), (80, "B"), (60, "C"), (0, "F")];

    public static string Grade(int score) =>
        score is < 0 or > 100 ? "invalid" : Bands.First(b => score >= b.Min).Grade;
}

public static class Demo
{
    public static void Run()
    {
        // characterization test: pin the legacy behaviour on a range of inputs, then compare
        var mismatches = Enumerable.Range(-5, 112).Where(s => Legacy.Grade(s) != Refactored.Grade(s)).ToList();
        Console.WriteLine($"mismatches: {mismatches.Count}");
        Console.WriteLine($"90 -> {Refactored.Grade(90)}, 91 -> {Refactored.Grade(91)}");   // the quirk is preserved
    }
}
```

```python
def legacy_grade(score: int) -> str:             # legacy code with a quirk: 90 is a "B", not an "A"
    if score > 100 or score < 0:
        return "invalid"
    if score > 90:
        return "A"
    if score >= 80:
        return "B"
    if score >= 60:
        return "C"
    return "F"


BANDS = [(91, "A"), (80, "B"), (60, "C"), (0, "F")]


def refactored_grade(score: int) -> str:
    if not 0 <= score <= 100:
        return "invalid"
    return next(grade for minimum, grade in BANDS if score >= minimum)


# characterization test: pin the legacy behaviour on a range of inputs, then compare
mismatches = [s for s in range(-5, 107) if legacy_grade(s) != refactored_grade(s)]
print(f"mismatches: {len(mismatches)}")
print(f"90 -> {refactored_grade(90)}, 91 -> {refactored_grade(91)}")   # the quirk is preserved
```

```text
mismatches: 0
90 -> B, 91 -> A
```

The old function put 90 points into "B", not "A" (a strict comparison `> 90`). The new version keeps this oddity: until it is decided that this is a bug, refactoring does not "fix" it. Fixing behaviour is a separate step with a separate commit.

## Gotchas during refactoring

Even harmless transformations can change behaviour:

**The order of floating-point calculations.** Reordering the summands can change the result:
```csharp
public static class Demo
{
    public static void Run()
    {
        double a = 0.1, b = 0.2, c = 0.3;
        Console.WriteLine((a + b) + c);          // 0.6000000000000001
        Console.WriteLine(a + (b + c));          // 0.6  -- the "same" expression, reordered
        Console.WriteLine((a + b) + c == a + (b + c));

        decimal x = 0.1m, y = 0.2m, z = 0.3m;
        Console.WriteLine((x + y) + z == x + (y + z));   // decimal does not have this problem here
    }
}
```

```python
a, b, c = 0.1, 0.2, 0.3
print((a + b) + c)                               # 0.6000000000000001
print(a + (b + c))                               # 0.6  -- the "same" expression, reordered
print((a + b) + c == a + (b + c))

from decimal import Decimal
x, y, z = Decimal("0.1"), Decimal("0.2"), Decimal("0.3")
print((x + y) + z == x + (y + z))                # Decimal does not have this problem here
```

```text
0.6000000000000001
0.6
False
True
```

For money use `decimal` (C#) or `Decimal` (Python): in this example the order does not affect them.

**Deferred evaluation.** Replacing a loop with LINQ or a generator defers execution and changes when side effects happen:
```csharp
public static class Demo
{
    public static void Run()
    {
        var log = new List<string>();
        int Square(int n) { log.Add($"square({n})"); return n * n; }

        // original loop: runs immediately
        var eager = new List<int>();
        foreach (var n in new[] { 1, 2 }) eager.Add(Square(n));
        Console.WriteLine($"loop:  {log.Count} calls right away");

        log.Clear();
        // "refactored" to LINQ: nothing runs until the result is enumerated
        var lazy = new[] { 1, 2 }.Select(Square);
        Console.WriteLine($"LINQ:  {log.Count} calls right away");
        Console.WriteLine($"first enumeration:  {lazy.Sum()} ({log.Count} calls)");
        Console.WriteLine($"second enumeration: {lazy.Sum()} ({log.Count} calls)");   // side effects run again
    }
}
```

```python
log = []


def square(n: int) -> int:
    log.append(f"square({n})")
    return n * n


eager = [square(n) for n in (1, 2)]              # list comprehension: runs immediately
print(f"list:       {len(log)} calls right away")

log.clear()
lazy = (square(n) for n in (1, 2))               # "refactored" to a generator: nothing runs yet
print(f"generator:  {len(log)} calls right away")
print(f"first pass:  {sum(lazy)} ({len(log)} calls)")
print(f"second pass: {sum(lazy)} ({len(log)} calls)")   # the generator is exhausted: sums to 0
```

```text
loop:  2 calls right away
LINQ:  0 calls right away
first enumeration:  5 (2 calls)
second enumeration: 5 (4 calls)
```

Python output:

```text
list:       2 calls right away
generator:  0 calls right away
first pass:  5 (2 calls)
second pass: 0 (2 calls)
```

In C# a lazy sequence performs its side effects **again on every enumeration** (4 calls instead of 2), while a Python generator is single-use: the second pass is empty. If side effects or repeated traversal matter, materialize the result (`ToList()`, `list(...)`).

## Technical debt

Technical debt is accumulated compromises that make future changes more expensive. Smells are its visible signs. Practice: fix small smells as you work (the "boy scout rule": leave the code cleaner than you found it) and plan large ones separately, explaining them to the business through the cost of change. Not all debt is bad: a conscious compromise for a deadline is acceptable if it is recorded and has a repayment plan.

## How to choose a technique

| Smell | The first technique |
|---|---|
| Long method | Extract Method |
| Large class | Extract Class |
| `switch` on a type | polymorphism (or Strategy/State) |
| Long parameter list | Parameter Object |
| A method envies another class's data | Move Method |
| Primitive obsession | a value object |
| Duplication | Extract Method, then pull up to a common place |

## Best practices

- Refactor under the protection of tests, in small steps.
- Use the automated refactorings of the IDE: they change all references consistently.
- Do not mix refactoring and a behaviour change in one commit.
- Give methods and classes names that explain the intent.
- Start from a smell, not from a pattern.

## Common mistakes

- ❌ "Fixing" odd behaviour during refactoring → ✅ pin it, discuss it, fix it separately.
- ❌ Replacing a loop with a lazy expression without checking side effects → ✅ materialize the result.
- ❌ Rewriting a whole module instead of taking steps → ✅ gradual replacement.
- ❌ Splitting code into dozens of meaningless micro-methods → ✅ extract by meaning, not by line count.

## Related materials

- Before: [basic theory](basics.en.md), [01 · SOLID](../01-solid/advanced.en.md), [02 · Core design principles](../02-core-principles/advanced.en.md)
- Next: [expert theory](expert.en.md)
- Next module: [09 · Data access patterns](../09-data-access-patterns/overview.en.md)

## Sources

- [Refactoring Catalog (Martin Fowler)](https://refactoring.com/catalog/)
- [Deferred execution — LINQ](https://learn.microsoft.com/en-us/dotnet/csharp/linq/get-started/introduction-to-linq-queries)
- [Floating point arithmetic: issues and limitations — Python](https://docs.python.org/3/tutorial/floatingpoint.html)
- [decimal — Decimal fixed-point and floating-point arithmetic](https://docs.python.org/3/library/decimal.html)
