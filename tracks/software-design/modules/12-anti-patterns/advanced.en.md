---
title: "Anti-patterns: advanced"
lang: en
track: software-design
kind: module
doc: advanced
slug: 12-anti-patterns
part: 3
tags: [anti-pattern,god-object,anemic-model,service-locator,golden-hammer,over-engineering,inheritance,exception-handling]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Anti-patterns: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md).

## Service Locator

A **Service Locator** is a global registry from which a class pulls its dependencies itself. The dependencies are hidden inside method bodies: the constructor does not say what the class needs, and a test has to configure global state. The detailed analysis, code and a comparison with constructor injection are in [module 07](../07-dependency-injection/advanced.en.md). The acceptable place is the composition root and infrastructure factories.

## The golden hammer

The **golden hammer** is applying one familiar tool to every task: "everything is microservices", "everything is a relational database", "everything is the Strategy pattern". The cure is to choose a tool for the task and record the trade-offs ([choosing an architecture](../../../system-design/modules/11-architecture-styles/overview.en.md)).

## Over-engineering

**Over-engineering** is abstractions and flexibility that are not needed now: an interface with one implementation, a factory for a constant, configurable everything. It is tied to the principles of [YAGNI and KISS](../02-core-principles/advanced.en.md): add an abstraction when a second reason to change appears, not "for growth".

| Sign | Question to ask |
|---|---|
| An interface with one implementation without tests or substitution | why is it needed now? |
| Layers that only pass a call along | what do they do? |
| "Future" parameters nobody changes | who uses them? |
| A pattern for the pattern's sake | what problem does it solve here? |

The opposite extreme is **under-engineering**: coupled code without boundaries. The balance is refactoring as the need appears.

## Singleton as global state

A Singleton ([03](../03-creational-patterns/advanced.en.md)) turns into an anti-pattern when used as a hidden global variable: classes reach for it directly, the dependency is invisible, and tests affect each other. Leave the "one instance" lifetime to the dependency injection container and pass the dependency to consumers explicitly.

## How to fix

1. **Cover the behavior with tests** so refactoring is safe.
2. **Name the problem:** the smell and the anti-pattern ([08](../08-code-smells-and-refactoring/advanced.en.md)).
3. **Fix in small steps:** extract a method, extract a class, replace inheritance with delegation.
4. **Run the tests after each step.**
5. **Do not mix** refactoring and behavior change in one commit.

## How to choose

| What is visible in the code | Anti-pattern | The first step |
|---|---|---|
| A huge "manager" class | God Object | extract a responsibility into a class |
| A class of properties and a `*Service` next to it | anemic model | move a rule into the entity |
| A class inherits a collection | inheritance for code | replace with a field |
| An empty `catch` | swallowed exception | catch a specific one and handle it |
| `Locator.Get<T>()` inside methods | Service Locator | constructor injection |
| An interface and a factory for one constant | over-engineering | delete the excess |

## Best practices

- Name the anti-pattern in review and propose a concrete fix.
- Fix under the protection of tests and in small steps.
- Check whether the "anti-pattern" really hurts in this place.
- Complicate the design when there is a reason, not in advance.

## Common mistakes

- ❌ Treating any pattern or Singleton as evil → ✅ assess the harm in context.
- ❌ Rewriting everything "properly" → ✅ refactoring in small steps.
- ❌ Catching `Exception` everywhere "so it does not crash" → ✅ catch where you know what to do.

## Related materials

- Before: [basic theory](basics.en.md), [07 · Dependency injection](../07-dependency-injection/advanced.en.md), [08 · Code smells and refactoring](../08-code-smells-and-refactoring/advanced.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Anti-pattern (Wikipedia)](https://en.wikipedia.org/wiki/Anti-pattern)
- [Service Locator is an Anti-Pattern (Seemann)](https://blog.ploeh.dk/2010/02/03/ServiceLocatorisanAnti-Pattern/)
- [Golden hammer (Wikipedia)](https://en.wikipedia.org/wiki/Law_of_the_instrument)
- [Yagni (Fowler)](https://martinfowler.com/bliki/Yagni.html)
