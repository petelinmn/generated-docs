---
title: "Quiz: 12 · Investigations"
lang: en
track: dotnet-internals
kind: module
doc: quiz
slug: 12-investigations
part: 3
tags: [dotnet, clr, diagnostics, performance, incident-response]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Quiz: 12 · Investigations

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The processor is free, the pool queue grows. What is it?

- A) a memory leak
- B) pool starvation
- C) heavy calculations
- D) frequent collections

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What proves a leak?

- A) one snapshot
- B) two snapshots with a load between them
- C) the size of the process
- D) the exception counter

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 An internal array search method is at the top of a trace. Who is to blame?

<details>
<summary>Answer</summary>


The one who calls it: for example, `List.Contains` in a loop. → [Basics](basics.en.md)


</details>

## 4. 🟢 A server hung. What to do before a restart?

- A) nothing
- B) take counters, stacks and a dump
- C) update packages
- D) call `GC.Collect()`

<details>
<summary>Answer</summary>


**B.** There is no evidence after a restart. → [Basics](basics.en.md)


</details>

## 5. 🟢 A list was replaced with a `HashSet`, and the processor is as busy. Did the fix not help?

<details>
<summary>Answer</summary>


Not necessarily: if there is much work, the processor is busy with it. The number of orders a second has to be measured. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why take stacks twice?

<details>
<summary>Answer</summary>


A thread standing in the same place both times is stuck. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A process takes 3 GB, the heap after a full collection is 200 MB. Is it a leak in the managed heap?

- A) yes
- B) no
- C) only in .NET Framework
- D) depends on generation 0

<details>
<summary>Answer</summary>


**B.** Either the memory is not returned to the system yet, or native code took it. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A hundred threads in the stacks wait for a `lock`. Whom to look for?

<details>
<summary>Answer</summary>


The one thread that holds the lock: it shows the reason. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A node is 30% loaded, a service in Kubernetes is slow, the queue grows. A guess?

<details>
<summary>Answer</summary>


The pod hit its processor limit and is throttled. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 The memory of a process grows, the heap is flat. Which tool does not help?

- A) system tools for native memory
- B) `dotnet-gcdump`
- C) the thread count
- D) checking native libraries

<details>
<summary>Answer</summary>


**B.** It sees only managed objects. → [Expert](expert.en.md)


</details>

## 11. 🔴 What is bad about the guess "something with the network"?

<details>
<summary>Answer</summary>


It cannot be disproved. A consequence visible in numbers is needed. → [Expert](expert.en.md)


</details>

## 12. 🔴 What to put an alert on: processor load or p99 response time?

<details>
<summary>Answer</summary>


On p99: it describes the customer's trouble and not how busy the server is. → [Expert](expert.en.md)


</details>
