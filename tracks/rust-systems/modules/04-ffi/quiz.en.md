---
title: "Quiz: 04 · FFI"
lang: en
track: rust-systems
kind: module
doc: quiz
slug: 04-ffi
part: 1
tags: [rust, ffi, c-interop, bindgen, abi]
versions: "Rust 1.101, cc 1, bindgen 0.73"
status: draft
updated: 2027-01-01
---

# Quiz: 04 · FFI

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How does a C string differ from `&str`?

- A) by the encoding
- B) it ends with a zero, the length is not stored
- C) it is always in the heap
- D) it does not

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What does the compiler check in an `extern "C"` block?

- A) that the function is in the library
- B) that the types are right
- C) none of these
- D) everything

<details>
<summary>Answer</summary>


**C.** The linker notices a missing function, nobody notices wrong types. → [Basics](basics.en.md)


</details>

## 3. 🟢 `tea_open` returned a pointer. Who frees it?

<details>
<summary>Answer</summary>


`tea_close` called from `Drop` of the wrapper. → [Basics](basics.en.md)


</details>

## 4. 🟢 `CString::new("sen\0cha")`. The result?

- A) cuts
- B) an error
- C) a panic
- D) removes the zero

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why a wrapper if functions can be called directly?

<details>
<summary>Answer</summary>


`unsafe` stays in one place, ownership and errors are expressed with Rust types. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why did `bindgen` make constants from an enum?

- A) it is shorter
- B) C may return a number outside the list
- C) there is no enum in C
- D) for speed

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 C remembered a pointer to a closure and will call it later. What is needed?

<details>
<summary>Answer</summary>


A `Box` that lives until C finishes, a `'static` closure, and `Send` with another thread. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A panic inside an `extern "C" fn`. What happens?

- A) the stack of C is unwound
- B) the process stops
- C) 0 is returned
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What is the size of C's `long`?

- A) always 8
- B) always 4
- C) depends on the system
- D) 16

<details>
<summary>Answer</summary>


**C.** 8 in 64-bit Linux, 4 in Windows. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Why may a `Vec` not be passed between libraries built by different versions of Rust?

<details>
<summary>Answer</summary>


The layout and the ABI of Rust are not promised; `repr(C)` and `extern "C"` are needed. → [Expert](expert.en.md)


</details>

## 11. 🔴 `let p = CString::new("a").unwrap().as_ptr();` What is wrong?

- A) nothing
- B) the string is already destroyed
- C) there is no zero
- D) a leak

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 How to check a wrapper over C if Miri does not run C?

<details>
<summary>Answer</summary>


AddressSanitizer or Valgrind on tests. → [Expert](expert.en.md)


</details>
