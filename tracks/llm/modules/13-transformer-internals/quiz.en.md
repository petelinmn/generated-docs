---
title: "Quiz: transformer"
lang: en
track: llm
kind: module
doc: quiz
slug: 13-transformer-internals
part: 3
tags: [llm,transformer,attention,self-attention,positional-encoding,kv-cache,causal-mask]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy sizes"
status: draft
updated: 2026-12-03
---

# Quiz: transformer

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does the attention output come from?

- A) A random token
- B) A weighted sum of values
- C) The maximum over keys
- D) An unweighted average over tokens

<details><summary>Answer</summary>

**B.** Weights from the similarity of query and keys.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What do the attention weights sum to?

- A) The number of tokens
- B) Depends on length
- C) 1
- D) 0

<details><summary>Answer</summary>

**C.** Softmax produces them.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does the causal mask do?

- A) Deletes tokens
- B) Encrypts the vector
- C) Speeds up softmax
- D) Forbids looking at future tokens

<details><summary>Answer</summary>

**D.** The weight of positions after the current one is 0.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why is positional encoding needed?

- A) Attention alone does not distinguish order
- B) For compression
- C) For encryption
- D) It is not needed

<details><summary>Answer</summary>

**A.** Each position has its own vector.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What three vectors does a token have in attention?

- A) Weight, bias, step
- B) Query, key, value
- C) Input, output, error
- D) Word, letter, number

<details><summary>Answer</summary>

**B.** The query is compared to keys.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does the KV cache give in the example?

- A) Different results
- B) Nothing
- C) The same results with 3 computations instead of 6
- D) Less memory

<details><summary>Answer</summary>

**C.** The gain grows with length.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why multiple heads?

- A) To shrink the vocabulary
- B) To remove the mask
- C) For beauty
- D) To capture different relations in parallel

<details><summary>Answer</summary>

**D.** The heads' outputs are concatenated.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 The role of residual connections?

- A) Help train deep networks
- B) Speed up tokenization
- C) Compress the context
- D) Replace attention

<details><summary>Answer</summary>

**A.** The input is added to the block's output.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How does attention cost grow with length?

- A) Inversely proportionally
- B) Quadratically
- C) It does not grow
- D) Always logarithmically

<details><summary>Answer</summary>

**B.** The number of token pairs grows quadratically.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What does the KV cache store?

- A) The vocabulary
- B) The model weights
- C) Keys and values of processed tokens
- D) Users' answers

<details><summary>Answer</summary>

**C.** Memory grows with length.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 How does the mask allow training in one pass?

- A) The mask speeds up the network
- B) The mask deletes data
- C) It does not
- D) Each position predicts the next token without seeing the future

<details><summary>Answer</summary>

**D.** So training is parallel across positions.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Do attention weights explain the model's answer?

- A) No: they are only part of the computation
- B) Yes, fully
- C) Yes, for short texts
- D) Always

<details><summary>Answer</summary>

**A.** Other explanation methods are needed.
→ [Expert theory](expert.en.md)

</details>
