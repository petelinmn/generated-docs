---
title: "Quiz: evals"
lang: en
track: llm
kind: module
doc: quiz
slug: 10-evals
part: 2
tags: [llm,evals,metrics,llm-as-judge,regression-testing,dataset]
versions: "Python 3.12+ (checked on 3.15); stdlib only, stub judge"
status: draft
updated: 2026-12-03
---

# Quiz: evals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is an eval?

- A) An API key
- B) A repeatable quality check on a set of cases
- C) A model type
- D) A token format

<details><summary>Answer</summary>

**B.** It gives a metric and a list of failures.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why does strict matching give less than containment in the example?

- A) The metrics are the same
- B) Containment is always worse
- C) "The answer is 4." is correct in meaning but not equal to "4"
- D) A Python bug

<details><summary>Answer</summary>

**C.** 0.33 against 0.67.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why review failures manually?

- A) It is not needed
- B) For speed
- C) For encryption
- D) The error may be in the dataset, not in the system

<details><summary>Answer</summary>

**D.** It is part of a run.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What should the dataset include?

- A) Real, edge cases and previously found errors
- B) Only easy cases
- C) Only one example
- D) Random words

<details><summary>Answer</summary>

**A.** Grow it as you find more.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why a held-out set?

- A) It is not needed
- B) So the system is not tuned to the same set
- C) To save space
- D) For speed

<details><summary>Answer</summary>

**B.** Otherwise the score is inflated.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What biases can an LLM judge have?

- A) None
- B) Only toward Python
- C) Toward length, position and own style
- D) Only toward color

<details><summary>Answer</summary>

**C.** A judge must be calibrated on human ratings.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to check positional bias?

- A) Raise the temperature
- B) Remove the rubric
- C) No way
- D) Compare twice with swapped positions

<details><summary>Answer</summary>

**D.** The "always first" judge gave `inconsistent`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does a regression threshold do?

- A) Blocks a change worsening metrics beyond the tolerance
- B) Speeds up the model
- C) Compresses the dataset
- D) Enlarges the window

<details><summary>Answer</summary>

**A.** A 0.10 drop of `exact` was caught.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How to account for noise in a small set?

- A) Shrink the set
- B) Repeat runs and compare to the spread
- C) Ignore it
- D) Pick the best run

<details><summary>Answer</summary>

**B.** A difference smaller than noise is no reason to decide.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How to evaluate RAG?

- A) Only the length
- B) Do not evaluate
- C) Retrieval and answer separately
- D) Only the answer

<details><summary>Answer</summary>

**C.** That shows which node is broken.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why can optimizing a metric be harmful?

- A) There is no such thing as a metric
- B) It is always good
- C) It encrypts data
- D) A metric is a proxy of the goal and may diverge from quality

<details><summary>Answer</summary>

**D.** Check failures by eye.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What is dataset leakage?

- A) Evaluation examples getting into the prompt or training
- B) Losing a file
- C) A network error
- D) Vocabulary growth

<details><summary>Answer</summary>

**A.** The score is inflated.
→ [Expert theory](expert.en.md)

</details>
