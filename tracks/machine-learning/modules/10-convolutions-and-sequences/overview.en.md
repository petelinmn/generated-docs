---
title: "Convolutions and sequences"
lang: en
track: machine-learning
kind: module
doc: overview
slug: 10-convolutions-and-sequences
part: 3
levels: [1, 2, 3, 4]
tags: [machine-learning, neural-networks, convolution, attention, transformer]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Convolutions and sequences

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An ordinary layer connects every input to every output and knows nothing about neighbourhood and order. Convolutions use the neighbourhood of pixels, and attention lets every element of a sequence take the others into account.

## Key ideas

- A convolution is one small filter sliding over the whole picture.
- Shared weights mean many times fewer parameters.
- Attention mixes representations by similarity.
- Without positions attention does not tell order.

## Minimal example

```python
weights = softmax(Q @ K.T / np.sqrt(d))
output = weights @ V
```

## When you need it

- ✅ Pictures, sound, text, event series.
- ❌ Ordinary tables.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | convolution, shared weights, attention, positions |
| [2. Advanced](advanced.en.md) | CNN architectures, recurrent networks, the transformer block |
| [3. Expert](expert.en.md) | cost of attention, masks, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn machine-learning 10-convolutions-and-sequences level 5` |
| 6. Tests | not generated yet — `/learn machine-learning 10-convolutions-and-sequences level 6` |

## Related materials

- Before: [09 · Neural networks](../09-neural-networks/overview.en.md)
- Next: [11 · Recommendations and time series](../11-recommendations-and-time-series/overview.en.md)
- [LLM](../../../llm/overview.en.md)
