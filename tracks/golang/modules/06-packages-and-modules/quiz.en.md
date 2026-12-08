---
title: "Quiz: 06 · Packages and modules"
lang: en
track: golang
kind: module
doc: quiz
slug: 06-packages-and-modules
part: 1
tags: [golang, packages, modules, versioning, workspaces]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-08
---

# Quiz: 06 · Packages and modules

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is exported from a package?

- A) Only types
- B) Names starting upper case
- C) Everything
- D) Names marked `public`

<details><summary>Answer</summary>

**B.** The case of the first letter.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `go mod tidy`:

- A) Formats code
- B) Deletes the cache
- C) Matches `go.mod` to the imports
- D) Upgrades everything to the newest

<details><summary>Answer</summary>

**C.** Versions are not raised needlessly.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `import _ "driver"`:

- A) Imports all names
- B) Ignores the package entirely
- C) Makes the package private
- D) Only runs the package's initialization

<details><summary>Answer</summary>

**D.** Used for the side effect.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which dependency files are committed?

- A) `go.mod` and `go.sum`
- B) Only `go.mod`
- C) The module cache
- D) Neither

<details><summary>Answer</summary>

**A.** Checksums guard against tampering.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A requires x v1.2, B requires x v1.4, v1.9 is published. Selected:

- A) Both v1.2 and v1.4
- B) v1.4
- C) v1.9
- D) v1.2

<details><summary>Answer</summary>

**B.** The highest required.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Packages `a` and `b` import each other:

- A) A warning
- B) A start-up panic
- C) A build error
- D) It works

<details><summary>Answer</summary>

**C.** Cycles are forbidden.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Where is `x/internal/y` visible?

- A) Only in `x/internal`
- B) Anywhere in the repository
- C) To any module
- D) Within the `x` tree

<details><summary>Answer</summary>

**D.** The root is the parent of `internal`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 For local work on two modules prefer:

- A) `go.work`
- B) Copying code
- C) A shared `go.sum`
- D) `vendor`

<details><summary>Answer</summary>

**A.** It leaves `go.mod` alone.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A published version's tag was rewritten:

- A) Nothing is checked
- B) Checksum verification detects the mismatch
- C) Everyone silently gets the new one
- D) The proxy deletes the module

<details><summary>Answer</summary>

**B.** Release a new version and `retract`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A company's private repository needs:

- A) `internal/`
- B) `retract`
- C) `GOPRIVATE`
- D) `GOFLAGS=-private`

<details><summary>Answer</summary>

**C.** Otherwise the proxy and sumdb are queried.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Major version 3 of a module:

- A) Replaces v1 at the same path
- B) Is unsupported
- C) Requires a new repository
- D) Has a path with `/v3`

<details><summary>Answer</summary>

**D.** Import compatibility.
→ [Expert theory](expert.en.md)

</details>
