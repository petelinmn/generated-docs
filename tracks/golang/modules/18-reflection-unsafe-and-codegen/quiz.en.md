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
updated: 2026-12-08
---

# Quiz: 18 · Reflection, unsafe and code generation

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `reflect.TypeOf(Celsius(1)).Kind()`:

- A) `interface`
- B) `float64`
- C) `Celsius`
- D) `struct`

<details><summary>Answer</summary>

**B.** The kind is the underlying category.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `reflect.ValueOf(t).Field(0).SetInt(1)` on a struct `t`:

- A) A compile error
- B) Silently does nothing
- C) Panics
- D) Modifies `t`

<details><summary>Answer</summary>

**C.** It is an unsettable copy.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `reflect.DeepEqual([]int{}, []int(nil))`:

- A) `true`
- B) A panic
- C) A compile error
- D) `false`

<details><summary>Answer</summary>

**D.** `slices.Equal` returns `true`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 An unexported field through `reflect`:

- A) Cannot be set
- B) Can be set via a pointer
- C) Is not visible at all
- D) Can always be set

<details><summary>Answer</summary>

**A.** Visibility rules still apply.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 When does `//go:generate` run?

- A) On `go mod tidy`
- B) On `go generate`
- C) On every `go build`
- D) When the program runs

<details><summary>Answer</summary>

**B.** It is a separate explicit step.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 The file `x_linux.go` is built:

- A) Only in tests
- B) Only with the `x` tag
- C) Only for Linux
- D) Always

<details><summary>Answer</summary>

**C.** The name suffix is a constraint.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `go build` with `import "C"`, no C compiler and `CGO_ENABLED=0`:

- A) Builds without C
- B) Downloads a compiler
- C) Fails at run time
- D) The file is excluded and the build fails

<details><summary>Answer</summary>

**D.** cgo files are not part of the build.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 A hot path calls `FieldByName` per element:

- A) Cache it or generate code
- B) Sprinkle `unsafe` everywhere
- C) Raise `GOGC`
- D) Nothing can be done

<details><summary>Answer</summary>

**A.** Type analysis need not repeat.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `unsafe.Sizeof(x)` is computed:

- A) Via `reflect`
- B) At compile time
- C) At run time
- D) By the GC

<details><summary>Answer</summary>

**B.** It is a constant expression.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 An object's address is kept only in a `uintptr`:

- A) It is a safe reference
- B) A compile error
- C) The object may be collected
- D) The object is pinned

<details><summary>Answer</summary>

**C.** A number keeps nothing alive.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Memory from `C.CString` is freed by:

- A) The garbage collector
- B) `runtime.GC`
- C) Nobody, and that is fine
- D) `C.free`, by hand

<details><summary>Answer</summary>

**D.** It is C memory.
→ [Expert theory](expert.en.md)

</details>
