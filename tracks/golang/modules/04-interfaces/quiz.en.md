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
updated: 2026-12-08
---

# Quiz: 04 · Interfaces

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A type has all the interface's methods. Must anything be declared?

- A) Registration in `init`
- B) No
- C) `implements`
- D) A comment annotation

<details><summary>Answer</summary>

**B.** Satisfaction is implicit.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `any` is:

- A) A type with no value
- B) A pointer
- C) An alias of `interface{}`
- D) Dynamic typing like Python

<details><summary>Answer</summary>

**C.** The type is still static.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 For `fmt.Println` to print your type your way:

- A) A `Print()` method
- B) A struct tag
- C) A `ToString` function
- D) A `String() string` method

<details><summary>Answer</summary>

**D.** That is `fmt.Stringer`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 `n, ok := v.(int)` when it holds a string:

- A) `0 false`
- B) A panic
- C) Converts the string
- D) A compile error

<details><summary>Answer</summary>

**A.** The checked form does not panic.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `var p *T; var i I = p; i == nil`:

- A) A compile error
- B) `false`
- C) `true`
- D) A panic

<details><summary>Answer</summary>

**B.** The interface has a type.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A method is declared on `*T`. Which satisfies the interface?

- A) Only `T`
- B) Neither
- C) Only `*T`
- D) Both `T` and `*T`

<details><summary>Answer</summary>

**C.** That is how method sets work.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `var _ I = (*T)(nil)` is for:

- A) Creating an object
- B) Registering the type
- C) Initializing `nil`
- D) A compile-time satisfaction check

<details><summary>Answer</summary>

**D.** A missing method fails the build.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 A type switch with `case any` first. Later branches:

- A) Never run for non-nil values
- B) All run
- C) Take priority
- D) Panic

<details><summary>Answer</summary>

**A.** The first match wins.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `var a, b any = []int{}, []int{}; a == b`:

- A) A compile error
- B) A run-time panic
- C) `true`
- D) `false`

<details><summary>Answer</summary>

**B.** Slices are not comparable.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `interface{ ~int | ~float64 }` can be used:

- A) As a method receiver
- B) As a map key
- C) Only as a type constraint
- D) As a variable type

<details><summary>Answer</summary>

**C.** Unions are for generics.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A new method in a published interface:

- A) Is compatible
- B) Is added to implementations
- C) Affects only tests
- D) Is a breaking change

<details><summary>Answer</summary>

**D.** Third-party code stops compiling.
→ [Expert theory](expert.en.md)

</details>
