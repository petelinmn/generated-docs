---
title: "Convolutions and sequences: expert"
lang: en
track: machine-learning
kind: module
doc: expert
slug: 10-convolutions-and-sequences
part: 3
tags: [machine-learning, neural-networks, convolution, attention, transformer]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Convolutions and sequences: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Cost

Attention compares every pair: time and memory grow quadratically with length. Hence context limits and techniques: windows, sparse attention, FlashAttention, a key–value cache in generation.

## Equivariance

Convolution is equivariant to shifts: shift the input and the map shifts. Pooling gives approximate invariance. Rotation and scale are not covered.

## Why divide by √d

A dot product of vectors with independent components has variance of order `d`; without the division softmax saturates.

## Positions

Sinusoidal, learned, rotary (RoPE).

## Gotchas

- "Convolution" in libraries is really cross-correlation (the kernel is not flipped).
- Batch norm behaves differently with small batches.
- Attention weights are not importance for the answer.
- A token is not a word.

## Trade-offs

CNNs are cheaper and better with little data; transformers win on large volumes.

> ⚠️ Check: comparative statements about architectures rest on the literature and were not verified by running.

## Code review

Bad:

```python
scores = q @ k.transpose(-2, -1)
weights = scores.softmax(dim=-1) * causal_mask
```

Comments: no division by `√d`; a mask after softmax breaks the sum of 1.

Better:

```python
scores = q @ k.transpose(-2, -1) / q.shape[-1] ** 0.5
weights = scores.masked_fill(~causal_mask, float("-inf")).softmax(dim=-1)
```

## Code review checklist

- Axis order and shapes?
- Masks before softmax?
- The same normalization and size as the pretrained model's?

## Interview questions

**1. Why do convolutions save parameters?**

<details><summary>Answer</summary>

One filter for all positions.

</details>

**2. What is a receptive field?**

<details><summary>Answer</summary>

The input region influencing a value.

</details>

**3. Why pooling?**

<details><summary>Answer</summary>

To shrink the map and widen the view.

</details>

**4. What are Q, K, V?**

<details><summary>Answer</summary>

Query, key, value — projections of the input.

</details>

**5. Why divide by √d?**

<details><summary>Answer</summary>

So softmax does not saturate.

</details>

**6. Why positions?**

<details><summary>Answer</summary>

Attention does not tell order.

</details>

**7. What is a causal mask?**

<details><summary>Answer</summary>

A ban on looking into the future.

</details>

**8. How is LSTM better than a plain RNN?**

<details><summary>Answer</summary>

Gates help remember for long.

</details>

**9. What is a residual connection?**

<details><summary>Answer</summary>

A block's input is added to its output.

</details>

**10. The complexity of attention?**

<details><summary>Answer</summary>

Quadratic in length.

</details>

**11. Why many heads?**

<details><summary>Answer</summary>

Different kinds of links.

</details>

## Cheat sheet

- Pictures — convolutions; text — attention and positions; a ready model.

## Related materials

- [Neural networks](../09-neural-networks/overview.en.md)

## Sources

- [RoFormer: Rotary position embedding](https://arxiv.org/abs/2104.09864)
- [PyTorch: scaled_dot_product_attention](https://docs.pytorch.org/docs/stable/generated/torch.nn.functional.scaled_dot_product_attention.html)
