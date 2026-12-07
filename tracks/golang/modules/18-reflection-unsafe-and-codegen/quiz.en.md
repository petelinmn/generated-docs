---
title: "Quiz: 18 · Reflection, unsafe and code generation"
lang: en
track: golang
kind: module
doc: quiz
slug: 18-reflection-unsafe-and-codegen
part: 3
tags: [golang, reflection, unsafe, code-generation, build-tags, cgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Quiz: 18 · Reflection, unsafe and code generation

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `reflect.ValueOf(t).Field(0).SetInt(1)` on a struct `t`:

- A) Silently does nothing
- B) Panics
- C) Modifies `t`
- D) A compile error

<details><summary>Answer</summary>

**B.** It is an unsettable copy.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `reflect.DeepEqual([]int{}, []int(nil))`:

- A) A panic
- B) A compile error
- C) `false`
- D) `true`

<details><summary>Answer</summary>

**C.** `slices.Equal` returns `true`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 An unexported field through `reflect`:

- A) Can be set via a pointer
- B) Is not visible at all
- C) Can always be set
- D) Cannot be set

<details><summary>Answer</summary>

**D.** Visibility rules still apply.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 When does `//go:generate` run?

- A) On `go generate`
- B) On every `go build`
- C) When the program runs
- D) On `go mod tidy`

<details><summary>Answer</summary>

**A.** It is a separate explicit step.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 The file `x_linux.go` is built:

- A) Only with the `x` tag
- B) Only for Linux
- C) Always
- D) Only in tests

<details><summary>Answer</summary>

**B.** The name suffix is a constraint.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `go build` with `import "C"`, no C compiler and `CGO_ENABLED=0`:

- A) Downloads a compiler
- B) Fails at run time
- C) The file is excluded and the build fails
- D) Builds without C

<details><summary>Answer</summary>

**C.** cgo files are not part of the build.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A hot path calls `FieldByName` per element:

- A) Sprinkle `unsafe` everywhere
- B) Raise `GOGC`
- C) Nothing can be done
- D) Cache it or generate code

<details><summary>Answer</summary>

**D.** Type analysis need not repeat.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `unsafe.Sizeof(x)` is computed:

- A) At compile time
- B) At run time
- C) By the GC
- D) Via `reflect`

<details><summary>Answer</summary>

**A.** It is a constant expression.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 An object's address is kept only in a `uintptr`:

- A) A compile error
- B) The object may be collected
- C) The object is pinned
- D) It is a safe reference

<details><summary>Answer</summary>

**B.** A number keeps nothing alive.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Memory from `C.CString` is freed by:

- A) `runtime.GC`
- B) Nobody, and that is fine
- C) `C.free`, by hand
- D) The garbage collector

<details><summary>Answer</summary>

**C.** It is C memory.
→ [Expert theory](expert.en.md)

</details>
