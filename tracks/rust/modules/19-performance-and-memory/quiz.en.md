---
title: "Quiz: 19 · Performance and memory"
lang: en
track: rust
kind: module
doc: quiz
slug: 19-performance-and-memory
part: 3
tags: [rust, performance, memory-layout, profiling, allocations]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Quiz: 19 · Performance and memory

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 1000 pushes into `Vec::new` allocate:

- A) 0
- B) A few times, capacity grows in jumps
- C) 1000
- D) 1

<details><summary>Answer</summary>

**B.** Amortized growth.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 After `clear` a vector's capacity is:

- A) Equal to the length
- B) Doubled
- C) Unchanged
- D) 0

<details><summary>Answer</summary>

**C.** The memory is kept.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `Option<NonZeroU32>` takes:

- A) 8 bytes
- B) 5 bytes
- C) 1 byte
- D) 4 bytes

<details><summary>Answer</summary>

**D.** `None` is encoded as zero.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 In `enum { Small(u8), Large([u8; 1024]) }` a `Small` value takes:

- A) Over a kilobyte
- B) 1 byte
- C) 2 bytes
- D) 8 bytes

<details><summary>Answer</summary>

**A.** One size for all variants.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `format!` inside a loop appending to a string:

- A) Never allocates
- B) Allocates on every iteration
- C) Writes straight into the string
- D) Runs at compile time

<details><summary>Answer</summary>

**B.** Use `write!`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to speed up dependencies in a debug build?

- A) `panic = "abort"`
- B) `strip = true`
- C) `[profile.dev.package."*"]` with `opt-level`
- D) `[profile.release]`

<details><summary>Answer</summary>

**C.** A package override.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 Default `codegen-units` in release:

- A) 1
- B) 256
- C) 4
- D) 16

<details><summary>Answer</summary>

**D.** 256 is for incremental builds.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `lto = false` means:

- A) Thin local LTO within a crate
- B) No LTO at all
- C) Fat LTO
- D) LTO for dependencies only

<details><summary>Answer</summary>

**A.** Only `"off"` disables it.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Field order of a struct without `repr`:

- A) As in C
- B) May be changed by the compiler
- C) Guaranteed as written
- D) Always by decreasing size

<details><summary>Answer</summary>

**B.** The layout is unspecified.
→ [Expert theory](expert.en.md)

</details>
