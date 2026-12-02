---
title: "Code smells and refactoring: expert"
lang: en
track: software-design
kind: module
doc: expert
slug: 08-code-smells-and-refactoring
part: 2
tags: [code-smells,refactoring,characterization-test,extract-method,primitive-obsession,technical-debt]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Code smells and refactoring: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory.

## Reference

### A catalogue of smells

| Group | Smell | Essence |
|---|---|---|
| Bloaters | Long Method, Large Class, Long Parameter List, Primitive Obsession, Data Clumps | the code is too big |
| Object-orientation abusers | Switch Statements, Refused Bequest, Temporary Field | incorrect use of objects |
| Change preventers | Divergent Change, Shotgun Surgery | one change needs many edits |
| Dispensables | Dead Code, Duplicate Code, Speculative Generality, Lazy Class, Data Class | code that is not needed |
| Couplers | Feature Envy, Inappropriate Intimacy, Message Chains, Middle Man | classes are too coupled |

### Main techniques

| Technique | Cures |
|---|---|
| Extract Method | a long method, duplication |
| Extract Class | a large class |
| Move Method / Move Field | feature envy |
| Replace Conditional with Polymorphism | a `switch` on a type |
| Introduce Parameter Object | data clumps, a long parameter list |
| Replace Primitive with Object | primitive obsession |
| Rename | unclear names |
| Inline Method / Inline Class | redundant wrappers, a lazy class |
| Replace Magic Number with Constant | "magic" numbers |
| Hide Delegate | call chains (the law of Demeter) |

### Idioms: C# and Python

| Technique | C# | Python |
|---|---|---|
| A value object | `record`, `readonly struct` | a `frozen` `dataclass`, `NamedTuple` |
| A parameter object | a `record` with validation in the constructor | a `dataclass` with `__post_init__` |
| Automated refactoring | an IDE (Rider, Visual Studio) | an IDE (PyCharm, VS Code) |
| A characterization test | xUnit, snapshots | pytest, snapshots |

## Internals

- **Smells are heuristics, not metrics:** metrics (method length, cyclomatic complexity) only hint where to look.
- **Refactoring preserves "observable behaviour":** what clients see through the public contract. The internal structure changes, the contract does not.
- **The safety of refactoring is behaviour coverage by tests,** not line coverage: the characterization test in the example compared 112 inputs (verified).
- **Automated IDE refactorings rely on parsing the syntax tree and the semantic model,** so a rename changes all references consistently while text replacement does not.

## Gotchas

### 1. Refactoring "fixes" odd behaviour

By changing `> 90` to `>= 90` you change the result for 90 points. Until the behaviour is discussed, it is kept (verified: `90 -> B`, `91 -> A`).

### 2. Reordering calculations changes the result

`(a + b) + c` and `a + (b + c)` for `double` can differ (verified: `0.6000000000000001` and `0.6`). Do not "simplify" floating-point expressions without precision tests.

### 3. Lazy evaluation changes side effects

A LINQ expression runs on enumeration and repeats side effects on repeated enumeration; a Python generator is single-use (verified: 4 calls instead of 2, the second pass gives 0).

### 4. Extract Method and shared state

An extracted method that changes class fields makes the order of calls part of a hidden contract. If the extracted part depends on shared state, perhaps it should be extracted into a separate class.

### 5. Renaming and reflection

An automated rename does not see strings (property names for serialization, configuration keys, names in SQL). Check such places with a search.

## Trade-offs and alternatives

- **Refactoring against rewriting:** a rewrite loses accumulated bug fixes; gradual refactoring is safer but needs tests.
- **Many small methods against local clarity:** excessive splitting worsens readability.
- **A pattern against simple code:** add a pattern when it removes real pain.
- **Refactoring now against later:** fix small smells at once, large ones by plan.
- **Metrics against reading code:** metrics hint, a human decides the meaning.

## Interview questions

<details><summary>1. What is a code smell?</summary>

A superficial sign of a possible design problem (a long method, a `switch` on a type). It is a reason to look closer, not a bug.

→ [Basics](basics.en.md#why-refactoring-is-needed)

</details>

<details><summary>2. What is refactoring and how does it differ from rewriting?</summary>

Changing structure without changing observable behaviour, in small steps under test protection. Rewriting creates the code anew.

→ [Basics](basics.en.md#refactoring-without-losing-behaviour)

</details>

<details><summary>3. What must be done before refactoring?</summary>

Pin the behaviour with tests; for legacy code, with characterization tests.

→ [Advanced theory](advanced.en.md#characterization-tests)

</details>

<details><summary>4. What is a characterization test?</summary>

A test that pins the actual behaviour of existing code (the "golden master" method) to notice changes during refactoring.

→ [Advanced theory](advanced.en.md#characterization-tests)

</details>

<details><summary>5. Gotcha: should odd behaviour be fixed during refactoring?</summary>

No. Keep it, pin it with a test and fix it in a separate step after a discussion.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>6. What does Extract Method cure?</summary>

Long methods and duplication: a fragment is extracted into a method with a telling name.

→ [Basics](basics.en.md#extract-method--a-long-method)

</details>

<details><summary>7. How do you get rid of a `switch` on a type?</summary>

Replace conditional branching with polymorphism: each branch becomes a class (or Strategy/State) if variants grow.

→ [Basics](basics.en.md#replace-conditional-with-polymorphism--a-switch-on-a-type)

</details>

<details><summary>8. What is primitive obsession?</summary>

Using `decimal`, `string` and `int` where a domain concept exists (money, an email, a range). Cured with value objects.

→ [Basics](basics.en.md#replace-primitive-with-object--primitive-obsession)

</details>

<details><summary>9. Gotcha: can replacing a loop with LINQ change behaviour?</summary>

Yes: LINQ is deferred and repeats side effects on every enumeration. Materialize the result if that matters.

→ [Advanced theory](advanced.en.md#gotchas-during-refactoring)

</details>

<details><summary>10. Gotcha: why can reordering summands change the result?</summary>

Floating-point addition is not associative: `(0.1 + 0.2) + 0.3` and `0.1 + (0.2 + 0.3)` give different values.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>11. What is technical debt and when is it acceptable?</summary>

Accumulated compromises that make changes more expensive. A conscious debt that is recorded and has a repayment plan is acceptable.

→ [Advanced theory](advanced.en.md#technical-debt)

</details>

<details><summary>12. What is the "two hats" rule about?</summary>

At any moment you either add functionality or refactor: do not mix them in one step or commit.

→ [Advanced theory](advanced.en.md#the-refactoring-process)

</details>

## Cheat sheet

| Smell | Technique |
|---|---|
| Long method | Extract Method |
| `switch` on a type | polymorphism |
| Primitives instead of concepts | a value object |
| The same parameters | Parameter Object |
| A method envies data | Move Method |
| No tests | characterization tests |

## Related materials

- Before: [basic](basics.en.md) and [advanced theory](advanced.en.md)
- Next module: [09 · Data access patterns](../09-data-access-patterns/overview.en.md)
- Earlier in the track: [07 · Dependency injection](../07-dependency-injection/expert.en.md)

## Sources

- [Refactoring Catalog (Martin Fowler)](https://refactoring.com/catalog/)
- [Code smell (Wikipedia)](https://en.wikipedia.org/wiki/Code_smell)
- [Floating point arithmetic: issues and limitations — Python](https://docs.python.org/3/tutorial/floatingpoint.html)
