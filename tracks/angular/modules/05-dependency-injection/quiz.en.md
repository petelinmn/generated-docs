---
title: "Quiz: 05 · Dependency injection"
lang: en
track: angular
kind: module
doc: quiz
slug: 05-dependency-injection
part: 1
tags: [angular, dependency-injection, services]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Quiz: 05 · Dependency injection

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `inject()` inside a click handler:

- A) Creates a new instance
- B) Throws
- C) Works
- D) Returns `null`

<details><summary>Answer</summary>

**B.** There is no context.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A class with `@Injectable()`, no `providedIn`, no provider:

- A) `undefined`
- B) A compile error
- C) An error on injection
- D) It is created anyway

<details><summary>Answer</summary>

**C.** No provider.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to provide a configuration string?

- A) An interface as the token
- B) `useClass: String`
- C) `@Service()`
- D) An `InjectionToken` with `useValue`

<details><summary>Answer</summary>

**D.** A runtime key is needed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `{ provide: X, useClass: Store }` with `Store` already provided:

- A) A second instance
- B) The same one
- C) An error
- D) It replaces `Store`

<details><summary>Answer</summary>

**A.** Use `useExisting` for an alias.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Component `providers`, component used twice:

- A) The root one is used
- B) Two service instances
- C) One
- D) An error

<details><summary>Answer</summary>

**B.** Each element has its own.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `inject(T, { skipSelf: true })` starts searching:

- A) At the root
- B) Only in itself
- C) At the parent
- D) At itself

<details><summary>Answer</summary>

**C.** It skips its own injector.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 A projected component and the wrapper's `viewProviders`:

- A) Sees them
- B) Sees them with `optional`
- C) A compile error
- D) Does not see them

<details><summary>Answer</summary>

**D.** The own view only.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 Can an interface be a token?

- A) No, it does not exist at run time
- B) Yes
- C) Only with `useValue`
- D) Only in tests

<details><summary>Answer</summary>

**A.** Types are erased.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Two services inject each other:

- A) It works lazily
- B) A circular dependency error
- C) An infinite loop
- D) One gets `null`

<details><summary>Answer</summary>

**B.** Angular detects the cycle.
→ [Expert theory](expert.en.md)

</details>
