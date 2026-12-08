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
updated: 2026-12-08
---

# Quiz: 05 · Dependency injection

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Two components inject a `@Service()` class. They get:

- A) An error
- B) One instance
- C) Two instances
- D) A copy on each read

<details><summary>Answer</summary>

**B.** A root singleton.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `inject()` inside a click handler:

- A) Returns `null`
- B) Creates a new instance
- C) Throws
- D) Works

<details><summary>Answer</summary>

**C.** There is no context.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A class with `@Injectable()`, no `providedIn`, no provider:

- A) It is created anyway
- B) `undefined`
- C) A compile error
- D) An error on injection

<details><summary>Answer</summary>

**D.** No provider.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to provide a configuration string?

- A) An `InjectionToken` with `useValue`
- B) An interface as the token
- C) `useClass: String`
- D) `@Service()`

<details><summary>Answer</summary>

**A.** A runtime key is needed.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `{ provide: X, useClass: Store }` with `Store` already provided:

- A) It replaces `Store`
- B) A second instance
- C) The same one
- D) An error

<details><summary>Answer</summary>

**B.** Use `useExisting` for an alias.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Component `providers`, component used twice:

- A) An error
- B) The root one is used
- C) Two service instances
- D) One

<details><summary>Answer</summary>

**C.** Each element has its own.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `inject(T, { skipSelf: true })` starts searching:

- A) At itself
- B) At the root
- C) Only in itself
- D) At the parent

<details><summary>Answer</summary>

**D.** It skips its own injector.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A projected component and the wrapper's `viewProviders`:

- A) Does not see them
- B) Sees them
- C) Sees them with `optional`
- D) A compile error

<details><summary>Answer</summary>

**A.** The own view only.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Can an interface be a token?

- A) Only in tests
- B) No, it does not exist at run time
- C) Yes
- D) Only with `useValue`

<details><summary>Answer</summary>

**B.** Types are erased.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Two services inject each other:

- A) One gets `null`
- B) It works lazily
- C) A circular dependency error
- D) An infinite loop

<details><summary>Answer</summary>

**C.** Angular detects the cycle.
→ [Expert theory](expert.en.md)

</details>
