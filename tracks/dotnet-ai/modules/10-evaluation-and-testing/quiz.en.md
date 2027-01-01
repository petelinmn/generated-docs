---
title: "Quiz: 10 · Evaluation and testing"
lang: en
track: dotnet-ai
kind: module
doc: quiz
slug: 10-evaluation-and-testing
part: 3
tags: [dotnet, llm, evals, testing, xunit, llm-judge]
versions: ".NET 11; Microsoft.Extensions.AI.Evaluation 11.1; xUnit 4.0; Microsoft.Agents.AI 1.29"
status: draft
updated: 2027-01-01
---

# Quiz: 10 · Evaluation and testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to check that a refund over 50 does not pass without an employee?

- A) ask a real model a hundred times
- B) with a test: a fake model asks to return 300
- C) write the rule in the prompt
- D) look at the feedback

<details>
<summary>Answer</summary>


**B.** This is a rule of the code, and it must always work. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does an evaluation measure?

- A) the speed of a build
- B) the share of good answers of a model on an example set
- C) code coverage
- D) the number of tokens

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why do two prompts need the same set?

- A) it is faster
- B) otherwise the difference may come from the questions and not the prompts
- C) the library requires it
- D) it is cheaper

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 A customer complained about a wrong answer. What to do besides fixing it?

- A) nothing
- B) add the case to the set
- C) delete the conversation
- D) raise the temperature

<details>
<summary>Answer</summary>


**B.** Otherwise the error will return unnoticed. → [Basics](basics.en.md)


</details>

## 5. 🟢 What is dangerous about a test that calls a real model and compares a string?

<details>
<summary>Answer</summary>


It fails at random: the model answers in different words, the network may fail, and every run costs money. → [Basics](basics.en.md)


</details>

## 6. 🟡 The needed article is not among those found. What to fix?

- A) the prompt of the answer
- B) the search: chunking, the index, the query
- C) the judge
- D) the temperature

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The second build spent nothing on calls. Why?

- A) an error
- B) the request did not change, and the answer was taken from the cache
- C) the model is free
- D) the evaluation was not run

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 An agent confidently answered about an order without a tool call. Which check catches this?

- A) `FluencyEvaluator`
- B) `ToolCalledCheck`
- C) the length of the answer
- D) BLEU

<details>
<summary>Answer</summary>


**B.** Text can be smooth and invented at the same time. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What must be done before trusting a model as a judge?

<details>
<summary>Answer</summary>


Compare its marks with a person's marking on a few dozen answers. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 17 of 20 against 19 of 20. What is the conclusion?

- A) the second variant is 10% better
- B) there is little data: the intervals overlap
- C) the first is better
- D) both are bad

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 The judge returned text in a wrong format. What is in the metric?

- A) 0
- B) `Value` is `null`, `Failed` is `true`, the reason is in `Diagnostics`
- C) an exception
- D) 5

<details>
<summary>Answer</summary>


**B.** Such cases are counted separately. → [Expert](expert.en.md)


</details>

## 12. 🔴 The judge chose the new answer. After a swap it chose the old one. What does it mean?

- A) the new one is better
- B) it chooses by the place, there is no conclusion
- C) the old one is better
- D) the judge is broken forever

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
