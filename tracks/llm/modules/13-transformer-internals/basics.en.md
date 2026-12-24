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
updated: 2026-12-24
---

# Transformer: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-how-llms-work/expert.en.md#reference). All examples are toy ones, in pure Python 3.15 with vectors of two to four numbers; real models compute the same with matrices. Training was not run here.

## What this module is about

In [module 01](../01-how-llms-work/basics.en.md) a model was a black box that outputs the next token from tokens. Here the box is opened: how each token "looks" at the others (attention), why it does not see the future (the causal mask), how a model learns word order (positions) and why a KV cache is stored. All computations are shown on four tokens and vectors of four numbers — in a real model matrices do the same but the principle is the same. The running example is the phrase "the order is late" from the shop help desk. It builds on [module 01](../01-how-llms-work/basics.en.md) (tokens, context, generation one token at a time) and [module 12](../12-context-engineering/basics.en.md) (context length determines memory); the dot product and lists are from the [Python track](../../../python/modules/08-comprehensions-and-functional/basics.en.md).

By the end of the module the reader can:

- explain attention through a query, a key and a value;
- read an attention weight matrix and explain the zeros in it;
- name why positions and division by the square root of the dimension are needed;
- explain how a KV cache speeds up generation and why it takes memory;
- tell an attention weight from an explanation of a model decision.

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

## An analogy: a meeting where everyone listens to the previous speakers

A token is a participant of a meeting. It forms a query ("what do I need to find out?") and every other participant puts out a key ("how I can help") and a value ("what I will say"). The participant compares its query with the keys, chooses whom to listen to more strongly and composes the summary as a mix of values with these weights. The rule of generation: one can listen only to those who have already spoken — future speeches cannot be heard. And the order of speeches must be written down separately: otherwise from the mix it is impossible to tell who spoke after whom.

```mermaid
flowchart LR
    X[token vectors + positions] --> Q[query]
    X --> K[keys]
    X --> V[values]
    Q --> S["scores = q·k / sqrt(d)"]
    K --> S
    S --> M[causal mask: future = -inf]
    M --> W[softmax: weights, sum 1]
    W --> O[weighted sum of values]
    V --> O
```

## A scenario: four tokens "the order is late"

The script builds one attention "head" without learned projections: the query, key and value equal the token vector (in a real model these are three different linear transformations). The word vectors are set by hand. Four experiments: the weight matrix with and without a mask; a check that without positions the order is invisible; the effect of dividing by `√d`; a cache of keys and values. The script `attn.py` uses only the standard library (Python 3.13):

```python
import math
import random

def softmax(xs):
    m = max(xs)
    es = [math.exp(x - m) for x in xs]
    s = sum(es)
    return [e / s for e in es]

def dot(a, b):
    return sum(x * y for x, y in zip(a, b))

def attention(xs, causal=True):
    """One head, no learned projections: query = key = value = the token vector."""
    d = len(xs[0])
    rows, outs = [], []
    for i, q in enumerate(xs):
        scores = [dot(q, k) / math.sqrt(d) if (j <= i or not causal) else float("-inf")
                  for j, k in enumerate(xs)]
        w = softmax(scores)
        rows.append(w)
        outs.append([sum(w[j] * xs[j][c] for j in range(len(xs))) for c in range(d)])
    return rows, outs

def sinusoidal(position, dim):
    out = []
    for i in range(0, dim, 2):
        angle = position / (10000 ** (i / dim))
        out += [math.sin(angle), math.cos(angle)]
    return out[:dim]

# toy 4-dimensional embeddings, set by hand
EMB = {"the": [1.0, 0.0, 0.0, 0.0], "order": [0.0, 1.0, 0.0, 0.0],
       "is": [0.0, 0.0, 1.0, 0.0], "late": [0.0, 1.0, 0.0, 1.0]}

def show(rows):
    for r in rows:
        print("   ", [round(x, 2) for x in r])

sentence = ["the", "order", "is", "late"]
xs = [EMB[w] for w in sentence]

print("1. causal attention weights (row = token, column = token it looks at)")
rows, _ = attention(xs, causal=True)
show(rows)
print("   without the mask, token 0 sees the future:")
show(attention(xs, causal=False)[0][:1])

print("2. order is invisible without positions")
_, a = attention(xs, causal=False)
_, b = attention(list(reversed(xs)), causal=False)
print("   permuted input gives permuted output:", all(
    all(abs(x - y) < 1e-12 for x, y in zip(a[i], b[len(xs) - 1 - i])) for i in range(len(xs))))
with_pos = [[x + p for x, p in zip(v, sinusoidal(i, 4))] for i, v in enumerate(xs)]
with_pos_rev = [[x + p for x, p in zip(v, sinusoidal(i, 4))] for i, v in enumerate(reversed(xs))]
_, c = attention(with_pos, causal=False)
_, d = attention(with_pos_rev, causal=False)
print("   with positions the same test fails:", not all(
    all(abs(x - y) < 1e-9 for x, y in zip(c[i], d[len(xs) - 1 - i])) for i in range(len(xs))))

print("3. why divide by sqrt(d)")
random.seed(1)
for dim in (4, 256):
    q = [random.gauss(0, 1) for _ in range(dim)]
    ks = [[random.gauss(0, 1) for _ in range(dim)] for _ in range(4)]
    raw = softmax([dot(q, k) for k in ks])
    scaled = softmax([dot(q, k) / math.sqrt(dim) for k in ks])
    print(f"   d={dim:3}: largest weight raw {max(raw):.2f}, scaled {max(scaled):.2f}")

print("4. a KV cache gives the same result with less work")
d_ = len(xs[0])
cache_k, cache_v, cached = [], [], []
for i, x in enumerate(xs):
    cache_k.append(x); cache_v.append(x)                      # keys and values are computed once
    w = softmax([dot(x, k) / math.sqrt(d_) for k in cache_k])
    cached.append([sum(w[j] * cache_v[j][c] for j in range(len(cache_v))) for c in range(d_)])
full = sum(range(1, len(xs) + 1))
_, plain = attention(xs, causal=True)
print("   same output:", all(abs(p - q) < 1e-12 for r1, r2 in zip(plain, cached) for p, q in zip(r1, r2)))
print("   new keys computed with the cache:", len(xs), "| without the cache every step recomputes all earlier ones:", full)
```

