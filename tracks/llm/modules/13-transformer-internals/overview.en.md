---
title: "The transformer from the inside"
lang: en
track: llm
kind: module
doc: overview
slug: 13-transformer-internals
part: 3
levels: [1, 2, 3, 4]
tags: [llm,transformer,attention,self-attention,positional-encoding,kv-cache,causal-mask]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy sizes"
status: draft
updated: 2026-12-04
---

# The transformer from the inside

🌐 [Русский](overview.ru.md) · **English**

> A transformer builds a representation of each token by letting it look at other tokens through attention; everything else is computation around that idea.

## In short

The **transformer** is the architecture of most modern LLMs. Tokens become vectors ([module 06](../06-embeddings/overview.en.md)), position information is added, then layers repeat two steps: **attention** (self-attention) mixes information among tokens, and a small neural network processes each token separately. In a language model attention is **causal**: a token sees only the previous ones.

## Key ideas

- **Attention** is a weighted sum of values, with weights from the similarity of a query and keys.
- **Scaling by `√d`** keeps softmax from saturating.
- **A causal mask** forbids looking ahead.
- **Positions** are added explicitly, otherwise token order is indistinguishable.
- **Many heads and layers** let different relations be learned.
- **The KV cache** removes repeated computation during generation.
- **Residual connections and normalization** make a deep network trainable.

## Minimal example

```python
import math

def softmax(xs):
    m = max(xs)
    es = [math.exp(x - m) for x in xs]
    s = sum(es)
    return [e / s for e in es]

def attention(q, keys, values):
    d = len(q)
    scores = [sum(a * b for a, b in zip(q, k)) / math.sqrt(d) for k in keys]
    weights = softmax(scores)
    out = [sum(w * v[i] for w, v in zip(weights, values)) for i in range(len(values[0]))]
    return weights, out

keys = [[1.0, 0.0], [0.0, 1.0], [1.0, 1.0]]
values = [[10.0, 0.0], [0.0, 10.0], [5.0, 5.0]]
w, out = attention([1.0, 0.0], keys, values)
print([round(x, 3) for x in w], round(sum(w), 6))
print([round(x, 3) for x in out])
```

```text
[0.401, 0.198, 0.401] 1.0
[6.017, 3.983]
```

The query `[1, 0]` matched the first and third keys more strongly than the second: the weights 0.401, 0.198, 0.401 sum to 1, and the output is a weighted mix of values. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| You want to understand cost and context limits | read it |
| You just call an API | [module 01](../01-how-llms-work/overview.en.md) is enough |
| You train or modify models | you need to know the structure |

- ❌ Do not confuse the toy computations here with real ones: real models use matrices, tensors and accelerators.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | attention, mask, positions |
| [2. Advanced theory](advanced.en.md) | KV cache, heads, the transformer block, cost |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm 13-transformer-internals level 5` |
| 6. Tests | not created yet — `/learn llm 13-transformer-internals level 6` |

## Related materials

- Before: [01 · How LLMs work](../01-how-llms-work/overview.en.md), [06 · Embeddings](../06-embeddings/overview.en.md), [12 · Context engineering](../12-context-engineering/overview.en.md)
- In Python: [Types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- [Hugging Face Transformers](../../libraries/hf-transformers/overview.en.md)
