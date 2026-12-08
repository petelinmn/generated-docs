---
title: "Dependency injection and inversion of control"
lang: en
track: software-design
kind: module
doc: overview
slug: 07-dependency-injection
part: 2
levels: [1, 2, 3, 4]
tags: [dependency-injection,inversion-of-control,ioc-container,composition-root,service-locator,lifetimes]
versions: "C# 15 (.NET 11, Microsoft.Extensions.DependencyInjection 11.0.0); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-08
---

# Dependency injection and inversion of control

🌐 [Русский](overview.ru.md) · **English**

> How an object gets what it depends on: from outside rather than creating it itself. Constructor injection, the composition root, a container, service lifetimes and why a service locator is considered an anti-pattern.

## In short

**Dependency injection** (DI) is a technique in which an object receives its dependencies from outside (most often through the constructor) instead of creating them itself. It is the practical form of the [dependency inversion principle](../01-solid/overview.en.md): a class depends on an interface, and whoever assembles the program supplies the concrete implementation. **Inversion of control** (IoC) is a more general idea: it is not your code that calls the library but the framework that calls your code. A **container** automates assembling the object graph, the **composition root** is the single place where that graph is assembled.

## Key ideas

- **A dependency comes from outside**: a class declares in its constructor what it needs and is easy to test with a substitute.
- **DI is not a container**: manual assembly in `Main` is DI as well.
- **The composition root**: concrete classes are known in one place only, at the entry of the application.
- **Every service has its own lifetime**: singleton, scoped, transient; lifetime mistakes produce hard-to-find bugs.
- **A service locator is an anti-pattern**: it hides dependencies and moves errors to run time.
- **Many constructor parameters are a signal**: the class does too much ([SRP](../01-solid/overview.en.md)).
- **In Python a container is rarely needed**: parameters and functions are enough.

## Minimal example

The dependency is not created inside but passed to the constructor, so a test can replace it:

```python
class Smtp:
    def send(self, to: str) -> str:
        return f"smtp -> {to}"


class SignupBad:
    def __init__(self) -> None:
        self._mailer = Smtp()                    # creates its own dependency: cannot be replaced

    def register(self, email: str) -> str:
        return self._mailer.send(email)


class FakeMailer:
    def __init__(self) -> None:
        self.sent = []

    def send(self, to: str) -> str:
        self.sent.append(to)
        return "fake"


class SignupGood:
    def __init__(self, mailer) -> None:          # the dependency comes from outside (constructor injection)
        self._mailer = mailer

    def register(self, email: str) -> str:
        return self._mailer.send(email)


print(SignupBad().register("a@x.io"))            # always real SMTP, even in a test
fake = FakeMailer()
SignupGood(fake).register("a@x.io")              # a test passes a fake
print(f"fake got: {','.join(fake.sent)}")
print(SignupGood(Smtp()).register("a@x.io"))
```

```text
smtp -> a@x.io
fake got: a@x.io
smtp -> a@x.io
```

All examples were run on C# (.NET 11, `Microsoft.Extensions.DependencyInjection` 11.0.0) and Python 3.15. Details are in the [basic theory](basics.en.md).

## When to use and when not

| Need | Approach |
|---|---|
| Swap implementations (a test, another environment) | constructor injection |
| Assemble a large object graph automatically | a container |
| A small program or script | manual assembly in the composition root |
| Get an object "from anywhere" | not needed: that is a service locator |

- ❌ Do not create dependencies with `new` inside business classes.
- ❌ Do not pass the container into classes and do not call `GetService` from business code.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | constructor injection, the composition root, a container, lifetimes, the locator |
| [2. Advanced theory](advanced.en.md) | injection styles, captive dependencies, cycles, several implementations, DI in Python |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design 07-dependency-injection level 5` |
| 6. Tests | not created yet — `/learn software-design 07-dependency-injection level 6` |

## Related materials

- Prerequisites: [01 · SOLID](../01-solid/overview.en.md), [03 · Creational patterns](../03-creational-patterns/overview.en.md)
- Next: [08 · Code smells and refactoring](../08-code-smells-and-refactoring/overview.en.md)
- Analogs: [12 · Anti-patterns](../12-anti-patterns/overview.en.md) (Service Locator)
- In C#: [Dependency injection, configuration, logging](../../../csharp/modules/13-di-config-logging/overview.en.md), [Application architecture](../../../csharp/modules/21-architecture/overview.en.md)
- In Python: [the Python track](../../../python/overview.en.md)
- [Go design and idioms](../../../golang/modules/19-design-and-idioms/overview.en.md)
- [Rust design and idioms](../../../rust/modules/20-design-and-idioms/overview.en.md)
- [Angular dependency injection](../../../angular/modules/05-dependency-injection/overview.en.md)
- [Angular dynamic components and DI](../../../angular/modules/17-dynamic-components-and-advanced-di/overview.en.md)
- [Angular architecture](../../../angular/modules/19-architecture/overview.en.md)