```text
1. causal attention weights (row = token, column = token it looks at)
    [1.0, 0.0, 0.0, 0.0]
    [0.38, 0.62, 0.0, 0.0]
    [0.27, 0.27, 0.45, 0.0]
    [0.16, 0.26, 0.16, 0.43]
   without the mask, token 0 sees the future:
    [0.35, 0.22, 0.22, 0.22]
2. order is invisible without positions
   permuted input gives permuted output: True
   with positions the same test fails: True
3. why divide by sqrt(d)
   d=  4: largest weight raw 0.92, scaled 0.69
   d=256: largest weight raw 1.00, scaled 0.61
4. a KV cache gives the same result with less work
   same output: True
   new keys computed with the cache: 4 | without the cache every step recomputes all earlier ones: 10
```

### Walkthrough

- Experiment 1: a row is a token, a column is the one it looks at. The zeros to the right of the diagonal are the mask: before softmax future positions are assigned `−∞` and their weight becomes zero. The first token sees only itself (`1.0`), the last — everybody. Without the mask the first token "peeks" ahead: `[0.35, 0.22, 0.22, 0.22]`. If a model saw the future during training it would just copy the next word and not learn to predict it.
- Experiment 2: if tokens are permuted the output is permuted in the same way (`True`): attention by itself works as a "bag" of vectors and does not know order. After adding sinusoidal position encoding to the vectors the same test does not hold (`True` for the statement "the test does not hold"): the same word in different positions now gives different vectors. This is how a model distinguishes "the order is late" from "late is the order" — if the position encoding scheme lets it.
- Experiment 3: at dimension 256 without dividing by `√d` one key gets the weight `1.00` and with the division `0.61`. Dot products grow with dimension and softmax turns into "choosing one": gradients almost vanish and training gets stuck. The division brings the scale of scores back to one order at any dimension. The numbers depend on random vectors (the script sets a `seed`) but the tendency does not.
- Experiment 4: when generating a new token the keys and values of past tokens do not change (the mask forbids them to look ahead) so they are computed once and stored — this is the KV cache. The result is the same (`same output: True`) and key computations are four instead of ten: without a cache everything earlier would be recomputed at every step. The price is memory: the cache grows with context length (see [module 11](../11-local-models/basics.en.md)).

## When to use what

| Idea | What it solves | Price |
|---|---|---|
| attention | a link between any token and any past one | quadratic growth of computation with length |
| the causal mask | not to peek ahead in training and generation | no "look backward and forward" |
| positions | word order | limit length or need an extension scheme |
| division by `√d` | softmax stability | none |
| the KV cache | not to recompute the past | memory |

Comparison: recurrent networks passed information along a chain and read a text one word at a time while attention gives a direct link between any two tokens and is computed in parallel but costs quadratic time and memory in length. That is why models have a finite window ([module 01](../01-how-llms-work/basics.en.md)) and why a long context is expensive.

## Try it yourself

1. Call `attention([EMB["order"], EMB["order"]])`. What weights does the second token get?
2. Pass one token: `attention(xs[:1])`. What is returned?
3. Pass `[[1.0,0,0,0],[100.0,0,0,0]]`. To whom does the second token give weight?

<details>
<summary>Answers</summary>

1. `[0.5, 0.5]`: the vectors are equal, the scores are equal, softmax divides the weight evenly.
2. `[[1.0]]`: the only token has only itself to look at.
3. To itself: `[0.0, 1.0]`. A vector with a large value gives a huge dot product with itself and softmax almost entirely chooses it — one more illustration of why scores must be scaled.

</details>

## Summary

- Attention: each token mixes values of other tokens with weights obtained from the similarity of the query and keys.
- The causal mask zeroes the weight of future positions.
- Positions are added to the vectors, otherwise order is indistinguishable.
- Division by `√d` keeps softmax from degenerating.
- The KV cache saves computation and spends memory; an attention weight is not an explanation of a decision.

**Next:** a pretrained model can continue text but does not know your formats and terms. How to fine-tune it on your own examples is in the module [Fine-tuning](../14-fine-tuning/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [12 · Context engineering](../12-context-engineering/overview.en.md)

## Sources

- [Attention Is All You Need (Vaswani et al., 2017)](https://arxiv.org/abs/1706.03762)
- [The Illustrated Transformer — Jay Alammar](https://jalammar.github.io/illustrated-transformer/)
