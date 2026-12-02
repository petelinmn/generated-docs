---
title: "Anti-patterns: expert"
lang: en
track: software-design
kind: module
doc: expert
slug: 12-anti-patterns
part: 3
tags: [anti-pattern,god-object,anemic-model,service-locator,golden-hammer,over-engineering,inheritance,exception-handling]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Anti-patterns: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory.

## Reference

### Catalog of anti-patterns

| Anti-pattern | Sign | What it violates | The fix |
|---|---|---|---|
| God Object | a class knows and does everything | SRP | extract classes |
| Anemic model | data apart from rules | encapsulation, invariants | a rich model |
| Service Locator | hidden dependencies | explicit dependencies | constructor injection |
| Golden hammer | one tool for everything | choosing for the task | compare options |
| Over-engineering | abstractions without need | YAGNI, KISS | delete the excess |
| Inheritance for code | a subclass is not "a" base | LSP | composition |
| Swallowed exceptions | an empty `catch` | explicit errors | meaningful handling |
| Singleton as global | hidden global state | testability | inject the dependency |
| Copy-paste | repeated blocks | DRY | extract a function |
| Magic numbers | unnamed numbers | readability | named constants |

### Smell or anti-pattern

| | Code smell | Anti-pattern |
|---|---|---|
| Scale | a local symptom | a recurring construction |
| Example | a long method | the God Object |
| Question | what is wrong in this place? | which decision hurts and why? |

## Internals

- **An anti-pattern takes hold because of the near-term gain:** it is faster to write code in one class, faster to inherit a list (verified: the `List`-based stack worked immediately).
- **The harm shows later:** the `Insert` operation put an element "under" the stack (verified), and the anemic model's balance went to −40 (verified).
- **A swallowed exception erases information:** `ParseSwallow("abc")` and `ParseSwallow("0")` returned the same `0` (verified).
- **Splitting a God Object** makes the dependencies visible in the constructor and lets you replace them in a test (verified in the example).

## Gotchas

### 1. An anemic model is sometimes justified

For simple data without rules (DTOs, report rows) a rich model is superfluous. The anti-pattern is anemia where rules exist.

### 2. Inheritance can be appropriate

If a subclass really "is" the base and honestly keeps its contract ([LSP](../01-solid/expert.en.md)), inheritance is correct. The harm is in inheriting for convenience.

### 3. An empty abstraction also hurts

An interface "just in case" costs another file and another hop when reading. If substitution is not needed it is excess.

### 4. The cure is worse than the disease

Splitting a God Object into dozens of micro-classes without clear boundaries creates "spaghetti" of calls. Split by reasons to change, not by the number of methods.

### 5. A universal `catch` at the top level is acceptable

The only place where everything is caught is the application's top-level handler: it logs and completes the request. The problem is swallowing an exception in the middle of logic.

## Trade-offs and alternatives

- **Anemic against rich model:** anemic is simpler and suits CRUD; rich is needed for complex rules ([11](../11-domain-driven-design/expert.en.md)).
- **Service Locator against injection:** a locator is handier in plugins and legacy code, injection is more transparent ([07](../07-dependency-injection/expert.en.md)).
- **Duplication against a wrong abstraction:** a little duplication is better than an abstraction that does not fit.
- **Refactoring against a rewrite:** small steps under tests are almost always safer.

## Interview questions

<details><summary>1. What is an anti-pattern?</summary>

A repeated solution that looks useful but causes problems; its cause of harm and a way to fix it are known.

→ [Basics](basics.en.md)

</details>

<details><summary>2. How does an anti-pattern differ from a code smell?</summary>

A smell is a local symptom, an anti-pattern is a whole recurring construction.

→ [Expert theory](expert.en.md#reference)

</details>

<details><summary>3. What is a God Object and how do you fix it?</summary>

A class that knows and does too much; extract the responsibilities into separate classes and connect them through dependency injection.

→ [Basics](basics.en.md)

</details>

<details><summary>4. What is an anemic model?</summary>

Entities made of properties alone with rules in services; invariants can be bypassed. The fix is to move rules next to the data.

→ [Basics](basics.en.md)

</details>

<details><summary>5. Why is Service Locator considered an anti-pattern?</summary>

It hides dependencies and makes tests depend on global state.

→ [Advanced theory](advanced.en.md)

</details>

<details><summary>6. What is the golden hammer?</summary>

Applying one familiar tool to every task without assessing suitability.

→ [Advanced theory](advanced.en.md)

</details>

<details><summary>7. What is over-engineering?</summary>

Abstractions and flexibility that are not needed now; it contradicts YAGNI and KISS.

→ [Advanced theory](advanced.en.md)

</details>

<details><summary>8. Why is inheriting `List` for a stack bad?</summary>

The class exposes list operations that break the stack's contract (for example insertion at the start); composition is better.

→ [Basics](basics.en.md)

</details>

<details><summary>9. Gotcha: is an anemic model always evil?</summary>

No: for simple data without rules it is acceptable; the harm is where rules exist.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. Why is a swallowed exception dangerous?</summary>

A failure turns into a "normal" value, and the caller cannot tell it from a real one.

→ [Basics](basics.en.md)

</details>

<details><summary>11. Where is a universal `catch` acceptable?</summary>

In the application's top-level handler, which logs and completes the request.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>12. How do you fix anti-patterns safely?</summary>

Cover with tests, fix in small steps, run the tests after each step and do not mix with a behavior change.

→ [Advanced theory](advanced.en.md#how-to-fix)

</details>

## Cheat sheet

| Anti-pattern | The cure |
|---|---|
| God Object | split responsibilities |
| Anemic model | rules to the data |
| Service Locator | the constructor |
| Golden hammer | choose for the task |
| Over-engineering | delete the excess |
| Inheritance for code | composition |
| Swallowed exception | an explicit error |

## Related materials

- Before: [basic](basics.en.md) and [advanced theory](advanced.en.md)
- Earlier in the track: [11 · DDD](../11-domain-driven-design/expert.en.md), [08 · Code smells and refactoring](../08-code-smells-and-refactoring/expert.en.md)

## Sources

- [Anti-pattern (Wikipedia)](https://en.wikipedia.org/wiki/Anti-pattern)
- [AnemicDomainModel (Fowler)](https://martinfowler.com/bliki/AnemicDomainModel.html)
- [Service Locator is an Anti-Pattern (Seemann)](https://blog.ploeh.dk/2010/02/03/ServiceLocatorisanAnti-Pattern/)
