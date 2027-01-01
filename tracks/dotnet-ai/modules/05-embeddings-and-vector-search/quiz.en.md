---
title: "Quiz: 05 · Embeddings and vector search"
lang: en
track: dotnet-ai
kind: module
doc: quiz
slug: 05-embeddings-and-vector-search
part: 2
tags: [dotnet, llm, embeddings, vector-search, vector-database]
versions: ".NET 11; Microsoft.Extensions.AI 11.1; Microsoft.Extensions.VectorData 11.1; CommunityToolkit.VectorData.InMemory 1.0"
status: draft
updated: 2027-01-01
---

# Quiz: 05 · Embeddings and vector search

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is an embedding?

- A) a compressed text
- B) a vector expressing a meaning
- C) a model's response
- D) a database index

<details>
<summary>Answer</summary>


**B.** The exact text cannot be restored from it, but the meaning can be compared. → [Basics](basics.en.md)


</details>

## 2. 🟢 The cosine similarity of two texts is 0.98. What does it mean?

- A) 98% of the letters match
- B) the directions of the vectors are almost the same: the meaning is close
- C) a probability of 98%
- D) the vector is longer

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 A customer looks for order 1042. Which search is needed?

- A) a vector one
- B) an exact one by the number
- C) by closeness to the number
- D) the model will find it itself

<details>
<summary>Answer</summary>


**B.** A vector distinguishes numbers poorly. → [Basics](basics.en.md)


</details>

## 4. 🟢 A property with `[VectorStoreVector]` has the type `string`. Where will the vector come from?

- A) from the database
- B) the store will call the configured generator
- C) the developer will write it
- D) it is an error

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 A question has nothing to do with the shop. What will a search with `top: 3` return?

<details>
<summary>Answer</summary>


Three nearest records with a low score: there are always nearest ones. A threshold is needed. → [Basics](basics.en.md)


</details>

## 6. 🟡 How not to show the letters of another customer?

- A) with a threshold
- B) with a filter by the owner in the query
- C) with a request in the prompt
- D) with sorting

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why store the hash of a text?

- A) for security
- B) so as not to recalculate the vector of an unchanged text
- C) for sorting
- D) instead of a key

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 You have switched to a new embedding model. What to do?

- A) nothing
- B) recalculate all documents into a new collection
- C) recalculate only the new ones
- D) change the threshold

<details>
<summary>Answer</summary>


**B.** The maps of different models do not match. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why does the threshold 0.7 from someone's article not fit?

<details>
<summary>Answer</summary>


The scores of every model are distributed in their own way. A threshold is chosen on your own questions. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What does RRF add up?

- A) the scores of two searches
- B) the reciprocal places in two lists
- C) vectors
- D) texts

<details>
<summary>Answer</summary>


**B.** The scales of the scores differ, the places are comparable. → [Expert](expert.en.md)


</details>

## 11. 🔴 The vectors are not normalized, the function is the dot product. What does it threaten with?

- A) a type error
- B) long vectors win regardless of the direction
- C) nothing
- D) the search becomes exact

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 A search with HNSW did not find a document that a full scan finds. Is it a database bug?

- A) yes
- B) no, the index is approximate; the search depth is increased
- C) another generator is needed
- D) `IsIndexed` is missing

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
