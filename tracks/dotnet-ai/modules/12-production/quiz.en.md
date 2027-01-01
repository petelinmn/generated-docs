---
title: "Quiz: 12 · Production"
lang: en
track: dotnet-ai
kind: module
doc: quiz
slug: 12-production
part: 3
tags: [dotnet, llm, cost, observability, rate-limiting, local-models]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# Quiz: 12 · Production

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why is the sixth question of a dialog more expensive than the first?

- A) the model gets tired
- B) the whole history is sent with it
- C) the provider raises the price
- D) the answer is longer

<details>
<summary>Answer</summary>


**B.** A model has no memory between requests. → [Basics](basics.en.md)


</details>

## 2. 🟢 Where to learn the number of tokens of an answer?

- A) `response.Usage`
- B) `response.Text.Length`
- C) only in the bill
- D) `options.MaxOutputTokens`

<details>
<summary>Answer</summary>


**A.** The length of a text is not tokens. → [Basics](basics.en.md)


</details>

## 3. 🟢 When to check a customer's limit?

- A) after the answer
- B) before the call to the model
- C) once a day
- D) in the prompt

<details>
<summary>Answer</summary>


**B.** Then a refusal costs nothing. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why have a limit at the provider if you have your own?

<details>
<summary>Answer</summary>


It works when there is a mistake in your code or the key has leaked. → [Basics](basics.en.md)


</details>

## 5. 🟢 The model `small` was requested, `small-2026-11` answered. What does it mean?

<details>
<summary>Answer</summary>


A name without a date points to the current version; the provider may change it. → [Basics](basics.en.md)


</details>

## 6. 🟡 Which timeout notices a hang without cutting long answers?

- A) a common one of 10 seconds
- B) for the first word
- C) none
- D) for connecting

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Can one switch to a fallback provider in the middle of an answer?

<details>
<summary>Answer</summary>


No: the customer already sees the beginning, and the second answer does not fit it. Only before the first word. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why does `GetHashCode` of a string not suit experiment groups?

- A) it is slow
- B) it differs in every process
- C) it may be negative
- D) it is obsolete

<details>
<summary>Answer</summary>


**B.** After a restart a customer would get into another group. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 The small model passes 70% of questions to the large one. The conclusion?

<details>
<summary>Answer</summary>


The cascade is unprofitable: most questions are paid for twice. Routing by topic or the large model at once is needed. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 The current time was added to the start of the system prompt, and the bill grew. Why?

<details>
<summary>Answer</summary>


The start of a request is new every time, and the provider's prompt cache does not work. → [Expert](expert.en.md)


</details>

## 11. 🔴 Can the embedding model be replaced without touching the index?

- A) yes
- B) no, the vectors are not comparable
- C) yes, if the size is the same
- D) only with one provider

<details>
<summary>Answer</summary>


**B.** The same size does not make them comparable. → [Expert](expert.en.md)


</details>

## 12. 🔴 Quality fell, there were no deployments. What to look at first?

<details>
<summary>Answer</summary>


Which model answered: `gen_ai.response.model` before and after. Then the example set. → [Expert](expert.en.md)


</details>
