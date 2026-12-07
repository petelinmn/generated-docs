---
title: "Quiz: A prompt evaluation pipeline"
lang: en
track: llm
kind: recipe
doc: quiz
slug: llm-eval-pipeline
part: 2
tags: [evals, regression-testing, llm-as-judge, metrics, ci]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Quiz: A prompt evaluation pipeline

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where do the best dataset cases come from?

- A) A single case
- B) From real requests and failures
- C) From a textbook
- D) Model-generated, unchecked

<details><summary>Answer</summary>

**B.** They reflect real use.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is a baseline?

- A) The first row
- B) A 50% threshold
- C) The version you compare against
- D) The weakest model

<details><summary>Answer</summary>

**C.** Usually the one in production.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to check a class label?

- A) With a judge
- B) By hand every time
- C) Not at all
- D) With code

<details><summary>Answer</summary>

**D.** Exact and free.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What to do with a production failure?

- A) Add it to the dataset
- B) Forget after fixing
- C) Only mention it in chat
- D) Raise temperature

<details><summary>Answer</summary>

**A.** It guards against return.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Accuracy 0.83 and 0.83. Ship without looking?

- A) No, it is always worse
- B) No, check which cases broke
- C) Yes
- D) Yes if cheaper

<details><summary>Answer</summary>

**B.** The error mix changed.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 9 of 10 against 8 of 10. The conclusion?

- A) The second is better
- B) They are equal
- C) Not established: the sample is small
- D) The first is surely 10% better

<details><summary>Answer</summary>

**C.** The intervals overlap.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The judge returned "Looks good!" instead of JSON. What to do?

- A) Count as success
- B) Skip silently
- C) Stop forever
- D) Count as failure or retry and flag

<details><summary>Answer</summary>

**D.** A silent pass is dangerous.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why pin the model version?

- A) So result changes are explained by your changes
- B) It is cheaper
- C) It is faster
- D) CI requires it

<details><summary>Answer</summary>

**A.** Aliases move.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The prompt was tuned on the set to 100% for a month. What does it mean?

- A) The model fine-tuned itself
- B) Possible overfitting; a held-out set is needed
- C) The system is perfect
- D) The set is no longer needed

<details><summary>Answer</summary>

**B.** Check on fresh data.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A judge favours the first of two answers. The remedy?

- A) Raise max_tokens
- B) Remove the rubric
- C) Run both orders and count consistent verdicts
- D) Always put the new one first

<details><summary>Answer</summary>

**C.** It cancels position bias.
→ [Expert theory](expert.en.md)

</details>
