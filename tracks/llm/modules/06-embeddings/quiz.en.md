---
title: "Quiz: embeddings"
lang: en
track: llm
kind: module
doc: quiz
slug: 06-embeddings
part: 1
tags: [llm,embeddings,vector-search,cosine-similarity,chunking,semantic-search]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy vectors"
status: draft
updated: 2026-12-03
---

# Quiz: embeddings

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does an embedding model return?

- A) A list of tokens
- B) A fixed-length vector of numbers
- C) An answer to a question
- D) A translation of the text

<details><summary>Answer</summary>

**B.** It only encodes.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does cosine similarity 1.0 mean?

- A) The vectors are opposite
- B) The vectors are zero
- C) The vectors point the same way
- D) The vectors are perpendicular

<details><summary>Answer</summary>

**C.** `[1,2,3]` and `[2,4,6]` give 1.0.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What to encode the query with?

- A) Any other model
- B) Not to encode
- C) A generative model without embeddings
- D) The same model as the documents

<details><summary>Answer</summary>

**D.** Spaces of different models are incompatible.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why cut a document into chunks?

- A) So the size suits the model and meaning
- B) To delete text
- C) To encrypt
- D) To speed up the network

<details><summary>Answer</summary>

**A.** Overlap preserves the borders.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What must be done to documents in advance?

- A) Nothing
- B) Encode and store the vectors
- C) Convert to JSON
- D) Compress to an archive

<details><summary>Answer</summary>

**B.** Otherwise search is slow.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What is ANN?

- A) A vector format
- B) A quality metric
- C) Approximate nearest neighbor search
- D) A model type

<details><summary>Answer</summary>

**C.** Faster than a full scan at the cost of some accuracy.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 When does hybrid search help?

- A) When there are no documents
- B) When only a vector is needed
- C) Never
- D) When both exact terms and meaning matter

<details><summary>Answer</summary>

**D.** Results are combined, for example by rank fusion.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How to evaluate search quality?

- A) With a query set with known correct documents
- B) By eye
- C) By answer length
- D) By number of chunks

<details><summary>Answer</summary>

**A.** Metrics are top-k hit and rank.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What to do when the embedding model changes?

- A) Raise the temperature
- B) Reindex the documents
- C) Nothing
- D) Mix the vectors

<details><summary>Answer</summary>

**B.** Old vectors are incompatible.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why are access-rights filters needed?

- A) For compression
- B) They are not needed
- C) Otherwise search shows other people's documents
- D) For speed

<details><summary>Answer</summary>

**C.** Rights are checked during search.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why do the orderings by cosine and Euclidean distance coincide for normalized vectors?

- A) It is a coincidence
- B) Because the vectors are zero
- C) They do not coincide
- D) Distance is expressed through cosine when lengths are 1

<details><summary>Answer</summary>

**D.** For unit vectors d² = 2 − 2cos.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Does a close document guarantee a correct answer?

- A) No: it is only a candidate
- B) Yes
- C) Yes, with cosine above 0.5
- D) Yes, for short texts

<details><summary>Answer</summary>

**A.** The content must be read and checked.
→ [Expert theory](expert.en.md)

</details>
