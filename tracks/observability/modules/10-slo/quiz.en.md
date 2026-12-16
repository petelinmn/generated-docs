---
title: "Quiz: SLI, SLO and error budgets"
lang: en
track: observability
kind: module
doc: quiz
slug: 10-slo
part: 2
tags: [observability, sli, slo, error-budget, burn-rate]
status: draft
updated: 2026-12-16
---

# Quiz: SLI, SLO and error budgets

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is an SLO?

- A) A contract with penalties
- B) A CPU metric
- C) A dashboard
- D) The target value of an SLI over a window

<details><summary>Answer</summary>

**D.** A target.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How much downtime does 99.9% over 30 days allow?

- A) 43.2 minutes
- B) 7 hours
- C) 4.3 minutes
- D) 1 day

<details><summary>Answer</summary>

**A.** From the output.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How much budget was spent in the example?

- A) 100%
- B) 40%
- C) 4%
- D) 99%

<details><summary>Answer</summary>

**B.** 4800 of 12000.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does a burn rate of 1 mean?

- A) No errors
- B) The budget ends in an hour
- C) The budget ends exactly at the end of the window
- D) Everything is broken

<details><summary>Answer</summary>

**C.** The normal pace.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why did the spike not page?

- A) The rule is not loaded
- B) A label is missing
- C) The window is too short
- D) Over an hour the share is below the threshold

<details><summary>Answer</summary>

**D.** Both windows are needed.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why the 5-minute window?

- A) So that the alert resolves after a fix
- B) To save memory
- C) For rounding
- D) It is not needed

<details><summary>Answer</summary>

**A.** Currency.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 The threshold 14.4 for an SLO of 99.9% equals…

- A) 99.9%
- B) 1.44% of errors
- C) 14.4%
- D) 0.144%

<details><summary>Answer</summary>

**B.** 14.4 × 0.1%.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why is 100% a bad target?

- A) Too easy
- B) Forbidden by the SLA
- C) It leaves no budget
- D) It cannot be written in PromQL

<details><summary>Answer</summary>

**C.** Changes become impossible.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is the share of fast requests better than an average percentile?

- A) It is always smaller
- B) It needs no histograms
- C) It does not depend on traffic
- D) It adds up across instances

<details><summary>Answer</summary>

**D.** Percentiles cannot be averaged.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How do SLO and SLA relate?

- A) The SLO is usually stricter
- B) The SLA is stricter
- C) Always equal
- D) Unrelated

<details><summary>Answer</summary>

**A.** A margin before penalties.
→ [Expert](expert.en.md)

</details>
