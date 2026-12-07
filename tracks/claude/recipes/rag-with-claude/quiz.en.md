---
title: "Quiz: RAG with Claude"
lang: en
track: claude
kind: recipe
doc: quiz
slug: rag-with-claude
part: 3
tags: [claude-api, rag, retrieval, citations, prompt-caching]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Quiz: RAG with Claude

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does retrieval do?

- A) Stores history
- B) Selects relevant passages
- C) Fine-tunes the model
- D) Compresses the answer

<details><summary>Answer</summary>

**B.** RAG does not change model weights.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The needed passage is not in the request. The model:

- A) Recalls your document from training
- B) Always asks to search again
- C) Cannot answer from the documents
- D) Finds it in your database

<details><summary>Answer</summary>

**C.** Without a search tool it sees only the request.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why ask to answer only from the documents?

- A) To cut latency
- B) To enlarge the window
- C) To enable caching
- D) To reduce invention

<details><summary>Answer</summary>

**D.** And allow "I don't know".
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What do citations give?

- A) Links parts of the answer to document locations
- B) A guarantee the document is true
- C) Document search
- D) Access control

<details><summary>Answer</summary>

**A.** The source may still be wrong.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Semantic search misses the article code `X-4411`. What to add?

- A) Streaming
- B) Lexical search
- C) Temperature
- D) A longer system prompt

<details><summary>Answer</summary>

**B.** Codes are better matched lexically.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Where does the cached document go in the request?

- A) In `metadata`
- B) Anywhere
- C) Before the changing question
- D) After the question

<details><summary>Answer</summary>

**C.** The prefix is cached.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does a reranker do?

- A) Indexes documents
- B) Generates the answer
- C) Checks rights
- D) Reorders retrieved candidates

<details><summary>Answer</summary>

**D.** Costlier than first-stage search but more precise.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 A user lost access to a document. What is mandatory?

- A) Filter it out at retrieval at once
- B) Ask the model to forget
- C) Wait a week for reindexing
- D) Nothing

<details><summary>Answer</summary>

**A.** Code checks rights on every request.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 recall@5 is 98% but answers are poor. Where to look?

- A) In the search tokenizer
- B) In request building and generation
- C) Only in the index
- D) In permissions

<details><summary>Answer</summary>

**B.** Retrieval works; the problem is downstream.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How does agentic search differ from fixed RAG?

- A) It is always cheaper
- B) Citations are impossible
- C) The model chooses and refines queries itself
- D) No index is needed

<details><summary>Answer</summary>

**C.** Search becomes a tool.
→ [Expert theory](expert.en.md)

</details>
