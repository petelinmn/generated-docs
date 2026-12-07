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
updated: 2026-12-07
---

# Quiz: 06 · Packages and modules

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `go mod tidy`:

- A) Deletes the cache
- B) Matches `go.mod` to the imports
- C) Upgrades everything to the newest
- D) Formats code

<details><summary>Answer</summary>

**B.** Versions are not raised needlessly.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `import _ "driver"`:

- A) Ignores the package entirely
- B) Makes the package private
- C) Only runs the package's initialization
- D) Imports all names

<details><summary>Answer</summary>

**C.** Used for the side effect.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which dependency files are committed?

- A) Only `go.mod`
- B) The module cache
- C) Neither
- D) `go.mod` and `go.sum`

<details><summary>Answer</summary>

**D.** Checksums guard against tampering.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A requires x v1.2, B requires x v1.4, v1.9 is published. Selected:

- A) v1.4
- B) v1.9
- C) v1.2
- D) Both v1.2 and v1.4

<details><summary>Answer</summary>

**A.** The highest required.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Packages `a` and `b` import each other:

- A) A start-up panic
- B) A build error
- C) It works
- D) A warning

<details><summary>Answer</summary>

**B.** Cycles are forbidden.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Where is `x/internal/y` visible?

- A) Anywhere in the repository
- B) To any module
- C) Within the `x` tree
- D) Only in `x/internal`

<details><summary>Answer</summary>

**C.** The root is the parent of `internal`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 For local work on two modules prefer:

- A) Copying code
- B) A shared `go.sum`
- C) `vendor`
- D) `go.work`

<details><summary>Answer</summary>

**D.** It leaves `go.mod` alone.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A published version's tag was rewritten:

- A) Checksum verification detects the mismatch
- B) Everyone silently gets the new one
- C) The proxy deletes the module
- D) Nothing is checked

<details><summary>Answer</summary>

**A.** Release a new version and `retract`.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A company's private repository needs:

- A) `retract`
- B) `GOPRIVATE`
- C) `GOFLAGS=-private`
- D) `internal/`

<details><summary>Answer</summary>

**B.** Otherwise the proxy and sumdb are queried.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Major version 3 of a module:

- A) Is unsupported
- B) Requires a new repository
- C) Has a path with `/v3`
- D) Replaces v1 at the same path

<details><summary>Answer</summary>

**C.** Import compatibility.
→ [Expert theory](expert.en.md)

</details>
