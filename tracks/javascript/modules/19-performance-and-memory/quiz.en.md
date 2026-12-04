---
title: "Quiz: Performance and memory"
lang: en
track: javascript
kind: module
doc: quiz
slug: 19-performance-and-memory
part: 3
tags: [performance,memory,garbage-collection,v8,profiling,memory-leak,perf-hooks]
versions: "Node.js 24, V8 13.6"
status: draft
updated: 2026-12-04
---

# Quiz: Performance and memory

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which time source suits measurements?

- A) `process.uptime()` rounded to seconds
- B) `performance.now()` — monotonic milliseconds
- C) `Date.now()`
- D) `new Date().getTime()`

<details><summary>Answer</summary>

**B.** `Date` clocks can jump when the time is synchronized.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why measure several runs after a warmup?

- A) It computes faster
- B) `performance.now()` works only after 5 calls
- C) The JIT does not optimize at once, a single measurement is distorted
- D) Node.js limits the number of calls

<details><summary>Answer</summary>

**C.** The median is taken to discard outliers.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is faster for frequent element lookup in a large collection?

- A) `Array.includes`
- B) `Array.indexOf`
- C) A `for` loop over an array
- D) `Set.has`

<details><summary>Answer</summary>

**D.** A `Set` lookup is by hash, in an array it is linear.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is a memory leak in JavaScript?

- A) An unneeded object that stays reachable
- B) A forgotten `free` call
- C) Any growth of `heapUsed`
- D) An object with no references

<details><summary>Answer</summary>

**A.** The collector frees only unreachable objects.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does the `--cpu-prof` flag do?

- A) Disables the GC
- B) Writes a `.cpuprofile` when the process ends
- C) Enables a CPU limit
- D) Speeds up the JIT

<details><summary>Answer</summary>

**B.** The file is opened in DevTools or analyzed by samples.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which approach reduces the risk of listener leaks?

- A) Suppressing the warning
- B) Adding listeners in a loop
- C) `once` or removing the listener with `off` when the work is done
- D) Raising `setMaxListeners`

<details><summary>Answer</summary>

**C.** Raising the limit only hides the problem.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `monitorEventLoopDelay` measure?

- A) Database response time
- B) Heap size
- C) The number of timers
- D) How late the event loop is because of blocking

<details><summary>Answer</summary>

**D.** A large delay is a sign of heavy synchronous code.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What happens if the old generation exceeds `--max-old-space-size`?

- A) The process crashes (heap out of memory)
- B) The heap grows automatically
- C) Node.js swaps without errors
- D) A catchable exception is thrown

<details><summary>Answer</summary>

**A.** It is a fatal V8 error, `try/catch` does not catch it.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why does `delete obj.a` hurt performance?

- A) It does not; it is optimized
- B) The object moves to slow dictionary mode
- C) The hidden class of all objects is removed
- D) A full garbage collection starts

<details><summary>Answer</summary>

**B.** Assigning `undefined` keeps the object's shape.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What happens to the array elements kind when `1.5` is pushed into an array of small integers?

- A) Becomes HOLEY
- B) The array is copied into a dictionary
- C) Smi → Double, it never goes back
- D) Stays Smi

<details><summary>Answer</summary>

**C.** Transitions are one-way.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 What does a slice of a buffer created with `Buffer.allocUnsafe(10)` hold?

- A) Only 10 bytes
- B) Nothing
- C) The whole V8 heap
- D) The whole shared 8 KiB pool

<details><summary>Answer</summary>

**D.** For long-lived data copy the buffer.
→ [Expert theory](expert.en.md)

</details>
