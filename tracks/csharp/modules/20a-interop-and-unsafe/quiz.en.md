---
title: "Quiz: Interop and unsafe"
lang: en
track: csharp
kind: module
doc: quiz
slug: 20a-interop-and-unsafe
part: 3
tags: [interop, pinvoke, unsafe, pointers, native-memory]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-29
---

# Quiz: Interop and unsafe

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does P/Invoke do?

<details><summary>Answer</summary>

Calls a function from a native library.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which type maps to `size_t`?

- A) `int`
- B) `long`
- C) `nuint`
- D) `uint`

<details><summary>Answer</summary>

**C.**

</details>

## 3. 🟢 What does `ByteLength("чай")` return?

<details><summary>Answer</summary>

6.

</details>

## 4. 🟢 What if the function is not in the library?

<details><summary>Answer</summary>

`EntryPointNotFoundException` at call time.

</details>

## 5. 🟡 Why `fixed`?

<details><summary>Answer</summary>

So that the array address does not change during garbage collection.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements

- [ ] A) Field order affects the size of a struct.
- [ ] B) `Span` requires `unsafe`.
- [ ] C) `SafeHandle` releases a resource once.
- [ ] D) `stackalloc` allocates on the heap.

<details><summary>Answer</summary>

**A, C.**

</details>

## 7. 🟡 Find the bug: `fixed (int* p = a) { saved = p; }`, then reading `saved`.

<details><summary>Answer</summary>

After `fixed` the array may move: the pointer is invalid.

</details>

## 8. 🟡 What must a callback from C not do?

<details><summary>Key points of a good answer</summary>

- let exceptions out;
- rely on the delegate being alive without a reference.

</details>

## 9. 🔴 `Unsafe.SizeOf` and `Marshal.SizeOf` for `{bool; char}`?

<details><summary>Answer</summary>

4 and 8.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is `LibraryImport` better for Native AOT?

<details><summary>Answer</summary>

The marshalling code is created at build time, not at run time.

</details>
