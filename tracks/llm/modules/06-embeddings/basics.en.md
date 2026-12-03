---
title: "Embeddings: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 06-embeddings
part: 1
tags: [llm,embeddings,vector-search,cosine-similarity,chunking,semantic-search]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy vectors"
status: draft
updated: 2026-12-03
---

# Embeddings: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-how-llms-work/overview.en.md). The vectors in the examples are toy ones, with no model calls; the code was run on Python 3.15.

## What an embedding is

An embedding model takes text and returns a vector of fixed length. It is not a generative model: it answers nothing, it only encodes. The dimension and quality depend on the model.

## Cosine similarity

Similarity is the cosine of the angle between vectors: from −1 to 1, the closer to 1, the closer in meaning. The vector length does not matter:

```python
import math

DOCS = {
    "cats": [0.9, 0.1, 0.0],
    "kittens": [0.85, 0.2, 0.05],
    "cars": [0.1, 0.9, 0.2],
    "engines": [0.05, 0.8, 0.4],
}

def cosine(a, b):
    dot = sum(x * y for x, y in zip(a, b))
    return dot / (math.hypot(*a) * math.hypot(*b))

def search(query_vec, k=2):
    ranked = sorted(DOCS, key=lambda d: -cosine(query_vec, DOCS[d]))
    return [(d, round(cosine(query_vec, DOCS[d]), 3)) for d in ranked[:k]]

print(search([0.88, 0.15, 0.02]))
print(search([0.1, 0.85, 0.3]))
print("scaled vector same score:", round(cosine([1, 2, 3], [2, 4, 6]), 3))
```

```text
[('cats', 0.998), ('kittens', 0.997)]
[('cars', 0.993), ('engines', 0.991)]
scaled vector same score: 1.0
```

The vector `[1, 2, 3]` and its double give a similarity of 1.0. For normalized vectors the cosine equals the dot product.

## Search

1. Encode the documents in advance and store the vectors.
2. Encode the query with **the same model**.
3. Take the `k` documents with the highest similarity.

## Chunks

A document is cut into pieces that suit the model's size and meaning. A small overlap keeps sentences at the borders:

```python
def chunk(words, size, overlap):
    step = size - overlap
    return [words[i:i + size] for i in range(0, max(len(words) - overlap, 1), step)]

text = "one two three four five six seven eight nine ten".split()
for c in chunk(text, 4, 1):
    print(" ".join(c))
```

```text
one two three four
four five six seven
seven eight nine ten
```

Each next chunk starts with the last word of the previous one. The size in the example is words; in practice tokens are counted ([module 01](../01-how-llms-work/basics.en.md#tokens)).

## Common beginner mistakes

- ❌ Mixing models → ✅ one model per index.
- ❌ Cutting mid-thought → ✅ overlap and boundaries by meaning.
- ❌ Expecting an exact match → ✅ search returns similar things.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [05 · Tool use](../05-tool-use/overview.en.md)

## Sources

- [Embeddings — Anthropic docs](https://docs.anthropic.com/en/docs/build-with-claude/embeddings)
- [Cosine similarity — Wikipedia](https://en.wikipedia.org/wiki/Cosine_similarity)
