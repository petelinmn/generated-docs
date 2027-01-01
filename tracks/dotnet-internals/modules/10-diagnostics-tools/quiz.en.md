---
title: "Quiz: 10 · Diagnostics tools"
lang: en
track: dotnet-internals
kind: module
doc: quiz
slug: 10-diagnostics-tools
part: 3
tags: [dotnet, clr, diagnostics, eventpipe, dotnet-trace, dotnet-counters, dotnet-dump]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Quiz: 10 · Diagnostics tools

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where to start if a service became slow?

- A) with a dump
- B) with counters
- C) with a restart
- D) with rewriting the code

<details>
<summary>Answer</summary>


**B.** They are cheap and hint at the next step. → [Basics](basics.en.md)


</details>

## 2. 🟢 Which tool shows in which method the processor spends time?

- A) `dotnet-gcdump`
- B) `dotnet-trace`
- C) `dotnet-dump`
- D) `dotnet build`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 `cpu.time` = 2.0 on a server with 8 cores. How much is busy?

<details>
<summary>Answer</summary>


Two cores of eight: the counter shows processor seconds per second. → [Basics](basics.en.md)


</details>

## 4. 🟢 Which tool stops the process for seconds?

- A) `dotnet-counters`
- B) `dotnet-trace`
- C) `dotnet-dump`
- D) none

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 5. 🟢 The first line of `topN` is `WaitHandle.WaitFor…`, 50%. Is it the culprit?

<details>
<summary>Answer</summary>


No: it is a sleeping thread. One looks for the first method that works. → [Basics](basics.en.md)


</details>

## 6. 🟡 There are few threads, the processor is free, requests do not end. Which dump command helps?

- A) `dumpheap -stat`
- B) `dumpasync`
- C) `eeheap`
- D) `pe`

<details>
<summary>Answer</summary>


**B.** Waiting async methods take no threads. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What is more expensive when nobody listens: an `EventSource` or a log record?

<details>
<summary>Answer</summary>


A log record. A switched off `EventSource` is one check. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why must a customer number not be a metric tag?

<details>
<summary>Answer</summary>


A separate series is kept for every value; millions of series overload the system. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What is `GCAllocationTick`?

- A) every allocation
- B) a sample roughly once per 100 KB
- C) the start of a collection
- D) an error

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 `dotnet-counters ps` on a node does not see a process in a container. Why?

<details>
<summary>Answer</summary>


The diagnostic socket lies in the container's `/tmp`, and the process space is another one. → [Expert](expert.en.md)


</details>

## 11. 🔴 Why close the diagnostic port in a foreign environment?

- A) for speed
- B) the memory of the process can be obtained through it
- C) it takes a TCP port
- D) it hinders the collector

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 A trace shows the method `Encrypt` from a native library as one line. What to look inside with?

<details>
<summary>Answer</summary>


`perf` or `dotnet-trace collect-linux` on Linux, PerfView or WPR on Windows. → [Expert](expert.en.md)


</details>
