---
title: "Quiz: sentence-transformers"
lang: en
track: llm
kind: library
doc: quiz
slug: sentence-transformers
part: 1
tags: [embeddings, sentence-transformers, semantic-search, reranking]
versions: "sentence-transformers 6.3.0, torch 2.15.0, all-MiniLM-L6-v2"
status: draft
updated: 2026-12-07
---

# Quiz: sentence-transformers

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `encode` return for three strings?

- A) One vector
- B) An array of three equal-length vectors
- C) Three numbers
- D) Three strings

<details><summary>Answer</summary>

**B.** One vector per text.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does high cosine similarity mean?

- A) The texts have equal length
- B) The probability of a duplicate equals it
- C) Texts are close in meaning as the model sees it
- D) The texts are true

<details><summary>Answer</summary>

**C.** It is not a probability.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Can vectors of two different models be compared?

- A) Yes, always
- B) Yes if lengths match
- C) Only on a GPU
- D) No

<details><summary>Answer</summary>

**D.** Each model has its own space.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where are the embeddings computed?

- A) On your machine
- B) Always in the cloud
- C) In the browser
- D) In the database

<details><summary>Answer</summary>

**A.** The model is local.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Two long documents with different endings got one vector. Why?

- A) A cache hit
- B) The difference is beyond `max_seq_length`
- C) The model is broken
- D) A GPU is needed

<details><summary>Answer</summary>

**B.** Split into chunks.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 An off-topic query got a result. Is search broken?

- A) Yes, the index is corrupt
- B) No, the result is relevant
- C) No, a threshold or relevance check is needed
- D) Yes, a library bug

<details><summary>Answer</summary>

**C.** There is always a nearest one.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Search over Russian texts is poor with `all-MiniLM-L6-v2`. What to do?

- A) Raise `batch_size`
- B) Normalise vectors
- C) Raise `top_k` to 100
- D) Use a multilingual model and reindex

<details><summary>Answer</summary>

**D.** The training data is the issue.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why rerank after search?

- A) To order a few candidates more accurately
- B) To speed up indexing
- C) To shrink vectors
- D) To translate texts

<details><summary>Answer</summary>

**A.** A cross-encoder is too slow for the whole corpus.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The model was updated, the index kept. What happens?

- A) Vectors recompute themselves
- B) Similarities become meaningless
- C) Nothing
- D) Search gets faster

<details><summary>Answer</summary>

**B.** Reindex.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is `trust_remote_code=True` risky?

- A) Disables the GPU
- B) Needs a paid plan
- C) Code from the model repository is executed
- D) Worse quality

<details><summary>Answer</summary>

**C.** Review the code first.
→ [Expert theory](expert.en.md)

</details>
