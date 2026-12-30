---
title: "Convolutions and sequences: basics"
lang: en
track: machine-learning
kind: module
doc: basics
slug: 10-convolutions-and-sequences
part: 3
tags: [machine-learning, neural-networks, convolution, attention, transformer]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Convolutions and sequences: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 09](../09-neural-networks/overview.en.md), [module 02](../02-math-minimum/overview.en.md) · **Time:** ~3 h

## What this module is about

A photo of a tea package is hundreds of thousands of numbers. An ordinary layer would learn "an edge in the left corner" and "an edge in the right one" separately. In the review "did not like it, not bitter at all" the meaning depends on word order and links. Both cases need architectures that know about the structure of the input.

By the end you can explain what convolution and attention do and compute them on a small example.

## The model

A convolution is a magnifying glass moved over a page: it looks for the same pattern everywhere. Attention is a discussion: every word looks at all the others and decides whose opinion matters to it.

```mermaid
flowchart LR
  P["picture"] --> C["convolution: same filter everywhere"] --> F["feature map"]
  W["words"] --> A["attention: weigh other words"] --> V["context-aware vectors"]
```

## Key concepts

**Convolution**: at every position of a small window multiply the pixels by the numbers of a filter and add.

**A filter** (kernel) is those numbers. In a network they are not set but learned.

**A feature map** is the result: where in the picture the pattern is found.

**Pooling** shrinks a map, for example the maximum over 2×2 squares.

**A word vector** (embedding) is a set of numbers representing a word; words close in meaning get close vectors.

**Attention**: the new vector of an element is a weighted sum of the vectors of all elements; weights depend on their similarity.

**A transformer** is an architecture of attention blocks and ordinary layers; language models are built on it.

## A convolution by hand

```python
import numpy as np

# A vertical edge detector: one small filter slides over the picture
image = np.zeros((5, 6))
image[:, 3:] = 1
kernel = np.array([[-1, 0, 1], [-1, 0, 1], [-1, 0, 1]])

out = np.array([[np.sum(image[i:i + 3, j:j + 3] * kernel) for j in range(4)] for i in range(3)])
print(image.astype(int))
print(out.astype(int))
print("filter weights:", kernel.size, "| dense layer for the same shapes:", image.size * out.size)
```

```text
[[0 0 0 1 1 1]
 [0 0 0 1 1 1]
 [0 0 0 1 1 1]
 [0 0 0 1 1 1]
 [0 0 0 1 1 1]]
[[0 3 3 0]
 [0 3 3 0]
 [0 3 3 0]]
filter weights: 9 | dense layer for the same shapes: 360
```

Reading it:

- The picture is dark on the left and light on the right.
- The filter "right minus left" gives 3 where the boundary runs and 0 on flat areas.
- The filter is 9 numbers and the same at every position. An ordinary layer of the same sizes needs 360 weights and would not carry the skill to another place.

## Attention by hand

The vectors of three words are set by hand: `green` and `tea` are similar.

```python
import numpy as np

# Self-attention over three words with hand-made vectors
words = ["green", "tea", "arrived"]
E = np.array([[1.0, 0.0, 0.0], [0.9, 0.8, 0.0], [0.0, 0.2, 1.0]])

scores = E @ E.T / np.sqrt(E.shape[1])
weights = np.exp(scores) / np.exp(scores).sum(axis=1, keepdims=True)
output = weights @ E

for word, row in zip(words, weights):
    print(f"{word:8} attends to", {w: round(float(v), 2) for w, v in zip(words, row)})
print("new vector of 'tea':", np.round(output[1], 2))

# Order is invisible without positions
order = [2, 0, 1]
P = E[order]
s = P @ P.T / np.sqrt(3)
w = np.exp(s) / np.exp(s).sum(axis=1, keepdims=True)
print("shuffled input gives shuffled output:", np.allclose(w @ P, output[order]))
```

```text
green    attends to {'green': 0.4, 'tea': 0.38, 'arrived': 0.22}
tea      attends to {'green': 0.33, 'tea': 0.45, 'arrived': 0.22}
arrived  attends to {'green': 0.26, 'tea': 0.28, 'arrived': 0.47}
new vector of 'tea': [0.74 0.41 0.22]
shuffled input gives shuffled output: True
```

Reading it:

- In every row the weights sum to 1 — this is softmax.
- `tea` looks at itself (0.45) and at `green` (0.33) more than at `arrived`.
- The new vector of `tea` contains an admixture of neighbours: now it is "green tea", not tea in general.
- Reordering the words at the input reorders the output and nothing else: attention by itself does not know order. So information about position is added to the vectors.

Real models compare not the vectors themselves but their transforms — queries, keys and values (Q, K, V) with learned matrices.

## When to use what

| Data | Architecture |
|---|---|
| pictures | convolutional networks, vision transformers |
| text | transformers |
| sound | convolutions and transformers |
| short event series | simple features and [boosting](../06-trees-and-ensembles/overview.en.md) |

In practice a ready model is taken and fine-tuned or used as is.

## Try it yourself

<details>
<summary>Transpose the filter (<code>kernel.T</code>).</summary>

It looks for horizontal boundaries; on this picture all values become zero.

</details>

<details>
<summary>Remove the division by the root of the dimension.</summary>

Attention weights become sharper; at large dimensions without the division softmax saturates and training becomes harder.

</details>

<details>
<summary>Make the vectors of the three words identical.</summary>

All weights become 1/3.

</details>

## Beginner mistakes

- ❌ Training a convolutional network from scratch on a hundred pictures.
- ❌ Forgetting positions in text.
- ❌ Reading attention weights as an explanation of the decision.
- ❌ Feeding pictures in a format and scale other than in the model's training.

## Summary

- Convolution uses neighbourhood and shared weights.
- Attention accounts for links between any elements.
- Order is added separately.
- Usually a ready model is fine-tuned.

**Next:** what to recommend to a buyer and how many orders to expect tomorrow — [module 11](../11-recommendations-and-time-series/overview.en.md). The transformer block is in [advanced theory](advanced.en.md).

## Related materials

- [LLM](../../../llm/overview.en.md)

## Sources

- [PyTorch: Conv2d](https://docs.pytorch.org/docs/stable/generated/torch.nn.Conv2d.html)
- [Attention Is All You Need](https://arxiv.org/abs/1706.03762)
- [PyTorch: MultiheadAttention](https://docs.pytorch.org/docs/stable/generated/torch.nn.MultiheadAttention.html)
