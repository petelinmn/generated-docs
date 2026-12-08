---
title: "Quiz: 03 · Functions, structs and methods"
lang: en
track: golang
kind: module
doc: quiz
slug: 03-functions-structs-methods
part: 1
tags: [golang, functions, structs, methods, pointers, defer, closures]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# Quiz: 03 · Functions, structs and methods

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `sum([]int{1,2}...)` for `func sum(v ...int)`:

- A) Passes the length
- B) Passes the slice's elements
- C) A compile error
- D) Passes one argument

<details><summary>Answer</summary>

**B.** `...` spreads the slice.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A method `func (a Account) Add()` changes a field. The original:

- A) Becomes `nil`
- B) Panics
- C) Is unchanged
- D) Changes

<details><summary>Answer</summary>

**C.** A value receiver is a copy.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where does `error` conventionally go in results?

- A) First
- B) Anywhere, by language and style
- C) In a global
- D) Last

<details><summary>Answer</summary>

**D.** It is the common convention.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 `b := a` for two structs:

- A) Copies the fields
- B) Creates a reference
- C) Is forbidden
- D) Deep-copies everything

<details><summary>Answer</summary>

**A.** A shallow copy: slices inside are shared.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Order for `defer p(1); defer p(2)`:

- A) Only 2
- B) 2, then 1
- C) 1, then 2
- D) Simultaneously

<details><summary>Answer</summary>

**B.** A stack: last in, first out.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `x := 1; defer fmt.Println(x); x = 2` prints:

- A) `0`
- B) Nothing
- C) `1`
- D) `2`

<details><summary>Answer</summary>

**C.** The argument was evaluated immediately.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `defer file.Close()` inside a loop over 10000 files:

- A) Each closes at the end of its iteration
- B) A compile error
- C) Only the last closes
- D) Files close only when the function ends

<details><summary>Answer</summary>

**D.** Move the body into a function.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 An embedded type calls its own method that the outer type shadows. Which runs?

- A) The embedded type's
- B) The outer one
- C) Both
- D) A panic

<details><summary>Answer</summary>

**A.** There are no virtual methods.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A method with receiver `*T` is in the method set of:

- A) Neither
- B) Only `*T`
- C) `T` and `*T`
- D) Only `T`

<details><summary>Answer</summary>

**B.** This matters for interfaces.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `f := value.Method` (value receiver), value changes, then `f()`:

- A) A panic
- B) A compile error
- C) Sees the old value
- D) Sees the new one

<details><summary>Answer</summary>

**C.** The receiver was copied at creation.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Can structs with a slice field be compared with `==`?

- A) Yes, by content
- B) Yes, by address
- C) A run-time panic
- D) No, a compile error

<details><summary>Answer</summary>

**D.** Slices are not comparable.
→ [Expert theory](expert.en.md)

</details>
