---
title: "A validation pipeline: scale and edge cases"
lang: en
track: software-design
kind: recipe
doc: expert
slug: validation-pipeline
part: 2
tags: [validation,chain-of-responsibility,pipeline,rules,fail-fast,severity]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# A validation pipeline: scale and edge cases

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [minimal solution](basics.en.md) and the [production-ready solution](advanced.en.md).

## Reference

### Pipeline strategies

| Strategy | Behavior | When |
|---|---|---|
| Collect all | run all rules, return all issues | forms, batch checks |
| Stop at the first error | return the first issue | expensive rules, API limits |
| A link stops | a link stops the chain on failure | dependent rules |
| Rule groups | independent sets by fields | large objects |

### What an issue contains

| Field | Why |
|---|---|
| a field or path (`Email`, `Items[2].Qty`) | show the error next to the right form element |
| a message | text for a human |
| a code | a stable identifier for the UI and translation |
| severity | an error blocks, a warning does not |

### Where to validate

| Place | What to check |
|---|---|
| The API boundary | format, required fields, ranges |
| An application service | scenario rules, uniqueness |
| An entity or aggregate | domain invariants ([DDD](../../modules/11-domain-driven-design/advanced.en.md)) |
| The database | integrity constraints as the last line |

## Internals

- **A link calls the next one and merges the results;** stopping is returning its own issues without calling the next (verified: the order with no customer has no issues about the amount).
- **Rules in a generic pipeline run lazily** (`yield`/a generator) and are collected into a list during validation (verified).
- **Validity is defined by severity:** `valid` is true when there is no error, warnings do not interfere (verified).
- **An external check through an interface** is replaced by a fake in a test (verified with `FakeDirectory`).

## Gotchas

### 1. The order of rules affects messages

With stopping at the first error the user fixes one error at a time. For forms collect all errors.

### 2. A race in the uniqueness check

The check "the email is free" and the subsequent insert are two operations: between them another request may take the email. The final guard is a uniqueness constraint in the database.

### 3. A rule with a side effect

A rule that "along the way" normalizes data makes the result depend on the order and the number of runs. Normalize separately.

### 4. A lazy rule generator runs on enumeration

If a rule returns a lazy sequence and is called but not enumerated, it checks nothing. The pipeline must materialize the results.

### 5. Asynchronous rules

Rules that go to the network or database make the pipeline asynchronous; then cancellation and timeouts must be considered, and independent rules can run in parallel.

## Trade-offs and alternatives

- **Your own pipeline against a library:** a library ([FluentValidation](../../../csharp/libraries/fluentvalidation/overview.en.md)) covers typical cases, your own pipeline is simpler for unusual ones.
- **Exceptions against a result:** a result suits expected input errors, exceptions suit invariant violations.
- **Validation at the boundary against in the entity:** the boundary gives clear errors to the user, the entity guarantees correctness.
- **Declarative attributes against code:** attributes are more compact, code is more expressive for complex rules.

## Interview questions

<details><summary>1. How do you arrange validation so the user sees all errors?</summary>

Rules return issues and the pipeline collects them all instead of throwing on the first.

→ [The minimal solution](basics.en.md)

</details>

<details><summary>2. Which pattern is at the basis?</summary>

Chain of Responsibility: a link checks its part and decides whether to pass on.

→ [Advanced level](advanced.en.md)

</details>

<details><summary>3. Why stop the chain?</summary>

If the next rules assume the current one succeeded: without a customer it is pointless to check the amount.

→ [Advanced level](advanced.en.md)

</details>

<details><summary>4. How does an error differ from a warning?</summary>

An error blocks the operation, a warning is shown and does not block.

→ [Advanced level](advanced.en.md)

</details>

<details><summary>5. How do you test a rule that goes to the database?</summary>

Expose the check through an interface and substitute a fake.

→ [Advanced level](advanced.en.md)

</details>

<details><summary>6. Gotcha: is a uniqueness check in a rule enough?</summary>

No: a race is possible between the check and the insert; a uniqueness constraint in the database is needed.

→ [Expert level](expert.en.md)

</details>

<details><summary>7. What must an issue contain?</summary>

A field, a message, a severity and preferably a stable code.

→ [Expert level](expert.en.md)

</details>

<details><summary>8. Where else to validate besides the pipeline?</summary>

In the entity (domain invariants) and in the database (integrity constraints).

→ [Expert level](expert.en.md)

</details>

<details><summary>9. Why must a rule not change data?</summary>

The result starts to depend on the order and the number of runs.

→ [Expert level](expert.en.md)

</details>

<details><summary>10. When to choose a library and when your own pipeline?</summary>

A library for typical forms and declarations; your own for an unusual chain or minimal dependencies.

→ [Expert level](expert.en.md)

</details>

## Cheat sheet

| What | How |
|---|---|
| A rule | one check, a list of issues |
| A pipeline | collect all or stop |
| A link | may stop the chain |
| Severity | only an error blocks |
| External | through an interface, a fake in the test |

## Related materials

- Before: [the minimal solution](basics.en.md), [production-ready](advanced.en.md)
- Pattern: [06 · Chain of Responsibility](../../modules/06-behavioral-patterns-2/expert.en.md)

## Sources

- [Chain of Responsibility (Refactoring.Guru)](https://refactoring.guru/design-patterns/chain-of-responsibility)
- [Notification (Fowler)](https://martinfowler.com/eaaDev/Notification.html)
- [FluentValidation documentation](https://docs.fluentvalidation.net/en/latest/)
