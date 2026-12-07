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
updated: 2026-12-07
---

# Quiz: 08 · Generics and iterators

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 To use `<` you need the constraint:

- A) `fmt.Stringer`
- B) `cmp.Ordered`
- C) `any`
- D) `comparable`

<details><summary>Answer</summary>

**B.** `comparable` gives equality only.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Does `type MyInt int` satisfy `interface{ int }`?

- A) Only a pointer
- B) Only in tests
- C) No, `~int` is needed
- D) Yes

<details><summary>Answer</summary>

**C.** Without the tilde it is exactly `int`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 The method `func (l List[T]) Map[U any](…)` in Go 1.27:

- A) Is a compile error
- B) Is allowed only in an interface
- C) Needs an experiment flag
- D) Is allowed

<details><summary>Answer</summary>

**D.** Generic methods arrived in 1.27.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 An iterator ignores `yield`'s result and the loop breaks:

- A) A panic
- B) Values are silently dropped
- C) The loop continues
- D) A compile error

<details><summary>Answer</summary>

**A.** The runtime checks the contract.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `slices.Collect(maps.Keys(m))` returns:

- A) A copy of the map
- B) A slice of keys in random order
- C) A sorted slice
- D) A channel

<details><summary>Answer</summary>

**B.** Use `slices.Sorted` for order.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 After `next, stop := iter.Pull(seq)` you must:

- A) Call `yield`
- B) Do nothing
- C) Call `stop`
- D) Close a channel

<details><summary>Answer</summary>

**C.** Otherwise a coroutine is left hanging.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 An infinite iterator in `for range` with `break`:

- A) Hangs
- B) Exhausts memory
- C) Does not compile
- D) Terminates normally

<details><summary>Answer</summary>

**D.** Values are computed on demand.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A type switch on a type parameter value `v T`:

- A) Requires `any(v)`
- B) Is written `v.(type)` directly
- C) Is impossible
- D) Works only for numbers

<details><summary>Answer</summary>

**A.** Convert to an interface first.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Can a generic method implement an interface method?

- A) Only with `comparable`
- B) No
- C) Yes
- D) Yes if inferred

<details><summary>Answer</summary>

**B.** It is explicitly excluded.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 When is a generic unnecessary?

- A) For slice algorithms
- B) For a type-safe cache
- C) When it only calls interface methods
- D) For containers

<details><summary>Answer</summary>

**C.** An interface suffices.
→ [Expert theory](expert.en.md)

</details>
