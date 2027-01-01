---
title: "Quiz: 03 · Types in memory"
lang: en
track: dotnet-internals
kind: module
doc: quiz
slug: 03-type-system-and-layout
part: 1
tags: [dotnet, clr, memory-layout, boxing, type-system]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Quiz: 03 · Types in memory

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many bytes does an object of a class with one `int` take on x64?

- A) 4
- B) 12
- C) 24
- D) 32

<details>
<summary>Answer</summary>


**C.** 16 service bytes, 4 useful, 4 empty. → [Basics](basics.en.md)


</details>

## 2. 🟢 The struct `{ bool; long; bool }` takes 24 bytes. How to make it 16?

<details>
<summary>Answer</summary>


Put `long` first or set `LayoutKind.Auto`. → [Basics](basics.en.md)


</details>

## 3. 🟢 `int n = 5; object o = n; n = 6;` What is `(int)o`?

- A) 5
- B) 6
- C) 0
- D) an exception

<details>
<summary>Answer</summary>


**A.** The box has a copy. → [Basics](basics.en.md)


</details>

## 4. 🟢 Where does a struct field of a class lie?

- A) on the stack
- B) on the heap, inside the object
- C) in static memory
- D) in a separate box

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why does walking a million objects take longer than a million structs in an array?

<details>
<summary>Answer</summary>


Objects are scattered, and the processor goes to memory for each; structs lie in a row and come several at once. → [Basics](basics.en.md)


</details>

## 6. 🟡 The initializer of a static field threw an exception. What happens at the second access?

- A) a new attempt
- B) `TypeInitializationException` again
- C) `null`
- D) the default value of the field

<details>
<summary>Answer</summary>


**B.** The type is broken until a restart. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Two threads increase neighbouring counters in an array, and together they are slower than one. Why?

<details>
<summary>Answer</summary>


False sharing: the counters are in one cache line. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What is good about `[InlineArray(8)]`?

- A) it grows by itself
- B) it keeps elements inside a struct without an allocation
- C) it is thread-safe
- D) it keeps different types

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A struct is a dictionary key without `IEquatable<T>`. What is bad about it?

<details>
<summary>Answer</summary>


The comparison goes through `object.Equals`: boxing and sometimes reflection. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What changes in an object on entering `lock` without contention?

- A) the type pointer
- B) the header: a thread number is written there
- C) the first field
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 `Counter<T>.Value` is a static field. How many of them do `Counter<string>` and `Counter<Order>` have?

- A) one common
- B) two
- C) none
- D) it depends on the JIT

<details>
<summary>Answer</summary>


**B.** The code is shared, static fields are not. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why does the hash code of an object not change when the collector moved it?

<details>
<summary>Answer</summary>


It is written into the header on the first request and travels with the object. → [Expert](expert.en.md)


</details>
