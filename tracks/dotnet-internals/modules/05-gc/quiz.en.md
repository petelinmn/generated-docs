---
title: "Quiz: 05 · The garbage collector"
lang: en
track: dotnet-internals
kind: module
doc: quiz
slug: 05-gc
part: 2
tags: [dotnet, clr, garbage-collection, memory, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Quiz: 05 · The garbage collector

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a program mainly pay for in a collection?

- A) the number of thrown away objects
- B) the number of survivors
- C) the number of classes
- D) the size of the program

<details>
<summary>Answer</summary>


**B.** Survivors have to be walked and moved. → [Basics](basics.en.md)


</details>

## 2. 🟢 An object survived one collection. Which generation is it in?

- A) 0
- B) 1
- C) 2
- D) it no longer exists

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Two objects refer to each other, nobody else refers to them. What happens?

<details>
<summary>Answer</summary>


Both disappear: there is no path to them from the roots. → [Basics](basics.en.md)


</details>

## 4. 🟢 Which of these is a root?

- A) a static field
- B) a field of any object
- C) a weak reference
- D) a class name

<details>
<summary>Answer</summary>


**A.** A field of an object matters only if the object itself is reachable. → [Basics](basics.en.md)


</details>

## 5. 🟢 A program created and abandoned a million small objects in a second. Is it bad?

<details>
<summary>Answer</summary>


Usually not: collections of generation 0 are fast, there are almost no survivors. → [Basics](basics.en.md)


</details>

## 6. 🟡 An array of 100,000 bytes gets…

- A) to generation 0
- B) to the large object heap
- C) on the stack
- D) to the pinned heap

<details>
<summary>Answer</summary>


**B.** A full collection cleans it. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Which mode to choose for a container with one core and 256 MB?

<details>
<summary>Answer</summary>


Workstation: less memory, and several heaps on one core are of no use. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What share of the container's memory does the runtime give to the heap by default?

- A) 25%
- B) 50%
- C) 75%
- D) 100%

<details>
<summary>Answer</summary>


**C.** The rest is stacks, code, native memory. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why is a list for a million items worth creating with a capacity?

<details>
<summary>Answer</summary>


Otherwise the array doubles dozens of times, and big copies pile up in the LOH. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What is a write barrier for?

- A) protecting from races
- B) marking the parts of the old heap where references to young objects appeared
- C) zeroing memory
- D) forbidding writes during a pause

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 Can the finalizer of an object run while its method is executing?

<details>
<summary>Answer</summary>


Yes: after the last access to `this` the object is no longer a root. The protection is `GC.KeepAlive` or `SafeHandle`. → [Expert](expert.en.md)


</details>

## 12. 🔴 What does a background collection not do?

- A) it does not mark
- B) it does not compact
- C) it does not stop threads at all
- D) it does not touch generation 2

<details>
<summary>Answer</summary>


**B.** It does have short stops. → [Expert](expert.en.md)


</details>
