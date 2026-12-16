---
title: "Quiz: load testing"
lang: en
track: testing
kind: module
doc: quiz
slug: 13-load-testing
part: 3
tags: [load-testing, k6, latency-percentiles, throughput, performance-testing]
status: draft
updated: 2026-12-16
---

# Quiz: load testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does p99 = 2000 ms mean?

- A) 1% of requests are slower than 2000 ms
- B) 99% equal 2000 ms
- C) The mean is 2000 ms
- D) The maximum is 99 ms

<details><summary>Answer</summary>

**A.** That is the tail.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Why `thresholds`?

- A) The report format
- B) An automatic success criterion
- C) The number of users
- D) A delay between requests

<details><summary>Answer</summary>

**B.** An exit code for CI.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is a VU?

- A) A CPU unit
- B) A request kind
- C) A virtual user
- D) A tool version

<details><summary>Answer</summary>

**C.** It runs the scenario in a loop.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 A long run to find leaks?

- A) Spike
- B) Smoke
- C) Breakpoint
- D) Soak

<details><summary>Answer</summary>

**D.** Hours of load.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why does a mean of 49.8 mislead?

- A) Nobody got that latency
- B) It is above the maximum
- C) It is negative
- D) The median equals it

<details><summary>Answer</summary>

**A.** Two different modes.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happens in the closed model on a slowdown?

- A) There are more users
- B) RPS drops by itself
- C) RPS grows
- D) Nothing

<details><summary>Answer</summary>

**B.** VUs wait for the answer.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `constant-arrival-rate` give?

- A) A constant delay
- B) One request
- C) A set RPS regardless of responses
- D) A constant number of VUs

<details><summary>Answer</summary>

**C.** The open model.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Concurrency at 200 rps and 0.25 s?

- A) 800
- B) 200
- C) 0.25
- D) 50

<details><summary>Answer</summary>

**D.** Little's law.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Can the p95 of servers be averaged?

- A) No
- B) Yes
- C) Only for two
- D) Only with equal load

<details><summary>Answer</summary>

**A.** Distributions are needed.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why does measured latency grow with an overloaded generator?

- A) Thresholds are lower
- B) The generator itself waits for CPU
- C) The server caches
- D) The network is off

<details><summary>Answer</summary>

**B.** Measurements are distorted.
→ [Expert](expert.en.md)

</details>
