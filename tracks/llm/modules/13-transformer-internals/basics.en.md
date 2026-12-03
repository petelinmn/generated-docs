---
title: "Transformer: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 13-transformer-internals
part: 3
tags: [llm,transformer,attention,self-attention,positional-encoding,kv-cache,causal-mask]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy sizes"
status: draft
updated: 2026-12-03
---

# Transformer: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-how-llms-work/expert.en.md#reference). All examples are toy ones, in pure Python 3.15 with vectors of two to four numbers; real models compute the same with matrices. Training was not run here.

## Attention

Each token has three vectors: a **query**, a **key** and a **value**. The similarity of a query to the keys (a dot product divided by `√d`) gives weights through softmax; the output is a weighted sum of values:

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

The weights are non-negative and sum to 1. The division by `√d` is needed so that at high dimension the products do not grow and softmax does not turn into "nearly a pick of one".

## The causal mask

In a generating model a token must not see the future. Before softmax the future positions get `−∞` and their weight becomes 0:

```python
import math

def causal_weights(scores_row, position):
    # a token may attend only to positions <= its own; later ones get -inf before softmax
    masked = [s if j <= position else float("-inf") for j, s in enumerate(scores_row)]
    m = max(masked)
    es = [math.exp(x - m) for x in masked]
    total = sum(es)
    return [e / total for e in es]

row = [1.0, 2.0, 3.0, 4.0]
for pos in (0, 1, 3):
    print(pos, [round(x, 3) for x in causal_weights(row, pos)])
```

```text
0 [1.0, 0.0, 0.0, 0.0]
1 [0.269, 0.731, 0.0, 0.0]
3 [0.032, 0.087, 0.237, 0.644]
```

For position 0 all the weight is on itself, for position 1 only on positions 0 and 1. That is why training on a whole text at once gives a next-token prediction for every position.

## Positions

Attention alone does not know order: permuting tokens would give the same mix. So position information is added to the vectors. The classic variant is sinusoidal encoding:

```python
import math

def sinusoidal(position, dim):
    out = []
    for i in range(0, dim, 2):
        angle = position / (10000 ** (i / dim))
        out += [math.sin(angle), math.cos(angle)]
    return out[:dim]

for pos in (0, 1, 2):
    print(pos, [round(x, 3) for x in sinusoidal(pos, 4)])
print("same position, same vector:", sinusoidal(5, 4) == sinusoidal(5, 4))
```

```text
0 [0.0, 1.0, 0.0, 1.0]
1 [0.841, 0.54, 0.01, 1.0]
2 [0.909, -0.416, 0.02, 1.0]
same position, same vector: True
```

Each position has its own vector. Modern models often use other schemes (for example rotary ones), but the task is the same.

## Common beginner mistakes

- ❌ Thinking a token "sees" the whole text → ✅ in an LLM only the previous tokens.
- ❌ Forgetting positions → ✅ order must be encoded.
- ❌ Treating attention weights as an explanation of the model's decision → ✅ they are only part of the computation.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [12 · Context engineering](../12-context-engineering/overview.en.md)

## Sources

- [Attention Is All You Need (Vaswani et al., 2017)](https://arxiv.org/abs/1706.03762)
- [The Illustrated Transformer — Jay Alammar](https://jalammar.github.io/illustrated-transformer/)
