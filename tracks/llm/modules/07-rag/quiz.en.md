---
title: "Quiz: RAG"
lang: en
track: llm
kind: module
doc: quiz
slug: 07-rag
part: 2
tags: [llm,rag,retrieval,chunking,reranking,citations,evals]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy lexical retrieval"
status: draft
updated: 2026-12-03
---

# Quiz: RAG

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does RAG do?

- A) Raises the temperature
- B) Inserts retrieved fragments into the prompt
- C) Fine-tunes the model
- D) Replaces the tokenizer

<details><summary>Answer</summary>

**B.** The model answers from the sources.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why do sources have identifiers?

- A) To encrypt
- B) They are not needed
- C) To cite and verify the answer
- D) To compress the text

<details><summary>Answer</summary>

**C.** The example cites `[d1]`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What to do if retrieval found nothing?

- A) Invent an answer
- B) Insert the whole corpus
- C) Raise the temperature
- D) Refuse or answer "I do not know"

<details><summary>Answer</summary>

**D.** The example returned `[]`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is indexed in advance?

- A) Chunks and their vectors
- B) Only questions
- C) API keys
- D) Model answers

<details><summary>Answer</summary>

**A.** The query is encoded by the same model.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why is lexical search limited?

- A) It does not work with text
- B) It does not understand meaning, only word matches
- C) It is too precise
- D) It requires a GPU

<details><summary>Answer</summary>

**B.** `d2` got into the top 2 because of `days`.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What is reranking?

- A) Changing the language
- B) Deleting chunks
- C) Reordering candidates with a precise model
- D) Compressing a vector

<details><summary>Answer</summary>

**C.** More expensive per query, but more precise.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does recall@k show?

- A) Answer speed
- B) Prompt length
- C) Number of tokens
- D) The share of questions with the correct document in the top-k

<details><summary>Answer</summary>

**D.** In the example 0.67 at k=1 and 1.0 at k=2.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 With low recall, what to change first?

- A) Chunks, embeddings, search
- B) Only the generation prompt
- C) The temperature
- D) The API key

<details><summary>Answer</summary>

**A.** Generation cannot fix a missing needed chunk.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How to protect restricted documents?

- A) Encrypt questions
- B) Filter by rights during retrieval
- C) Hide in the prompt
- D) Do nothing

<details><summary>Answer</summary>

**B.** Otherwise search will reveal other people's data.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why is too large a `k` harmful?

- A) Breaks JSON
- B) Changes the key
- C) Dilutes the context and costs tokens
- D) It is not

<details><summary>Answer</summary>

**C.** `k` is tuned by the metric.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Does a found source guarantee a correct answer?

- A) Yes
- B) Yes, with citations
- C) Yes, at k=1
- D) No: the model may ignore it

<details><summary>Answer</summary>

**D.** Rules, citations and checking are needed.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 When is fine-tuning better than RAG?

- A) For style and skills, not facts
- B) For fresh facts
- C) Always
- D) Never

<details><summary>Answer</summary>

**A.** RAG is more convenient for updatable data.
→ [Expert theory](expert.en.md)

</details>
