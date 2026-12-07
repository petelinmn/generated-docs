---
title: "Quiz: 19 · Design and idioms"
lang: en
track: golang
kind: module
doc: quiz
slug: 19-design-and-idioms
part: 3
tags: [golang, project-layout, api-design, dependency-injection, idioms]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Quiz: 19 · Design and idioms

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A good package name:

- A) `models_v2`
- B) `billing`
- C) `utils`
- D) `common`

<details><summary>Answer</summary>

**B.** The name says what it provides.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Who can import `internal/x`:

- A) Only `main`
- B) Only tests
- C) Code within the parent of `internal`
- D) Any module

<details><summary>Answer</summary>

**C.** The compiler enforces it.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `var e *MyErr; return e` from a function returning `error`:

- A) Is `nil`
- B) Panics at once
- C) A compile error
- D) Is not `nil`

<details><summary>Answer</summary>

**D.** The interface has a type set.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `x, err := f()` inside an `if` with outer `x`, `err`:

- A) Declares new variables
- B) Assigns the outer ones
- C) A compile error
- D) A panic

<details><summary>Answer</summary>

**A.** This is shadowing.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `defer f.Close()` in a loop over a thousand files:

- A) A compile error
- B) Files stay open until the function ends
- C) Close each iteration
- D) Never close

<details><summary>Answer</summary>

**B.** Move the body into a function.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 The zero value of `sync.Mutex`:

- A) Is locked
- B) Panics on `Lock`
- C) A ready, unlocked mutex
- D) Needs `New`

<details><summary>Answer</summary>

**C.** A useful zero value.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 A library function got invalid input:

- A) Call `os.Exit`
- B) Call `log.Fatal`
- C) Silently fix it
- D) Return an error

<details><summary>Answer</summary>

**D.** The caller decides.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 Adding a method to an exported interface:

- A) Breaks others' implementations
- B) Is always safe
- C) Breaks only tests
- D) Is impossible

<details><summary>Answer</summary>

**A.** They lack the method.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The official module layout guide:

- A) There is none
- B) go.dev/doc/modules/layout
- C) The popular project-layout repository
- D) A mandatory `pkg` directory

<details><summary>Answer</summary>

**B.** Third-party templates are not a standard.
→ [Expert theory](expert.en.md)

</details>
