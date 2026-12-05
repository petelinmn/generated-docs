---
title: "Quiz: ts-pattern"
lang: en
track: typescript
kind: library
doc: quiz
slug: ts-pattern
part: 2
tags: [ts-pattern,pattern-matching,discriminated-unions,exhaustive,typescript]
versions: "ts-pattern 5.9.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: ts-pattern

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `.exhaustive()` do?

- A) Runs tests
- B) Checks that all variants are handled
- C) Picks the first variant
- D) Switches checks off

<details><summary>Answer</summary>

**B.** A gap is a compile error.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `.otherwise` do?

- A) Checks completeness
- B) Throws an error
- C) The default branch
- D) Repeats `.with`

<details><summary>Answer</summary>

**C.** It does not check completeness.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does a `.with` handler receive?

- A) Always `unknown`
- B) Only the index
- C) The pattern string
- D) The value narrowed by the pattern

<details><summary>Answer</summary>

**D.** In the `circle` branch `r` is available.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which branch runs if several match?

- A) The first matching one
- B) The last one
- C) All of them
- D) A random one

<details><summary>Answer</summary>

**A.** Branch order matters.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `P.select()` do?

- A) Creates an array
- B) Passes the selected part of the value to the handler
- C) Chooses a random branch
- D) Removes a field

<details><summary>Answer</summary>

**B.** Instead of the whole value.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How do you write "any of the values"?

- A) `a | b` as a value
- B) `P.all`
- C) `P.union(a, b)`
- D) `P.or(a, b)` in one line

<details><summary>Answer</summary>

**C.** Combines values in a pattern.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `isMatching(pattern)` return?

- A) A zod schema
- B) A boolean at once
- C) An array of errors
- D) A type guard

<details><summary>Answer</summary>

**D.** A function that checks a value.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What happens if types are bypassed with a cast and a variant is missed?

- A) `.exhaustive()` throws at run time
- B) `undefined` is returned
- C) Nothing
- D) `otherwise` is chosen

<details><summary>Answer</summary>

**A.** This is a run-time safeguard.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is `.otherwise` dangerous on unions?

- A) It changes the type
- B) A new variant causes no compile error
- C) It is slow
- D) It is forbidden

<details><summary>Answer</summary>

**B.** `.exhaustive()` notices a new variant.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 When is `switch` preferable?

- A) When patterns are needed
- B) Never
- C) In a hot loop with simple values
- D) With nested objects

<details><summary>Answer</summary>

**C.** `match` creates objects and goes through branches.
→ [Expert theory](expert.en.md)

</details>
