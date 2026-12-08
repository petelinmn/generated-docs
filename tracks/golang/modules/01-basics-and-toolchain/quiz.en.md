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
updated: 2026-12-08
---

# Quiz: 01 · Basics and tooling

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The value of `var s string`:

- A) `"0"`
- B) An empty string
- C) `nil`
- D) Undefined

<details><summary>Answer</summary>

**B.** A string's zero value is `""`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `x := 7; fmt.Println(x / 2)` prints:

- A) `4`
- B) A compile error
- C) `3`
- D) `3.5`

<details><summary>Answer</summary>

**C.** Integer division.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `var f float64 = 1.5; var n int = 2; f * n`:

- A) `3.0`
- B) `3`
- C) `2.0`
- D) Does not compile

<details><summary>Answer</summary>

**D.** An explicit conversion is required.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 `for i := range 3` iterates over:

- A) `0, 1, 2`
- B) `1, 2, 3`
- C) `0, 1, 2, 3`
- D) `3`

<details><summary>Answer</summary>

**A.** Ranging over an integer starts at 0.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `const ( a = iota; b; c )` — the value of `c`:

- A) `1`
- B) `2`
- C) `0`
- D) `3`

<details><summary>Answer</summary>

**B.** `iota` grows line by line.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `var x int8 = 127; x++` yields:

- A) A panic
- B) `127`
- C) `-128`
- D) `128`

<details><summary>Answer</summary>

**C.** Overflow wraps.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Inside an `if` you write `v, err := f()` while `v` exists outside. The outer `v`:

- A) Gets the new value
- B) Becomes `nil`
- C) Causes a compile error
- D) Is unchanged

<details><summary>Answer</summary>

**D.** It is a new variable.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 The name `price.withTax` from another package is:

- A) Inaccessible
- B) Accessible
- C) Accessible only to other packages' tests
- D) Accessible after `import _`

<details><summary>Answer</summary>

**A.** Lower case is not exported.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `x := 1` outside a function:

- A) File-local
- B) A syntax error
- C) A global variable
- D) A constant

<details><summary>Answer</summary>

**B.** The short form works only inside functions.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `new(42)` in Go 1.27:

- A) An error
- B) A channel
- C) A pointer to an `int` holding 42
- D) A slice of 42 elements

<details><summary>Answer</summary>

**C.** Since 1.26 `new` takes an expression.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 `CGO_ENABLED=0 go build` produces:

- A) A disabled garbage collector
- B) An interpreted program
- C) A debug build
- D) A build without C code

<details><summary>Answer</summary>

**D.** cgo is off.
→ [Expert theory](expert.en.md)

</details>
