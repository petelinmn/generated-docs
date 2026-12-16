---
title: "TDD: expert theory"
lang: en
track: testing
kind: module
doc: expert
slug: 04-tdd
part: 1
tags: [tdd, red-green-refactor, unit-testing, refactoring]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# TDD: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## What refactoring means

Changing structure without changing behaviour. It is done only on green tests; the tests do not change meanwhile. If they have to, they were checking the implementation.

## Two strategies

**Inside-out** (classical): start from domain objects and build upwards. **Outside-in** (London): start from the outer behaviour, replacing parts not yet written — this meets [test doubles](../03-test-doubles/overview.en.md). BDD writes the outer behaviour as Given — When — Then scenarios.

## What research says

Data on the effect of TDD on quality and speed is mixed and depends on teams and tasks. The reliable effect of the practice is that tests do get written and the code turns out testable.

## Reference

| Step | Allowed | Not allowed |
|---|---|---|
| red | one new test | writing code "for later" |
| green | any simple solution | changing tests to make them pass |
| refactor | changing the structure of code and tests | adding behaviour |

| Sign | Means |
|---|---|
| the test is green at once | it checks nothing new or the behaviour exists |
| complex setup | the code has many dependencies |
| many tests fail | tests are tied to the implementation or the step is too big |

## Gotchas

### Gotcha 1. A skipped red

A test that never failed may check nothing.

### Gotcha 2. Refactoring forgotten

A patchwork of code remains: the third step is mandatory.

### Gotcha 3. Coverage as the goal

TDD gives high coverage, but the number itself guarantees no checks.

## Code review checklist

- [ ] The test came with the change
- [ ] The test describes behaviour, not methods
- [ ] A fix has a reproducing test
- [ ] The implementation is no more complex than the tests require
- [ ] There was refactoring after green
- [ ] Tests are fast and run all the time

## Interview questions

**1. What is TDD?**

<details><summary>Answer</summary>

The test before the code, in red — green — refactor cycles.

</details>

**2. Why see red?**

<details><summary>Answer</summary>

To make sure the test can fail and checks the right thing.

</details>

**3. What is triangulation?**

<details><summary>Answer</summary>

Adding a second example to force generalisation.

</details>

**4. What is refactoring?**

<details><summary>Answer</summary>

Improving structure without changing behaviour.

</details>

**5. Trick: does TDD guarantee good design?**

<details><summary>Answer</summary>

No, only testability and fast feedback.

</details>

**6. How to fix a bug with TDD?**

<details><summary>Answer</summary>

First a failing test, then the fix.

</details>

**7. What is BDD?**

<details><summary>Answer</summary>

Describing behaviour with Given — When — Then scenarios in the language of the domain.

</details>

**8. When is TDD awkward?**

<details><summary>Answer</summary>

Exploratory code, visual layout.

</details>

**9. How does outside-in differ from inside-out?**

<details><summary>Answer</summary>

The direction: from outer behaviour or from domain objects.

</details>

**10. What to do if red lasts long?**

<details><summary>Answer</summary>

Make the step smaller.

</details>

## Cheat sheet

```text
red      -> one failing test
green    -> simplest code that passes
refactor -> clean up, tests stay green
bug      -> first a test that reproduces it
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Martin Fowler: Test Driven Development](https://martinfowler.com/bliki/TestDrivenDevelopment.html)
- [Martin Fowler: Test Coverage](https://martinfowler.com/bliki/TestCoverage.html)
