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
updated: 2026-12-08
---

# Quiz: 19 · Performance and memory

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where should performance be measured?

- A) It is the same everywhere
- B) In a release build
- C) In a dev build
- D) Under `cargo test`

<details><summary>Answer</summary>

**B.** `dev` is not optimized.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 1000 pushes into `Vec::new` allocate:

- A) 1
- B) 0
- C) A few times, capacity grows in jumps
- D) 1000

<details><summary>Answer</summary>

**C.** Amortized growth.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 After `clear` a vector's capacity is:

- A) 0
- B) Equal to the length
- C) Doubled
- D) Unchanged

<details><summary>Answer</summary>

**D.** The memory is kept.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `Option<NonZeroU32>` takes:

- A) 4 bytes
- B) 8 bytes
- C) 5 bytes
- D) 1 byte

<details><summary>Answer</summary>

**A.** `None` is encoded as zero.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 In `enum { Small(u8), Large([u8; 1024]) }` a `Small` value takes:

- A) 8 bytes
- B) Over a kilobyte
- C) 1 byte
- D) 2 bytes

<details><summary>Answer</summary>

**B.** One size for all variants.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `format!` inside a loop appending to a string:

- A) Runs at compile time
- B) Never allocates
- C) Allocates on every iteration
- D) Writes straight into the string

<details><summary>Answer</summary>

**C.** Use `write!`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to speed up dependencies in a debug build?

- A) `[profile.release]`
- B) `panic = "abort"`
- C) `strip = true`
- D) `[profile.dev.package."*"]` with `opt-level`

<details><summary>Answer</summary>

**D.** A package override.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Default `codegen-units` in release:

- A) 16
- B) 1
- C) 256
- D) 4

<details><summary>Answer</summary>

**A.** 256 is for incremental builds.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `lto = false` means:

- A) LTO for dependencies only
- B) Thin local LTO within a crate
- C) No LTO at all
- D) Fat LTO

<details><summary>Answer</summary>

**B.** Only `"off"` disables it.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Field order of a struct without `repr`:

- A) Always by decreasing size
- B) As in C
- C) May be changed by the compiler
- D) Guaranteed as written

<details><summary>Answer</summary>

**C.** The layout is unspecified.
→ [Expert theory](expert.en.md)

</details>
