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
updated: 2026-12-07
---

# Quiz: 03 · Functions, structs and methods

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A method `func (a Account) Add()` changes a field. The original:

- A) Panics
- B) Is unchanged
- C) Changes
- D) Becomes `nil`

<details><summary>Answer</summary>

**B.** A value receiver is a copy.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where does `error` conventionally go in results?

- A) Anywhere, by language and style
- B) In a global
- C) Last
- D) First

<details><summary>Answer</summary>

**C.** It is the common convention.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `b := a` for two structs:

- A) Creates a reference
- B) Is forbidden
- C) Deep-copies everything
- D) Copies the fields

<details><summary>Answer</summary>

**D.** A shallow copy: slices inside are shared.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Order for `defer p(1); defer p(2)`:

- A) 2, then 1
- B) 1, then 2
- C) Simultaneously
- D) Only 2

<details><summary>Answer</summary>

**A.** A stack: last in, first out.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `x := 1; defer fmt.Println(x); x = 2` prints:

- A) Nothing
- B) `1`
- C) `2`
- D) `0`

<details><summary>Answer</summary>

**B.** The argument was evaluated immediately.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `defer file.Close()` inside a loop over 10000 files:

- A) A compile error
- B) Only the last closes
- C) Files close only when the function ends
- D) Each closes at the end of its iteration

<details><summary>Answer</summary>

**C.** Move the body into a function.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 An embedded type calls its own method that the outer type shadows. Which runs?

- A) The outer one
- B) Both
- C) A panic
- D) The embedded type's

<details><summary>Answer</summary>

**D.** There are no virtual methods.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A method with receiver `*T` is in the method set of:

- A) Only `*T`
- B) `T` and `*T`
- C) Only `T`
- D) Neither

<details><summary>Answer</summary>

**A.** This matters for interfaces.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `f := value.Method` (value receiver), value changes, then `f()`:

- A) A compile error
- B) Sees the old value
- C) Sees the new one
- D) A panic

<details><summary>Answer</summary>

**B.** The receiver was copied at creation.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Can structs with a slice field be compared with `==`?

- A) Yes, by address
- B) A run-time panic
- C) No, a compile error
- D) Yes, by content

<details><summary>Answer</summary>

**C.** Slices are not comparable.
→ [Expert theory](expert.en.md)

</details>
