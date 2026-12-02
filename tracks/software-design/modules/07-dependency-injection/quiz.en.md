---
title: "Quiz: dependency injection"
lang: en
track: software-design
kind: module
doc: quiz
slug: 07-dependency-injection
part: 2
tags: [dependency-injection,inversion-of-control,ioc-container,composition-root,service-locator,lifetimes]
versions: "C# 15 (.NET 11, Microsoft.Extensions.DependencyInjection 11.0.0); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: dependency injection

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is dependency injection?

- A) Inheriting from a base class of dependencies
- B) An object receives its dependencies from outside instead of creating them itself
- C) Keeping all objects in a global registry
- D) Automatic copying of objects

<details><summary>Answer</summary>

**B.** Dependencies are most often passed through the constructor.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where should the composition root be?

- A) Inside a container available to all classes
- B) In a static locator class
- C) One place at the entry of the application
- D) In every business class

<details><summary>Answer</summary>

**C.** Only there are concrete classes known.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does the Scoped lifetime guarantee in the web?

- A) One instance per application
- B) A new instance on every access
- C) One instance per thread
- D) One instance per request

<details><summary>Answer</summary>

**D.** Singleton is one per application, Transient is new every time.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is wrong with a service locator?

- A) It hides dependencies: they are not visible in the signature, errors appear at run time
- B) It is slower than a container
- C) It does not work in tests
- D) It does not support interfaces

<details><summary>Answer</summary>

**A.** An explicit constructor reports the problem at once.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Is a DI container needed to use dependency injection?

- A) No, but then a static class is needed
- B) No: you can assemble the graph by hand in the composition root
- C) Yes: DI is impossible without a container
- D) Yes, but only for interfaces

<details><summary>Answer</summary>

**B.** This is called pure DI.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What is a captive dependency?

- A) A transient created twice
- B) A cycle between two services
- C) A singleton that holds a scoped service longer than intended
- D) A service with two constructors

<details><summary>Answer</summary>

**C.** It is found by scope validation (`ValidateScopes`).
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does a request for one service return if `Email` and then `Sms` are registered for `INotifier`?

- A) `Email` — the first
- B) An exception about ambiguity
- C) A random one of the two
- D) `Sms` — the last registration

<details><summary>Answer</summary>

**D.** `GetServices` returns both in registration order.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How should the cycle `A → B → A` be cured?

- A) Revisit the design: extract the common part into a third class or replace a link with an event
- B) Make both services singletons
- C) Inject `A` into `B` through a property so the cycle "disappears"
- D) Register them as transient

<details><summary>Answer</summary>

**A.** A property or `Lazy<T>` workaround only hides too strong a coupling.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does a constructor with seven parameters mean?

- A) A service locator is needed
- B) The class most likely does too much (violates SRP)
- C) The container is broken
- D) One more interface is needed

<details><summary>Answer</summary>

**B.** Split the class instead of hiding dependencies.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How is DI done in a small Python project?

- A) Through module-level globals
- B) Through multiple inheritance
- C) With constructor and function parameters, `functools.partial` when needed
- D) Only through a third-party container

<details><summary>Answer</summary>

**C.** The dynamics of the language make a container optional.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What will `TryAddSingleton<INotifier, Push>()` do if `INotifier` is already registered?

- A) Replace the previous registration
- B) Add a second registration
- C) Throw an exception
- D) Nothing: the registration is ignored

<details><summary>Answer</summary>

**D.** The method adds the service only if its type is not yet registered.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why can't you rely on the container to "figure out" lifetimes by itself?

- A) Without scope validation a singleton capturing a scoped service gives no error and leads to silent bugs
- B) The container always creates everything as transient
- C) Lifetime cannot be set at registration
- D) Singleton and scoped are syntactically incompatible

<details><summary>Answer</summary>

**A.** In .NET validation is on by default only in the development environment; in other cases you enable it explicitly.
→ [Expert theory](expert.en.md)

</details>
