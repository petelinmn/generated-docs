---
title: "Exercises: 12 · Production"
lang: en
track: dotnet-ai
kind: module
doc: exercises
slug: 12-production
part: 3
tags: [dotnet, llm, cost, observability, rate-limiting, local-models]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# Exercises: 12 · Production

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers. The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## 1. A calculation before the launch

**Task:** an assistant will answer 5,000 questions a day, one per dialog. The system prompt is 1,500 tokens, the found articles 2,000, a question 60, an answer 200. Prices: 3 per million input, 15 per million output. How much for a month of 30 days? What is more profitable to cut?

<details>
<summary>Hint</summary>


Compute the input and the output of one question separately.


</details>

<details>
<summary>Solution</summary>

Input: 3,560 tokens × 3 / 1,000,000 = 0.01068. Output: 200 × 15 / 1,000,000 = 0.003. A question costs 0.01368, a day 68.4, a month 2,052.

The articles are more than half of the input: three suitable paragraphs instead of whole articles (500 tokens) give 0.00918 per question and 1,377 a month. First check the search quality on the example set.

</details>

## 2. Who spent it

**Task:** the bill for Tuesday is three times higher than usual, the number of dialogs is the same. Make an order of search.

<details>
<summary>Hint</summary>


Price = requests × tokens × the price of a token. Which of the three changed?


</details>

<details>
<summary>Solution</summary>

1. The price of a token: did the model change (`gen_ai.response.model`).
2. Requests per dialog: a loop of tools, retries after errors.
3. Input tokens per request: the history grew, the search returns more articles, a tool with a long description was added.
4. The share from the prompt cache: it fell after an edit of the start of the prompt.
5. A breakdown by features and customers: one customer or all.
6. Fix it, add an alert on tokens per hour.

</details>

## 3. A release plan

**Task:** the prompt `v8` gives 92% on the example set against 90% for `v7`. Describe the release.

<details>
<summary>Hint</summary>


Is the difference significant? What may go wrong for customers?


</details>

<details>
<summary>Solution</summary>

1. Two percent on a small set is noise: see which examples changed, in both directions.
2. Compare price and time: `v8` might have become longer.
3. 5% by the customer's hash, the version is in the trace.
4. Stop conditions beforehand: the share of negative marks, of cuts, of handovers to an employee.
5. In a few days 20%, then 100%.
6. `v7` stays in settings for going back; unsuccessful dialogs extend the example set.

</details>
