---
title: "Quiz: 01 · Basics and tooling"
lang: en
track: golang
kind: module
doc: quiz
slug: 01-basics-and-toolchain
part: 1
tags: [golang, go-toolchain, variables, constants, control-flow]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Quiz: 01 · Basics and tooling

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `x := 7; fmt.Println(x / 2)` prints:

- A) A compile error
- B) `3`
- C) `3.5`
- D) `4`

<details><summary>Answer</summary>

**B.** Integer division.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `var f float64 = 1.5; var n int = 2; f * n`:

- A) `3`
- B) `2.0`
- C) Does not compile
- D) `3.0`

<details><summary>Answer</summary>

**C.** An explicit conversion is required.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `for i := range 3` iterates over:

- A) `1, 2, 3`
- B) `0, 1, 2, 3`
- C) `3`
- D) `0, 1, 2`

<details><summary>Answer</summary>

**D.** Ranging over an integer starts at 0.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `const ( a = iota; b; c )` — the value of `c`:

- A) `2`
- B) `0`
- C) `3`
- D) `1`

<details><summary>Answer</summary>

**A.** `iota` grows line by line.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `var x int8 = 127; x++` yields:

- A) `127`
- B) `-128`
- C) `128`
- D) A panic

<details><summary>Answer</summary>

**B.** Overflow wraps.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Inside an `if` you write `v, err := f()` while `v` exists outside. The outer `v`:

- A) Becomes `nil`
- B) Causes a compile error
- C) Is unchanged
- D) Gets the new value

<details><summary>Answer</summary>

**C.** It is a new variable.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The name `price.withTax` from another package is:

- A) Accessible
- B) Accessible only to other packages' tests
- C) Accessible after `import _`
- D) Inaccessible

<details><summary>Answer</summary>

**D.** Lower case is not exported.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `x := 1` outside a function:

- A) A syntax error
- B) A global variable
- C) A constant
- D) File-local

<details><summary>Answer</summary>

**A.** The short form works only inside functions.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `new(42)` in Go 1.27:

- A) A channel
- B) A pointer to an `int` holding 42
- C) A slice of 42 elements
- D) An error

<details><summary>Answer</summary>

**B.** Since 1.26 `new` takes an expression.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `CGO_ENABLED=0 go build` produces:

- A) An interpreted program
- B) A debug build
- C) A build without C code
- D) A disabled garbage collector

<details><summary>Answer</summary>

**C.** cgo is off.
→ [Expert theory](expert.en.md)

</details>
