---
title: "Anti-patterns"
lang: en
track: software-design
kind: module
doc: overview
slug: 12-anti-patterns
part: 3
levels: [1, 2, 3, 4]
tags: [anti-pattern,god-object,anemic-model,service-locator,golden-hammer,over-engineering,inheritance,exception-handling]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Anti-patterns

🌐 [Русский](overview.ru.md) · **English**

> Typical "solutions" that look reasonable but do harm: the God Object, the anemic model, Service Locator, the golden hammer, over-engineering.

## In short

An **anti-pattern** is a frequently repeated solution that seems useful but in practice causes problems; it has a described cause of harm and a way to fix it. The term was popularized by the book "AntiPatterns" (1998). Unlike a [code smell](../08-code-smells-and-refactoring/overview.en.md) (a symptom in a specific place), an anti-pattern is a whole recurring construction: the **God Object**, the **anemic domain model**, **Service Locator** ([module 07](../07-dependency-injection/overview.en.md)), the **golden hammer**, **over-engineering**, **inheritance for code reuse**, **swallowed exceptions**. You need to know them to spot them in review and to refactor ([08](../08-code-smells-and-refactoring/overview.en.md)).

## Key ideas

- **An anti-pattern is plausible:** it is chosen with good intentions, which is why it is persistent.
- **A God Object** gathers many responsibilities and violates [SRP](../01-solid/overview.en.md).
- **An anemic model** separates data from rules, and invariants can be bypassed ([DDD](../11-domain-driven-design/overview.en.md)).
- **Inheritance for code** drags foreign operations into a class; composition is safer.
- **A swallowed exception** turns a failure into a "quiet" wrong value.
- **The golden hammer and excess** are a solution more complex than the task.
- **The cure is refactoring in small steps,** not a rewrite.

## Minimal example

An anemic model lets the rule be bypassed; a rich one protects the invariant itself:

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

All examples were run on C# (.NET 11) and Python 3.15. Details are in the [basic theory](basics.en.md).

## When to use and when not

| Situation | What to do |
|---|---|
| A familiar construction is visible in review | name the anti-pattern and propose a fix |
| A class grows and knows everything about the system | split by reasons to change |
| Logic is in services and entities are bags of data | move rules to the data |
| A few lines "just in case" turned into a framework | simplify to what is needed |
| A one-off case that does not repeat | do not stick the "anti-pattern" label on it |

- ❌ Do not treat the list as a prohibition: every anti-pattern has rare justified cases.
- ❌ Do not rewrite everything at once: fix in steps with tests.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the God Object, the anemic model, inheritance for code, swallowed exceptions |
| [2. Advanced theory](advanced.en.md) | Service Locator, the golden hammer, over-engineering, Singleton, how to fix |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design 12-anti-patterns level 5` |
| 6. Tests | not created yet — `/learn software-design 12-anti-patterns level 6` |

## Related materials

- Prerequisites: [08 · Code smells and refactoring](../08-code-smells-and-refactoring/overview.en.md), [01 · SOLID](../01-solid/overview.en.md), [11 · DDD](../11-domain-driven-design/overview.en.md)
- Analogs: [07 · Dependency injection](../07-dependency-injection/overview.en.md) (Service Locator)
- Next: [13 · Patterns and language idioms](../13-patterns-and-language-idioms/overview.en.md)
