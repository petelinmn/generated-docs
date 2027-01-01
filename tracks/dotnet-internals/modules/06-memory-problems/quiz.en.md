---
title: "Quiz: 06 · Memory problems"
lang: en
track: dotnet-internals
kind: module
doc: quiz
slug: 06-memory-problems
part: 2
tags: [dotnet, clr, memory-leaks, diagnostics, finalizers, garbage-collection]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Quiz: 06 · Memory problems

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Who holds whom in `service.Changed += page.Refresh`?

- A) the page holds the service
- B) the service holds the page
- C) nobody
- D) both die together

<details>
<summary>Answer</summary>


**B.** The delegate in the event contains a reference to the page. → [Basics](basics.en.md)


</details>

## 2. 🟢 What tells a leak from normal work?

- A) a big process memory
- B) growth of the heap after full collections
- C) frequent collections of generation 0
- D) the presence of `static`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why does `x.Changed -= () => Refresh()` not unsubscribe?

<details>
<summary>Answer</summary>


It is a new delegate, the list of the event has no such one. → [Basics](basics.en.md)


</details>

## 4. 🟢 Which command shows who holds an object?

- A) `dumpheap -stat`
- B) `gcroot`
- C) `dotnet build`
- D) `GC.Collect`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why is a snapshot taken before a restart?

<details>
<summary>Answer</summary>


A restart frees memory and destroys the evidence. → [Basics](basics.en.md)


</details>

## 6. 🟡 How many threads execute finalizers?

- A) one per core
- B) one per program
- C) pool threads
- D) the main thread

<details>
<summary>Answer</summary>


**B.** A slow finalizer delays everybody. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 `Rent(100_000)` returned an array of length 131,072. What to do?

<details>
<summary>Answer</summary>


Work with the first 100,000 through `AsSpan(0, 100_000)`; the rest is someone else's garbage. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 After `Return` the buffer was written once more. What does it threaten?

- A) an exception
- B) damage to the data of another request
- C) a leak
- D) nothing

<details>
<summary>Answer</summary>


**B.** The array may already have been given to another. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 The large object heap is 200 MB, 100 are taken. Why?

<details>
<summary>Answer</summary>


Holes from freed arrays: this heap is usually not compacted. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A process grew to 3 GB, the heap is 200 MB. What certainly does not help?

- A) checking native libraries
- B) counting threads
- C) `dumpheap -stat`
- D) looking at the number of loaded assemblies

<details>
<summary>Answer</summary>


**C.** It shows only the managed heap. → [Expert](expert.en.md)


</details>

## 11. 🔴 `gcroot` found no roots. What does it mean?

<details>
<summary>Answer</summary>


The object is unreachable and waits for a collection; it is not a leak. → [Expert](expert.en.md)


</details>

## 12. 🔴 A note to someone else's object has to be kept without prolonging its life. What to take?

- A) `Dictionary`
- B) `ConditionalWeakTable`
- C) a `static` field
- D) `ThreadLocal`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
