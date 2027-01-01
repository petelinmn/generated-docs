---
title: "Quiz: 03 · Safe abstractions"
lang: en
track: rust-systems
kind: module
doc: quiz
slug: 03-safe-abstractions
part: 1
tags: [rust, unsafe, safe-abstraction, drop, maybeuninit]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# Quiz: 03 · Safe abstractions

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 A safe call of your library led to UB. Who is to blame?

- A) the caller
- B) the library
- C) the compiler
- D) Miri

<details>
<summary>Answer</summary>


**B.** Safe code does not have to follow conditions the type does not tell about. → [Basics](basics.en.md)


</details>

## 2. 🟢 What is an invariant?

<details>
<summary>Answer</summary>


A condition that holds before and after every call; `unsafe` rests on it. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why are the fields of a type with `unsafe` private?

- A) it is shorter
- B) otherwise anyone breaks the invariant with safe code
- C) the compiler requires it
- D) for speed

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 In which order does `Drop` of a list work?

- A) memory, elements
- B) elements, memory
- C) only memory
- D) it does not matter

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why does `push` use `write` and not an assignment?

<details>
<summary>Answer</summary>


There is no live value in the cell: an assignment would destroy garbage. → [Basics](basics.en.md)


</details>

## 6. 🟡 A closure panicked between `ptr::read` and `ptr::write`. What happens?

- A) nothing
- B) a double free
- C) a leak
- D) a compile error

<details>
<summary>Answer</summary>


**B.** Both the closure and the owner destroy the value. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How does `set_len(0)` help while working?

<details>
<summary>Answer</summary>


On a panic the `Vec` considers itself empty: a leak instead of UB. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `unsafe impl<T> Send for Owner<T> {}`. What is wrong?

- A) all is right
- B) there is no condition `T: Send`
- C) `Sync` is needed
- D) `Copy` is needed

<details>
<summary>Answer</summary>


**B.** Otherwise an `Rc` goes to another thread. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 How many bytes does `PhantomData<&'a T>` take?

- A) 8
- B) 16
- C) 0
- D) depends on `T`

<details>
<summary>Answer</summary>


**C.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 May safety be built on `Drop` having worked?

<details>
<summary>Answer</summary>


No: `mem::forget` is safe. A skipped `Drop` must give a leak. → [Expert](expert.en.md)


</details>

## 11. 🔴 What does `debug_assert!` instead of `assert!` in a safe function threaten?

- A) nothing
- B) there is no check in release, UB is possible
- C) slower
- D) does not compile

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 Why `NonNull<T>` and not `*mut T` in your own `Vec`?

<details>
<summary>Answer</summary>


It is covariant, as befits an owner, and gives a niche for `Option`. → [Expert](expert.en.md)


</details>
