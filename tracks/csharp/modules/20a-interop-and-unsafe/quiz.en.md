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
status: verified
updated: 2026-12-30
---

# Quiz: Interop and unsafe

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does P/Invoke do?

<details><summary>Answer</summary>

It calls a function from a native library: from a declaration with the signature .NET loads the library, converts the arguments and passes control.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which type maps to `size_t`?

- A) `int`
- B) `long`
- C) `nuint`
- D) `uint`

<details><summary>Answer</summary>

**C.** `size_t` is as wide as a pointer, and so is `nuint`. `int` and `uint` are always 32 bits and `long` is always 64, so on some platforms they do not match.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `ByteLength("чай")` return?

<details><summary>Answer</summary>

6: the string is passed as UTF-8, each Cyrillic letter takes two bytes, and `strlen` counts bytes.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What if the function is not in the library?

<details><summary>Answer</summary>

`EntryPointNotFoundException` on the first call: the build does not check that the function exists.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why `fixed`?

<details><summary>Answer</summary>

So that the array address does not change during garbage collection while the code holds a pointer.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements

- [ ] A) Field order affects the size of a struct.
- [ ] B) `Span` requires `unsafe`.
- [ ] C) `SafeHandle` releases a resource once.
- [ ] D) `stackalloc` allocates on the heap.

<details><summary>Answer</summary>

**A, C.** B is wrong: `Span` is safe and checks bounds. D is wrong: `stackalloc` allocates on the stack.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the bug: `fixed (int* p = a) { saved = p; }`, then reading `saved`.

<details><summary>Answer</summary>

The pointer escaped `fixed`: the array is no longer pinned and may move, so `saved` points at memory that is not its own.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What must a callback from C not do?

<details><summary>Key points of a good answer</summary>

- let exceptions out: they terminate the process;
- rely on a delegate staying alive without a reference: the garbage collector may collect it while native code holds the pointer.

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 `Unsafe.SizeOf` and `Marshal.SizeOf` for `{bool; char}`?

<details><summary>Answer</summary>

4 and 8: in managed memory a `bool` takes 1 byte and a `char` 2 plus alignment; by default marshalling turns a `bool` into a 4-byte `BOOL`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is `LibraryImport` better for Native AOT?

<details><summary>Answer</summary>

The marshalling code is created at build time, while `DllImport` builds a stub at run time, which Native AOT cannot do for complex signatures.
→ [Expert](expert.en.md)

</details>
