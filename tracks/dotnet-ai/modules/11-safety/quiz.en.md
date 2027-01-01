---
title: "Quiz: 11 · Safety"
lang: en
track: dotnet-ai
kind: module
doc: quiz
slug: 11-safety
part: 3
tags: [dotnet, llm, prompt-injection, security, personal-data]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# Quiz: 11 · Safety

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Who attacks in an indirect injection?

- A) the one who asks the question
- B) the author of a text the model reads
- C) the provider of the model
- D) the administrator

<details>
<summary>Answer</summary>


**B.** The customer may suspect nothing. → [Basics](basics.en.md)


</details>

## 2. 🟢 From where does a tool learn the customer's number?

- A) from the arguments of the model
- B) from the question
- C) from the session of the program
- D) from the system prompt

<details>
<summary>Answer</summary>


**C.** Anyone can write the rest. → [Basics](basics.en.md)


</details>

## 3. 🟢 The prompt says "never return more than 50". Is that enough?

<details>
<summary>Answer</summary>


No: a model can be talked into it. The code of the tool checks the limit. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why are pictures removed from an answer?

- A) they are big
- B) they load by themselves and may carry data away in the address
- C) the model draws badly
- D) for speed

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 A question about brewing tea. Is the refund tool needed in the request?

<details>
<summary>Answer</summary>


No. What is absent from the request cannot be abused. → [Basics](basics.en.md)


</details>

## 6. 🟡 Which three abilities together give a leak?

- A) a cache, a log, retries
- B) personal data, untrusted text, sending outside
- C) streaming, tools, a schema
- D) search, evaluation, a judge

<details>
<summary>Answer</summary>


**B.** Removing one is enough. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Where is the masking layer placed relative to the cache?

- A) inside, closer to the model
- B) outside
- C) it does not matter
- D) instead of the cache

<details>
<summary>Answer</summary>


**B.** Then only marks get into the cache and the log. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 The judge returned an unclear answer. What to do with the question?

<details>
<summary>Answer</summary>


Refuse: when a check fails, the safe outcome is a ban. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why read untrusted text with a separate model without tools?

<details>
<summary>Answer</summary>


It returns only data by a schema, and a command from the text does not reach the model with tools. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A RAG search finds documents for employees, and the prompt forbids showing them. What is wrong?

<details>
<summary>Answer</summary>


The document is already in the context and can be lured out. The filter by permissions is placed in the query to the store. → [Expert](expert.en.md)


</details>

## 11. 🔴 Which security tests are the most reliable?

- A) questions to the model
- B) calling tools with dangerous arguments without a model
- C) reading the prompt
- D) a survey of customers

<details>
<summary>Answer</summary>


**B.** They are deterministic and check the real border. → [Expert](expert.en.md)


</details>

## 12. 🔴 Someone else's MCP server was updated, and the assistant began to behave strangely. Why is it possible?

<details>
<summary>Answer</summary>


The descriptions of its tools get into the context and act as a prompt. Versions are pinned, changes are reviewed. → [Expert](expert.en.md)


</details>
