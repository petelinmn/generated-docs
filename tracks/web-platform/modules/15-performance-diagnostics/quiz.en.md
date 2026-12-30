---
title: "Quiz: Performance diagnostics"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 15-performance-diagnostics
part: 3
tags: [web-platform, performance, devtools, profiling, memory-leaks, long-tasks]
versions: "Microsoft Edge 159 DevTools"
status: draft
updated: 2026-12-30
---

# Quiz: Performance diagnostics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which tab shows who took the thread?

- A) Network
- B) Performance
- C) Application
- D) Sources

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 The long task threshold?

<details><summary>Answer</summary>

50 ms.

</details>

## 3. 🟢 Where to look for unused code?

<details><summary>Answer</summary>

Coverage.

</details>

## 4. 🟢 Why measure again after a change?

<details><summary>Answer</summary>

To make sure it got better.

</details>

## 5. 🟡 Why do nodes removed from the page stay in memory?

<details><summary>Answer</summary>

Something references them.

</details>

## 6. 🟡 Select common leak causes

- [ ] A) a `window` handler never removed
- [ ] B) a local variable in a finished function
- [ ] C) an unbounded cache
- [ ] D) a `setInterval` never stopped

<details><summary>Answer</summary>

**A, C, D.**

</details>

## 7. 🟡 What does a slow frame entry name?

<details><summary>Answer</summary>

Duration, blocking time and scripts with their invoker and function.

</details>

## 8. 🟡 Find the mistake: one `console.time` measurement before and after

<details><summary>Answer</summary>

Variance is large; repeats and a median are needed.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does `measureUserAgentSpecificMemory` require?

<details><summary>Answer</summary>

Cross-origin isolation.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 An application gets "fat" over a day of work. The plan?

<details><summary>Key points of a good answer</summary>

- reproduce with a repeated action;
- compare heap snapshots;
- find the reference in Retainers and remove it;
- measure again.

</details>
