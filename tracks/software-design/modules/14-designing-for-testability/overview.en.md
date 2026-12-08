---
title: "Designing for testability"
lang: en
track: software-design
kind: module
doc: overview
slug: 14-designing-for-testability
part: 3
levels: [1, 2, 3, 4]
tags: [testability,test-double,seam,pure-function,functional-core,dependency-injection,stub,spy,mock]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-08
---

# Designing for testability

🌐 [Русский](overview.ru.md) · **English**

> Code is easy to test when its dependencies are visible and replaceable and the logic is separated from I/O: seams, test doubles, pure functions, ports.

## In short

**Testability** is the property of code that lets you check it quickly, deterministically and in isolation. It is determined by design, not by the test framework. Three techniques give almost everything. A **seam** is a place where behavior is replaced without changing code: a parameter, an interface, a delegate. A **test double** is a substitute for a dependency: a stub, a spy, a fake. A **pure function** has a result that depends only on its arguments, with no side effects. Hidden dependencies (the current time, randomness, network, database) make a test unstable. Bring them out through [dependency injection](../07-dependency-injection/overview.en.md) and separate logic from I/O, as in [ports and adapters](../10-architectural-patterns/overview.en.md).

## Key ideas

- **A hidden dependency is the test's enemy:** time, randomness, network, files.
- **A seam** makes a dependency replaceable without changing code.
- **Doubles:** a stub returns an answer, a spy records calls, a fake is a simplified working implementation.
- **A pure function** is tested without setup and without doubles.
- **A functional core, an imperative shell:** rules in pure functions, I/O at the edges.
- **A test checks behavior,** not the internal implementation.
- **Hard to test means coupled design:** a signal to refactor.

## Minimal example

The clock as a parameter: the test controls time.

```python
from datetime import datetime

# Hidden dependency on the clock: the result depends on when the test runs
class Greeter:
    def hello(self): return "good morning" if datetime.now().hour < 12 else "good afternoon"

# A seam: the clock is passed in, so a test controls it
class TestableGreeter:
    def __init__(self, now): self.now = now
    def hello(self): return "good morning" if self.now().hour < 12 else "good afternoon"

print(TestableGreeter(lambda: datetime(2026, 1, 1, 9)).hello())
print(TestableGreeter(lambda: datetime(2026, 1, 1, 15)).hello())
```

```text
good morning
good afternoon
```

All examples were run on C# (.NET 11) and Python 3.15. Details are in the [basic theory](basics.en.md).

## When to use and when not

| Situation | What to do |
|---|---|
| Code depends on time, randomness, network | move it behind a seam |
| Logic mixed with I/O | extract a pure core |
| You need to check interaction with an external service | a double (a spy) |
| A simple function without dependencies | test directly, without doubles |
| Critical integration behavior | an integration test, not a double |

- ❌ Do not create an interface for every trifle: a seam is needed where a dependency hinders the test.
- ❌ Do not check implementation details: the test will break on refactoring.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | seams, injecting a clock, test doubles |
| [2. Advanced theory](advanced.en.md) | pure functions, the functional core, the test pyramid, what to mock |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design 14-designing-for-testability level 5` |
| 6. Tests | not created yet — `/learn software-design 14-designing-for-testability level 6` |

## Related materials

- Prerequisites: [07 · Dependency injection](../07-dependency-injection/overview.en.md), [10 · Architectural patterns](../10-architectural-patterns/overview.en.md), [13 · Patterns and language idioms](../13-patterns-and-language-idioms/overview.en.md)
- In C#: [Unit testing](../../../csharp/modules/16-testing-unit/overview.en.md)
- [Testing in Go](../../../golang/modules/07-testing/overview.en.md)
- [Go design and idioms](../../../golang/modules/19-design-and-idioms/overview.en.md)
- [Testing in Rust](../../../rust/modules/07-testing/overview.en.md)
- [Rust design and idioms](../../../rust/modules/20-design-and-idioms/overview.en.md)
- [Angular testing](../../../angular/modules/13-testing/overview.en.md)
- [Angular architecture](../../../angular/modules/19-architecture/overview.en.md)
