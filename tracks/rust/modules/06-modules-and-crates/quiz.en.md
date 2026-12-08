---
title: "Quiz: 06 · Modules and crates"
lang: en
track: rust
kind: module
doc: quiz
slug: 06-modules-and-crates
part: 1
tags: [rust, modules, crates, cargo, semver, workspaces]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# Quiz: 06 · Modules and crates

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The fields of `pub struct S { x: i32 }` outside the module:

- A) Are visible to other crates' tests
- B) Are private
- C) Are public
- D) Are read-only

<details><summary>Answer</summary>

**B.** Each field needs its own `pub`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The variants of a `pub enum`:

- A) Each need `pub`
- B) Are crate-only
- C) Are public
- D) Are private

<details><summary>Answer</summary>

**C.** Enums work this way.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A file `src/util.rs` without `mod util;`:

- A) Is included automatically
- B) Causes an error
- C) Becomes a separate crate
- D) Is not compiled

<details><summary>Answer</summary>

**D.** The module tree is explicit.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 `super::f()` calls `f` from:

- A) The parent module
- B) The crate root
- C) The standard library
- D) The current module

<details><summary>Answer</summary>

**A.** The root is `crate::`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Does `serde = "0.2.3"` allow 0.3.0?

- A) Only in release
- B) No
- C) Yes
- D) Only with `cargo update`

<details><summary>Answer</summary>

**B.** For `0.x` that is breaking.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Two crates enable different features of a shared dependency:

- A) A build error
- B) The first wins
- C) Both are enabled
- D) Two copies of the crate

<details><summary>Answer</summary>

**C.** Feature unification.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What should be committed for reproducible application builds?

- A) `target/`
- B) `~/.cargo`
- C) Only `Cargo.toml`
- D) `Cargo.lock`

<details><summary>Answer</summary>

**D.** It holds exact versions.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 `#[cfg(feature = "x")]` with the feature off:

- A) The code is not compiled in
- B) The code exists but is not called
- C) Calling it panics
- D) It returns `None`

<details><summary>Answer</summary>

**A.** It is conditional compilation.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 "expected `Value`, found `Value`" usually means:

- A) A private type
- B) Two versions of a crate in the graph
- C) A compiler bug
- D) A missing `use`

<details><summary>Answer</summary>

**B.** Types from different versions differ.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Which can execute code during a build?

- A) `Cargo.toml`
- B) Nothing
- C) `build.rs` and procedural macros
- D) Only tests

<details><summary>Answer</summary>

**C.** Hence care with dependencies.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 `cargo yank` of a version:

- A) Deletes it from the registry
- B) Breaks existing lockfiles
- C) Renames the crate
- D) Stops new projects from selecting it

<details><summary>Answer</summary>

**D.** Locked builds keep working.
→ [Expert theory](expert.en.md)

</details>
