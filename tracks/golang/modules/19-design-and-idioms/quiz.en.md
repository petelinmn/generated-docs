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
updated: 2026-12-08
---

# Quiz: 19 · Design and idioms

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where is an interface usually declared?

- A) Always in `main`
- B) In the consuming package
- C) In the implementing package
- D) In a shared `interfaces` package

<details><summary>Answer</summary>

**B.** It then holds only what is needed.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A good package name:

- A) `common`
- B) `models_v2`
- C) `billing`
- D) `utils`

<details><summary>Answer</summary>

**C.** The name says what it provides.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Who can import `internal/x`:

- A) Any module
- B) Only `main`
- C) Only tests
- D) Code within the parent of `internal`

<details><summary>Answer</summary>

**D.** The compiler enforces it.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `var e *MyErr; return e` from a function returning `error`:

- A) Is not `nil`
- B) Is `nil`
- C) Panics at once
- D) A compile error

<details><summary>Answer</summary>

**A.** The interface has a type set.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `x, err := f()` inside an `if` with outer `x`, `err`:

- A) A panic
- B) Declares new variables
- C) Assigns the outer ones
- D) A compile error

<details><summary>Answer</summary>

**B.** This is shadowing.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `defer f.Close()` in a loop over a thousand files:

- A) Never close
- B) A compile error
- C) Files stay open until the function ends
- D) Close each iteration

<details><summary>Answer</summary>

**C.** Move the body into a function.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The zero value of `sync.Mutex`:

- A) Needs `New`
- B) Is locked
- C) Panics on `Lock`
- D) A ready, unlocked mutex

<details><summary>Answer</summary>

**D.** A useful zero value.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A library function got invalid input:

- A) Return an error
- B) Call `os.Exit`
- C) Call `log.Fatal`
- D) Silently fix it

<details><summary>Answer</summary>

**A.** The caller decides.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Adding a method to an exported interface:

- A) Is impossible
- B) Breaks others' implementations
- C) Is always safe
- D) Breaks only tests

<details><summary>Answer</summary>

**B.** They lack the method.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The official module layout guide:

- A) A mandatory `pkg` directory
- B) There is none
- C) go.dev/doc/modules/layout
- D) The popular project-layout repository

<details><summary>Answer</summary>

**C.** Third-party templates are not a standard.
→ [Expert theory](expert.en.md)

</details>
