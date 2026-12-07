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
updated: 2026-12-07
---

# Quiz: 06 · Modules and crates

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The variants of a `pub enum`:

- A) Are crate-only
- B) Are public
- C) Are private
- D) Each need `pub`

<details><summary>Answer</summary>

**B.** Enums work this way.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A file `src/util.rs` without `mod util;`:

- A) Causes an error
- B) Becomes a separate crate
- C) Is not compiled
- D) Is included automatically

<details><summary>Answer</summary>

**C.** The module tree is explicit.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `super::f()` calls `f` from:

- A) The crate root
- B) The standard library
- C) The current module
- D) The parent module

<details><summary>Answer</summary>

**D.** The root is `crate::`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Does `serde = "0.2.3"` allow 0.3.0?

- A) No
- B) Yes
- C) Only with `cargo update`
- D) Only in release

<details><summary>Answer</summary>

**A.** For `0.x` that is breaking.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Two crates enable different features of a shared dependency:

- A) The first wins
- B) Both are enabled
- C) Two copies of the crate
- D) A build error

<details><summary>Answer</summary>

**B.** Feature unification.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What should be committed for reproducible application builds?

- A) `~/.cargo`
- B) Only `Cargo.toml`
- C) `Cargo.lock`
- D) `target/`

<details><summary>Answer</summary>

**C.** It holds exact versions.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `#[cfg(feature = "x")]` with the feature off:

- A) The code exists but is not called
- B) Calling it panics
- C) It returns `None`
- D) The code is not compiled in

<details><summary>Answer</summary>

**D.** It is conditional compilation.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 "expected `Value`, found `Value`" usually means:

- A) Two versions of a crate in the graph
- B) A compiler bug
- C) A missing `use`
- D) A private type

<details><summary>Answer</summary>

**A.** Types from different versions differ.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Which can execute code during a build?

- A) Nothing
- B) `build.rs` and procedural macros
- C) Only tests
- D) `Cargo.toml`

<details><summary>Answer</summary>

**B.** Hence care with dependencies.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `cargo yank` of a version:

- A) Breaks existing lockfiles
- B) Renames the crate
- C) Stops new projects from selecting it
- D) Deletes it from the registry

<details><summary>Answer</summary>

**C.** Locked builds keep working.
→ [Expert theory](expert.en.md)

</details>
