---
title: "Transformer: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 13-transformer-internals
part: 3
tags: [llm,transformer,attention,self-attention,positional-encoding,kv-cache,causal-mask]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy sizes"
status: draft
updated: 2026-12-03
---

# Transformer: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Architectural details (number of layers, type of normalization, positional scheme) differ among models: consult their descriptions.

## Reference

| Component | What it does | Note |
|---|---|---|
| Tokenizer | text → identifiers | fixed after training ([module 01](../01-how-llms-work/expert.en.md#internals)) |
| Token embeddings | identifier → vector | trained together with the model |
| Positional information | order | sinusoidal, learned, rotary |
| Attention | mixing among tokens | a causal mask in LLMs |
| Heads | parallel projections | different relations |
| Feed-forward layer | token processing | a significant share of parameters |
| Residual connections and normalization | training stability | in every block |
| Output layer | logits over the vocabulary | then softmax and sampling |

## Internals

- In training the computation for all positions runs in parallel, but in generation tokens go sequentially: each depends on the previous ([module 01](../01-how-llms-work/expert.en.md#internals)).
- The attention mechanism is quadratic in sequence length; the cache turns generating a new token into an operation linear in the prefix length.
- The model is trained by predicting the next token at every position: the causal mask makes this possible in one pass.

## Gotchas

### 1. The cache and memory

Verified: the cache cut the number of key and value computations from 6 to 3, but stores them for all tokens.

### 2. The mask is needed in training too

Without the mask a token would "peek" at the answer: verified that the weight of future positions is 0.

### 3. Attention weights are not an explanation

A high weight does not mean that exactly this link determined the answer.

### 4. A toy is not a model

These examples show the mechanism; the quality of real models is determined by scale and data.

## Trade-offs and alternatives

- **More heads or a wider layer:** variety of links against computation.
- **A long context or retrieval:** simplicity against quadratic cost ([RAG](../07-rag/overview.en.md)).
- **Other architectures:** approaches with cost linear in length exist; their maturity and quality must be evaluated separately.

## Interview questions

<details><summary>1. What is attention?</summary>

A weighted sum of values, with weights derived from the similarity of a query and keys.

→ [Basics](basics.en.md#attention)

</details>

<details><summary>2. Why divide by √d?</summary>

So the products do not grow with dimension and softmax does not saturate.

→ [Basics](basics.en.md#attention)

</details>

<details><summary>3. What does the causal mask do?</summary>

It forbids a token from looking at future positions: their weight becomes 0.

→ [Basics](basics.en.md#the-causal-mask)

</details>

<details><summary>4. Why positional encoding?</summary>

Attention alone does not distinguish token order.

→ [Basics](basics.en.md#positions)

</details>

<details><summary>5. What is the KV cache?</summary>

Saved keys and values of already processed tokens: in the example 3 computations instead of 6.

→ [Advanced theory](advanced.en.md#the-kv-cache)

</details>

<details><summary>6. What do multiple heads give?</summary>

Parallel independent projections capturing different relations.

→ [Advanced theory](advanced.en.md#multiple-heads)

</details>

<details><summary>7. What does a transformer block consist of?</summary>

Attention, residual connections, normalization, a feed-forward network.

→ [Advanced theory](advanced.en.md#the-transformer-block)

</details>

<details><summary>8. Why is a long context expensive?</summary>

The number of token pairs in attention grows quadratically, plus KV cache memory.

→ [Advanced theory](advanced.en.md#cost)

</details>

<details><summary>9. Gotcha: does the KV cache reduce memory?</summary>

No: it saves computation, memory grows with length.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. Do attention weights explain the model's decision?</summary>

No, they are only part of the computation; explanation needs other methods.

→ [Expert theory](expert.en.md#gotchas)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Next: [14 · Fine-tuning](../14-fine-tuning/overview.en.md)

## Sources

- [Attention Is All You Need (Vaswani et al., 2017)](https://arxiv.org/abs/1706.03762)
- [The Illustrated Transformer — Jay Alammar](https://jalammar.github.io/illustrated-transformer/)
