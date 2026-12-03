---
title: "Transformer: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 13-transformer-internals
part: 3
tags: [llm,transformer,attention,self-attention,positional-encoding,kv-cache,causal-mask]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy sizes"
status: draft
updated: 2026-12-03
---

# Transformer: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## The KV cache

When generating a new token its query looks at the keys and values of all previous ones. They need not be computed again: they are saved. A check on a toy example:

```python
import math

def attend(q, keys, values):
    scores = [sum(a * b for a, b in zip(q, k)) / math.sqrt(len(q)) for k in keys]
    m = max(scores)
    es = [math.exp(s - m) for s in scores]
    t = sum(es)
    w = [e / t for e in es]
    return [sum(wi * v[i] for wi, v in zip(w, values)) for i in range(len(values[0]))]

# toy "projections": identity, so key = value = query = token vector
tokens = [[1.0, 0.0], [0.0, 1.0], [1.0, 1.0]]

# without cache: recompute keys/values for the whole prefix at every step
full = [attend(tokens[t], tokens[:t + 1], tokens[:t + 1]) for t in range(len(tokens))]

# with cache: append each new key/value once
kc, vc, cached, projections = [], [], [], 0
for t in tokens:
    kc.append(t); vc.append(t); projections += 1
    cached.append(attend(t, kc, vc))

print("same outputs:", all(all(abs(a - b) < 1e-12 for a, b in zip(x, y)) for x, y in zip(full, cached)))
print("projections without cache:", sum(range(1, len(tokens) + 1)), "with cache:", projections)
```

```text
same outputs: True
projections without cache: 6 with cache: 3
```

The results matched, while the number of key and value computations for three tokens fell from 6 to 3. On long sequences the gain grows, but the cache takes memory proportional to the length ([module 11](../11-local-models/advanced.en.md#the-kv-cache)).

## Multiple heads

Attention is computed in parallel in several "heads" with different projections; each may capture its own relation (agreement of words, references to earlier text, proximity). The heads' outputs are concatenated and projected.

## The transformer block

| Part | Role |
|---|---|
| Attention | mixes information among tokens |
| Residual connection | adds the input to the output: the gradient passes deeper |
| Normalization | stabilizes the scale |
| A feed-forward network | processes each token independently |

A model is a stack of such blocks, then a layer producing logits over the vocabulary ([module 01](../01-how-llms-work/expert.en.md#reference)).

## Cost

The number of token pairs in the attention computation grows quadratically with context length, so long contexts are expensive in time and memory; optimizations exist, but the order of cost growth is important to remember ([context engineering](../12-context-engineering/overview.en.md)).

## Best practices

- Understand that a long context is expensive not only in tokens but in computation.
- Do not take attention weights for an explanation.
- In practice use ready implementations rather than writing your own.

## Common mistakes

- ❌ Thinking the cache reduces memory → ✅ it saves computation, memory grows.
- ❌ Expecting token order to be accounted for "by itself" → ✅ encode positions explicitly.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Attention Is All You Need (Vaswani et al., 2017)](https://arxiv.org/abs/1706.03762)
- [The Illustrated Transformer — Jay Alammar](https://jalammar.github.io/illustrated-transformer/)
