---
title: "Quiz: 06 · Directives and pipes"
lang: en
track: angular
kind: module
doc: quiz
slug: 06-directives-and-pipes
part: 1
tags: [angular, directives, pipes]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Quiz: 06 · Directives and pipes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to pass a pipe parameter?

- A) `value | date = 'short'`
- B) `value | date: 'short'`
- C) `value | date('short')`
- D) `date(value, 'short')`

<details><summary>Answer</summary>

**B.** With a colon.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A pipe used without importing:

- A) Works for built-ins
- B) A runtime error
- C) A compile error
- D) The value unchanged

<details><summary>Answer</summary>

**C.** Standalone dependencies.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `arr.push(x)` with a pure pipe over `arr`:

- A) Recomputed
- B) An error
- C) Recomputed twice
- D) Not recomputed

<details><summary>Answer</summary>

**D.** Same reference.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `{{ ok ? 'a' : 'b' | uppercase }}` with `ok = true` prints:

- A) `a`
- B) `A`
- C) `b`
- D) `B`

<details><summary>Answer</summary>

**A.** The pipe applies to `b`.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `*appHasRole="'admin'"` is:

- A) An `@if` block
- B) An `ng-template` with the directive
- C) An attribute with no template
- D) A pipe

<details><summary>Answer</summary>

**B.** Shorthand.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Is hiding a button by role a security measure?

- A) Only in production
- B) Only with SSR
- C) No, the server must check
- D) Yes

<details><summary>Answer</summary>

**C.** The client is user-controlled.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 A host directive input not listed in `inputs`:

- A) Is accessible by its name
- B) Causes an error
- C) Becomes an attribute
- D) Is not accessible from outside

<details><summary>Answer</summary>

**D.** Exposure is explicit.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 What does `exportAs` do?

- A) Lets `#ref="name"` reach the directive
- B) Exports it from the file
- C) Renames the selector
- D) Makes it global

<details><summary>Answer</summary>

**A.** A template name.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Which directives are marked deprecated?

- A) All attribute directives
- B) `NgIf`, `NgForOf`, `NgSwitch`
- C) `NgClass`, `NgStyle`
- D) `NgTemplateOutlet`

<details><summary>Answer</summary>

**B.** Replaced by blocks.
→ [Expert theory](expert.en.md)

</details>
