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
updated: 2026-12-08
---

# Quiz: 06 · Directives and pipes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does the `[appHighlight]` selector match?

- A) All elements
- B) Elements with that attribute
- C) The `appHighlight` tag
- D) A CSS class

<details><summary>Answer</summary>

**B.** Brackets mean an attribute.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to pass a pipe parameter?

- A) `date(value, 'short')`
- B) `value | date = 'short'`
- C) `value | date: 'short'`
- D) `value | date('short')`

<details><summary>Answer</summary>

**C.** With a colon.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A pipe used without importing:

- A) The value unchanged
- B) Works for built-ins
- C) A runtime error
- D) A compile error

<details><summary>Answer</summary>

**D.** Standalone dependencies.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `arr.push(x)` with a pure pipe over `arr`:

- A) Not recomputed
- B) Recomputed
- C) An error
- D) Recomputed twice

<details><summary>Answer</summary>

**A.** Same reference.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `{{ ok ? 'a' : 'b' | uppercase }}` with `ok = true` prints:

- A) `B`
- B) `a`
- C) `A`
- D) `b`

<details><summary>Answer</summary>

**B.** The pipe applies to `b`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `*appHasRole="'admin'"` is:

- A) A pipe
- B) An `@if` block
- C) An `ng-template` with the directive
- D) An attribute with no template

<details><summary>Answer</summary>

**C.** Shorthand.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Is hiding a button by role a security measure?

- A) Yes
- B) Only in production
- C) Only with SSR
- D) No, the server must check

<details><summary>Answer</summary>

**D.** The client is user-controlled.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A host directive input not listed in `inputs`:

- A) Is not accessible from outside
- B) Is accessible by its name
- C) Causes an error
- D) Becomes an attribute

<details><summary>Answer</summary>

**A.** Exposure is explicit.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What does `exportAs` do?

- A) Makes it global
- B) Lets `#ref="name"` reach the directive
- C) Exports it from the file
- D) Renames the selector

<details><summary>Answer</summary>

**B.** A template name.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Which directives are marked deprecated?

- A) `NgTemplateOutlet`
- B) All attribute directives
- C) `NgIf`, `NgForOf`, `NgSwitch`
- D) `NgClass`, `NgStyle`

<details><summary>Answer</summary>

**C.** Replaced by blocks.
→ [Expert theory](expert.en.md)

</details>
