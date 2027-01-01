---
title: "Quiz: 06 · Answers from your own data (RAG)"
lang: en
track: dotnet-ai
kind: module
doc: quiz
slug: 06-rag
part: 2
tags: [dotnet, llm, rag, vector-search, chunking, citations]
versions: ".NET 11; Microsoft.Extensions.AI 11.1; CommunityToolkit.VectorData.InMemory 1.0; Microsoft.ML.Tokenizers 3.0"
status: draft
updated: 2027-01-01
---

# Quiz: 06 · Answers from your own data (RAG)

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 In which order does RAG work?

- A) model → search → answer
- B) search → pieces into the request → model
- C) training → question
- D) question → database → answer without a model

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Why divide a document into pieces?

- A) C# demands it
- B) the vector of a whole document averages the meaning, and the request gets more expensive
- C) to hide a part
- D) for sorting

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why repeat the heading in every piece?

- A) for beauty
- B) a piece is clear without its neighbors
- C) to increase the size
- D) the store requires it

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 The answer is wrong. What to check first?

- A) the temperature
- B) which pieces were found
- C) the version of .NET
- D) the length of the answer

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 The help takes five pages. Is RAG needed?

<details>
<summary>Answer</summary>


No: it can be passed entirely, and there will be no search errors. → [Basics](basics.en.md)


</details>

## 6. 🟡 The search returned an empty list. What to do?

- A) ask the model without sources
- B) answer "I do not know" without calling the model and record the question
- C) lower the threshold to zero
- D) repeat the search

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How to check that a quotation is not invented?

- A) ask the model once more
- B) find the quotation in the text of the piece by code
- C) look at the search score
- D) there is no way

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A customer clarifies: "And for Riga?" What to send to the search?

- A) these words
- B) the question rewritten with the dialog in mind
- C) the whole history
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 When is it better to make the search a tool?

<details>
<summary>Answer</summary>


When a question is compound, refining searches are needed or the search is not always needed. The price is extra calls of the model. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 recall@5 = 0.6. What is the ceiling of right answers from the sources?

- A) 100%
- B) 60%
- C) 40%
- D) it depends on the model

<details>
<summary>Answer</summary>


**B.** In the other cases the model does not have the needed text. → [Expert](expert.en.md)


</details>

## 11. 🔴 The needed piece is steadily in the 15th place, the model gets 5. What will help?

- A) a higher temperature
- B) reranking the candidates
- C) fewer pieces
- D) another role

<details>
<summary>Answer</summary>


**B.** More candidates are taken, and the best are passed on. → [Expert](expert.en.md)


</details>

## 12. 🔴 The size of a piece is set in characters. What is the risk?

- A) no risk
- B) Russian text and article numbers have more tokens per character, and the limit will be exceeded
- C) the vector will not be built
- D) the search becomes exact

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
