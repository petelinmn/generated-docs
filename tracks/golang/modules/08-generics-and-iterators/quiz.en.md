---
title: "Quiz: 08 · Generics and iterators"
lang: en
track: golang
kind: module
doc: quiz
slug: 08-generics-and-iterators
part: 2
tags: [golang, generics, type-parameters, iterators, constraints]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# Quiz: 08 · Generics and iterators

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A generic function declaration:

- A) `generic func F(v T)`
- B) `func F[T any](v T)`
- C) `func F<T>(v T)`
- D) `func F(v any T)`

<details><summary>Answer</summary>

**B.** Square brackets.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 To use `<` you need the constraint:

- A) `comparable`
- B) `fmt.Stringer`
- C) `cmp.Ordered`
- D) `any`

<details><summary>Answer</summary>

**C.** `comparable` gives equality only.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Does `type MyInt int` satisfy `interface{ int }`?

- A) Yes
- B) Only a pointer
- C) Only in tests
- D) No, `~int` is needed

<details><summary>Answer</summary>

**D.** Without the tilde it is exactly `int`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 The method `func (l List[T]) Map[U any](…)` in Go 1.27:

- A) Is allowed
- B) Is a compile error
- C) Is allowed only in an interface
- D) Needs an experiment flag

<details><summary>Answer</summary>

**A.** Generic methods arrived in 1.27.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 An iterator ignores `yield`'s result and the loop breaks:

- A) A compile error
- B) A panic
- C) Values are silently dropped
- D) The loop continues

<details><summary>Answer</summary>

**B.** The runtime checks the contract.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `slices.Collect(maps.Keys(m))` returns:

- A) A channel
- B) A copy of the map
- C) A slice of keys in random order
- D) A sorted slice

<details><summary>Answer</summary>

**C.** Use `slices.Sorted` for order.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 After `next, stop := iter.Pull(seq)` you must:

- A) Close a channel
- B) Call `yield`
- C) Do nothing
- D) Call `stop`

<details><summary>Answer</summary>

**D.** Otherwise a coroutine is left hanging.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 An infinite iterator in `for range` with `break`:

- A) Terminates normally
- B) Hangs
- C) Exhausts memory
- D) Does not compile

<details><summary>Answer</summary>

**A.** Values are computed on demand.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A type switch on a type parameter value `v T`:

- A) Works only for numbers
- B) Requires `any(v)`
- C) Is written `v.(type)` directly
- D) Is impossible

<details><summary>Answer</summary>

**B.** Convert to an interface first.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Can a generic method implement an interface method?

- A) Yes if inferred
- B) Only with `comparable`
- C) No
- D) Yes

<details><summary>Answer</summary>

**C.** It is explicitly excluded.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 When is a generic unnecessary?

- A) For containers
- B) For slice algorithms
- C) For a type-safe cache
- D) When it only calls interface methods

<details><summary>Answer</summary>

**D.** An interface suffices.
→ [Expert theory](expert.en.md)

</details>
