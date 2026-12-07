---
title: "Quiz: 04 · Interfaces"
lang: en
track: golang
kind: module
doc: quiz
slug: 04-interfaces
part: 1
tags: [golang, interfaces, embedding, type-switch, polymorphism]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Quiz: 04 · Interfaces

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `any` is:

- A) A pointer
- B) An alias of `interface{}`
- C) Dynamic typing like Python
- D) A type with no value

<details><summary>Answer</summary>

**B.** The type is still static.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 For `fmt.Println` to print your type your way:

- A) A struct tag
- B) A `ToString` function
- C) A `String() string` method
- D) A `Print()` method

<details><summary>Answer</summary>

**C.** That is `fmt.Stringer`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `n, ok := v.(int)` when it holds a string:

- A) A panic
- B) Converts the string
- C) A compile error
- D) `0 false`

<details><summary>Answer</summary>

**D.** The checked form does not panic.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `var p *T; var i I = p; i == nil`:

- A) `false`
- B) `true`
- C) A panic
- D) A compile error

<details><summary>Answer</summary>

**A.** The interface has a type.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A method is declared on `*T`. Which satisfies the interface?

- A) Neither
- B) Only `*T`
- C) Both `T` and `*T`
- D) Only `T`

<details><summary>Answer</summary>

**B.** That is how method sets work.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `var _ I = (*T)(nil)` is for:

- A) Registering the type
- B) Initializing `nil`
- C) A compile-time satisfaction check
- D) Creating an object

<details><summary>Answer</summary>

**C.** A missing method fails the build.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A type switch with `case any` first. Later branches:

- A) All run
- B) Take priority
- C) Panic
- D) Never run for non-nil values

<details><summary>Answer</summary>

**D.** The first match wins.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `var a, b any = []int{}, []int{}; a == b`:

- A) A run-time panic
- B) `true`
- C) `false`
- D) A compile error

<details><summary>Answer</summary>

**A.** Slices are not comparable.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `interface{ ~int | ~float64 }` can be used:

- A) As a map key
- B) Only as a type constraint
- C) As a variable type
- D) As a method receiver

<details><summary>Answer</summary>

**B.** Unions are for generics.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A new method in a published interface:

- A) Is added to implementations
- B) Affects only tests
- C) Is a breaking change
- D) Is compatible

<details><summary>Answer</summary>

**C.** Third-party code stops compiling.
→ [Expert theory](expert.en.md)

</details>
