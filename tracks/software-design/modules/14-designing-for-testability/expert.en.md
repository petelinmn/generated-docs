---
title: "Designing for testability: expert"
lang: en
track: software-design
kind: module
doc: expert
slug: 14-designing-for-testability
part: 3
tags: [testability,test-double,seam,pure-function,functional-core,dependency-injection,stub,spy,mock]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Designing for testability: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory.

## Reference

### Kinds of test doubles

| Double | Purpose | Checks | Fragility |
|---|---|---|---|
| Dummy | fills a parameter, not used | nothing | none |
| Stub | returns given answers | the state of the result | low |
| Spy | records calls | the fact of a call | medium |
| Fake | a working simplified implementation | the state of the result | low |
| Mock | given expectations of calls | the interaction protocol | high |

### Ways to create a seam

| Way | Example | Note |
|---|---|---|
| A function parameter | `Func<DateTime>` | the simplest, no interface |
| An interface | `IMailer` | several methods |
| Constructor injection | `Signup(IMailer)` | explicit dependencies |
| A platform abstraction | `TimeProvider` in .NET | a ready replacement for the clock |
| A default parameter | `now=datetime.now` in Python | convenient in simple cases |

### Signs of poor testability

| Sign | Cause |
|---|---|
| A test must be run at a certain time | hidden time |
| Tests depend on order | shared state |
| The whole application is started for a test | high coupling |
| A huge number of doubles in a test | the class does too much ([12](../12-anti-patterns/overview.en.md)) |

## Internals

- **A seam works because the dependency comes from outside:** the test supplies another implementation and the code does not change (verified: the same `TestableGreeter` gave both answers).
- **A stub and a spy differ in what they check:** a stub supplies an answer, a spy lets you check the calls made (verified with `StubMailer` and `SpyMailer`).
- **A pure function is deterministic:** the same input gives the same result (verified: `Total`).
- **A double by default replaces all the behavior of a dependency,** so a test with a double does not prove that the real dependency works.

## Gotchas

### 1. The test passes while the system is broken

If a mock is configured the way you think the dependency works, the test checks your idea, not reality. Complement unit tests with integration ones.

### 2. A mock breaks on refactoring

A mock expecting a specific sequence of calls fails after a harmless rewrite of the implementation. Check the result, not the sequence.

### 3. A default clock in the constructor

A default value is computed once when the function is defined: writing `now=datetime.now()` (with parentheses) freezes time at the definition moment. Pass the function itself, not its result.

### 4. Test code in the production implementation

`if (isTest)` flags in code make tests false. Replacement must go through a seam, not through branching.

### 5. Static calls

A `static` method with an external effect cannot be replaced without changing it. Wrap it in an interface or pass a delegate.

## Trade-offs and alternatives

- **An interface against a delegate:** a delegate is shorter for one method, an interface is better for several.
- **A mock framework against a hand-written double:** a framework saves code, a hand-written one is easier to read and debug.
- **Many unit tests against integration ones:** unit tests are fast, integration ones catch joint errors; you need both.
- **Design for tests against simplicity:** do not introduce seams without a reason: every seam is an abstraction paid for in readability ([anti-patterns](../12-anti-patterns/overview.en.md)).

## Interview questions

<details><summary>1. What is code testability?</summary>

The ability to check code quickly, deterministically and in isolation; determined by design: visible replaceable dependencies and separated logic.

→ [Basics](basics.en.md#what-makes-code-untestable)

</details>

<details><summary>2. What is a seam?</summary>

A point where behavior is replaced without changing code: a parameter, an interface, a delegate.

→ [Basics](basics.en.md#a-seam-the-clock-as-a-parameter)

</details>

<details><summary>3. How does a stub differ from a spy?</summary>

A stub returns a given answer, a spy records calls for checking.

→ [Basics](basics.en.md#test-doubles)

</details>

<details><summary>4. How does a fake differ from a mock?</summary>

A fake is a working simplified implementation and checks the result; a mock sets expectations of calls and checks the protocol.

→ [Advanced theory](advanced.en.md#a-mock-or-a-fake)

</details>

<details><summary>5. What is a pure function and why is it convenient for tests?</summary>

The result depends only on the arguments, with no side effects; a test needs no setup and no doubles.

→ [Advanced theory](advanced.en.md#pure-functions-and-the-functional-core)

</details>

<details><summary>6. What is "functional core, imperative shell"?</summary>

Rules in pure functions, I/O in a thin shell at the edges.

→ [Advanced theory](advanced.en.md#pure-functions-and-the-functional-core)

</details>

<details><summary>7. What should be replaced and what not?</summary>

The boundaries of the system (time, network, DB); your own pure logic and standard library types are not replaced.

→ [Advanced theory](advanced.en.md#what-to-replace-and-what-not)

</details>

<details><summary>8. Gotcha: what is wrong with `now=datetime.now()` as a default parameter?</summary>

The value is computed once when the function is defined and time freezes. Pass the function `datetime.now`, not the result.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>9. Why can a test with a mock pass while the system is broken?</summary>

A mock checks your idea of the dependency, not the real dependency.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. What is the test pyramid for?</summary>

Many fast unit tests, fewer integration ones, few end-to-end: a balance of speed and coverage.

→ [Advanced theory](advanced.en.md#the-test-pyramid)

</details>

<details><summary>11. What does a large number of doubles in a test say about the design?</summary>

The class does too much or is coupled to many dependencies.

→ [Expert theory](expert.en.md#reference)

</details>

<details><summary>12. Why must `if (isTest)` not appear in production code?</summary>

The test checks a different branch than production; replacement must go through a seam.

→ [Expert theory](expert.en.md#gotchas)

</details>

## Cheat sheet

| Task | Technique |
|---|---|
| Time, randomness | a seam (a parameter) |
| A dependency's answer | a stub |
| The fact of a call | a spy |
| Light storage | a fake |
| Rules | pure functions |

## Related materials

- Before: [basic](basics.en.md) and [advanced theory](advanced.en.md)
- Earlier in the track: [13 · Patterns and language idioms](../13-patterns-and-language-idioms/expert.en.md), [12 · Anti-patterns](../12-anti-patterns/expert.en.md)

## Sources

- [Unit testing best practices — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices)
- [TestDouble (Fowler)](https://martinfowler.com/bliki/TestDouble.html)
- [Mocks Aren't Stubs (Fowler)](https://martinfowler.com/articles/mocksArentStubs.html)
