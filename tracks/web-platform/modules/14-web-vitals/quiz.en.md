---
title: "Quiz: Core Web Vitals"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 14-web-vitals
part: 3
tags: [web-platform, performance, web-vitals, lcp, inp, cls]
versions: "Web Vitals (LCP, INP, CLS); Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Quiz: Core Web Vitals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does INP measure?

- A) load time
- B) delay of response to actions
- C) layout shifts
- D) page size

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 The "good" LCP value?

<details><summary>Answer</summary>

No more than 2.5 s.

</details>

## 3. 🟢 What causes CLS?

- [ ] A) an image without dimensions
- [ ] B) `transform`
- [ ] C) a banner inserted above
- [ ] D) a slow server

<details><summary>Answer</summary>

**A, C.**

</details>

## 4. 🟢 Where to get the experience of real users?

<details><summary>Answer</summary>

Field data (RUM, Chrome UX Report).

</details>

## 5. 🟡 What does p75 = 2.4 s for LCP mean?

<details><summary>Answer</summary>

75% of visits are no worse than 2.4 s.

</details>

## 6. 🟡 Does a shift 100 ms after a click enter CLS?

<details><summary>Answer</summary>

No.

</details>

## 7. 🟡 Does Lighthouse measure INP in a normal run?

<details><summary>Answer</summary>

No: there is no user; TBT is used.

</details>

## 8. 🟡 How to lower the INP of a long handler?

<details><summary>Answer</summary>

Show a response first, then split or move the work.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How is CLS summed?

<details><summary>Answer</summary>

The largest window of shifts is taken.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 LCP is poor. Where to start?

<details><summary>Key points of a good answer</summary>

- identify the element;
- split into the four parts;
- fix the largest.

</details>
