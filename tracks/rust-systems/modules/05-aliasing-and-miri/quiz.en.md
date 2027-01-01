---
title: "Quiz: 05 · Aliasing and Miri"
lang: en
track: rust-systems
kind: module
doc: quiz
slug: 05-aliasing-and-miri
part: 2
tags: [rust, unsafe, aliasing, unsafecell, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# Quiz: 05 · Aliasing and Miri

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `&mut T` promise?

- A) the value changes
- B) access to the place goes only through this reference
- C) the value is in the heap
- D) there is one thread

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Why does the compiler need this promise?

- A) for error messages
- B) to keep a value in a register and not read memory again
- C) for the debugger
- D) for nothing

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 How to change a value behind `&T` lawfully?

<details>
<summary>Answer</summary>


Through `UnsafeCell` or types built on it: `Cell`, `RefCell`, `Mutex`, atomics. → [Basics](basics.en.md)


</details>

## 4. 🟢 `let r = &mut *p; *p = 1; *r = 2;` What is wrong?

- A) nothing
- B) the write through `p` ended `r`
- C) `p` is zero
- D) a leak

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 How to fix the example from question 4?

<details>
<summary>Answer</summary>


Finish the work with `r` before the write through `p`. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why does the store of names keep `Box<str>`, and references do not dangle when the `Vec` grows?

<details>
<summary>Answer</summary>


The cells of the `Vec` with the addresses move, and the texts stand still. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Which method breaks this store?

- A) `len(&self)`
- B) `clear(&self)`
- C) `clear(&mut self)`
- D) `contains(&self)`

<details>
<summary>Answer</summary>


**B.** The references dangle, and the compiler does not notice. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 How to get a pointer for walking a whole `Vec`?

- A) `&mut v[0] as *mut T`
- B) `v.as_mut_ptr()`
- C) `&raw mut v`
- D) `v.as_ptr() as *mut T`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A pointer inside a `Box` that was moved afterwards. May it be read?

<details>
<summary>Answer</summary>


No: a `Box` is the only one, a move ends the rights of others. Keep `NonNull`. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What does "tag does not exist in the borrow stack" mean?

<details>
<summary>Answer</summary>


The permission of a reference was removed by someone else's access, and it is used. → [Expert](expert.en.md)


</details>

## 11. 🔴 Code passes in Tree Borrows but not in Stacked Borrows. The conclusion?

- A) the code is surely right
- B) the models are not approved: better fix it
- C) a mistake in Miri
- D) the code is always wrong

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 What does Miri not check?

- A) going out of bounds
- B) C code
- C) reading the uninitialised
- D) dangling references

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
