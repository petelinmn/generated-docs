---
title: "Quiz: 04 · JIT compilation"
lang: en
track: dotnet-internals
kind: module
doc: quiz
slug: 04-jit
part: 1
tags: [dotnet, clr, jit, tiered-compilation, pgo, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Quiz: 04 · JIT compilation

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does the JIT do on the first call of a method?

- A) full optimization
- B) a quick compilation without optimizations
- C) nothing, IL is executed as it is
- D) downloads ready code

<details>
<summary>Answer</summary>


**B.** The exception is methods with ready ReadyToRun code. → [Basics](basics.en.md)


</details>

## 2. 🟢 When does a method get to tier 1?

- A) in an hour
- B) after 30 calls and gathering a profile, in the background
- C) after garbage collection
- D) in a Release build

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What is inlining?

<details>
<summary>Answer</summary>


The body of a method is put in place of the call; other optimizations become possible after it. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why must speed not be measured by one run?

<details>
<summary>Answer</summary>


It includes compilation and unoptimized code. → [Basics](basics.en.md)


</details>

## 5. 🟢 What does ReadyToRun give?

- A) a fast start
- B) a smaller size
- C) doing without the .NET runtime
- D) a better speed after warm-up

<details>
<summary>Answer</summary>


**A.** The size grows, and after warm-up the code is the same. → [Basics](basics.en.md)


</details>

## 6. 🟡 An interface has two implementations, but one comes in 99% of cases. What does PGO do?

- A) nothing
- B) checks the frequent type and inlines its method
- C) deletes the second one
- D) gives a warning

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 In which loop does a bounds check remain?

- A) `for (i = 0; i < a.Length; i++) s += a[i];`
- B) `foreach (var x in a) s += x;`
- C) `for (i = 0; i != n; i++) s += a[i];`
- D) in all of them

<details>
<summary>Answer</summary>


**C.** The JIT does not know how `n` is related to the length. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What is harmful about `AggressiveOptimization`?

<details>
<summary>Answer</summary>


The method is compiled fully at once and gets no profile; often it is slower than ordinary tier 1. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 How to help a small method with an argument check to be inlined?

<details>
<summary>Answer</summary>


Move the `throw` to a separate method. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What does `Tier1-OSR` in the list mean?

- A) an error
- B) the code was replaced in the middle of a long loop
- C) code from ReadyToRun
- D) code without a profile

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 `while (!_stop) { }` works in Debug and hangs in Release. Why?

<details>
<summary>Answer</summary>


The field was read once, and the loop became endless. `Volatile.Read` or a cancellation token is needed. → [Expert](expert.en.md)


</details>

## 12. 🔴 A temporary object gives no allocations, but after it is added to a log it gives 24 bytes. Why?

<details>
<summary>Answer</summary>


The reference went to a call that is not inlined: the object "escapes", and it has to be created on the heap. → [Expert](expert.en.md)


</details>
