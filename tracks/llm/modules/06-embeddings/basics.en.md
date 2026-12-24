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
updated: 2026-12-24
---

# Embeddings: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-how-llms-work/overview.en.md). The vectors in the examples are toy ones, with no model calls; the code was run on Python 3.15.

## What this module is about

Keyword search will not find the article "How to get a refund" for the query "I want my money back": there are no common words. An embedding turns text into a vector — a list of numbers where texts close in meaning end up near each other. The module explains how a vector is obtained, how to measure closeness (cosine similarity), how search is built and why documents are cut into chunks. The running example is a shop help desk: articles about refunds, delivery and a password. It builds on [module 01](../01-how-llms-work/basics.en.md) (tokens and window size) and [module 05](../05-tool-use/basics.en.md) (search can be given to a model as a tool); lists and functions are from the [Python track](../../../python/modules/03-control-flow-and-functions/basics.en.md).

By the end of the module the reader can:

- explain what an embedding is and how an embedding model differs from a generative one;
- compute cosine similarity and build search by a query vector;
- cut a text into chunks with overlap;
- name the reasons why search by meaning gets it wrong.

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

## An analogy: a map of meanings

Imagine a map where each text is a point and the distance reflects closeness of meaning: "refund" and "get money back" stand next to each other and "password" is at the other end. An embedding model draws this map; search is the question "which points are nearest to the query point". Real models have hundreds or thousands of coordinates instead of two but the principle is the same. Maps of different models are incompatible: a point does not transfer from one map to another.

```mermaid
flowchart LR
    A[articles] -->|chunk| C[chunks]
    C -->|embedding model| V[(vector index)]
    Q[query] -->|same model| QV[query vector]
    QV -->|cosine similarity| V
    V --> R[top k chunks]
```

## A scenario: help desk search

In the run a real embedding model is replaced by a toy: it has three concept axes (money, delivery, account) and a word increases the counter of its axis. It is not a real model — it has no "understanding" — but it lets you see the mechanics: a vector, a cosine, ranking, chunking. The script `embed.py` uses only the standard library (Python 3.13):

```python
import math

# Toy "embedding model": each axis is a concept, words of one concept share an axis.
CONCEPTS = {
    "money":    {"refund", "money", "pay", "payment", "price", "charge", "invoice"},
    "delivery": {"delivery", "ship", "shipping", "courier", "parcel", "arrive", "track"},
    "account":  {"password", "login", "account", "email", "reset", "sign"},
}
AXES = list(CONCEPTS)

def embed(text):
    words = text.lower().replace("?", "").replace(".", "").split()
    return [sum(w in CONCEPTS[a] for w in words) for a in AXES]

def cosine(a, b):
    na, nb = math.hypot(*a), math.hypot(*b)
    if na == 0 or nb == 0:
        return 0.0
    return sum(x * y for x, y in zip(a, b)) / (na * nb)

ARTICLES = {
    "How to get a refund": "refund money back payment charge invoice",
    "Tracking your parcel": "courier delivery track parcel arrive",
    "Reset your password": "password reset login email account",
    "Shipping prices": "shipping price delivery charge",
}
INDEX = {title: embed(body) for title, body in ARTICLES.items()}

def search(query, k=2):
    q = embed(query)
    ranked = sorted(INDEX, key=lambda t: -cosine(q, INDEX[t]))
    return [(t, round(cosine(q, INDEX[t]), 3)) for t in ranked[:k]]

print("vectors:", {t[:12]: v for t, v in INDEX.items()})
for q in ["where is my parcel", "I want my money back", "cannot sign in"]:
    print(q, "->", search(q))
print("no known words:", search("hello there", k=1))

def chunk(words, size, overlap):
    step = size - overlap
    return [words[i:i + size] for i in range(0, max(len(words) - overlap, 1), step)]

policy = ("Refunds are paid within five days. Parcels arrive in three days. "
          "Use the courier link to track a parcel. Reset the password by email.").split()
for i, c in enumerate(chunk(policy, 8, 2)):
    print(i, embed(" ".join(c)), " ".join(c))

# vectors from different models can have different lengths; zip() truncates silently
print("mixed dimensions:", cosine([1, 0, 0], [1, 0]))
```

```text
vectors: {'How to get a': [5, 0, 0], 'Tracking you': [0, 5, 0], 'Reset your p': [0, 0, 5], 'Shipping pri': [2, 2, 0]}
where is my parcel -> [('Tracking your parcel', 1.0), ('Shipping prices', 0.707)]
I want my money back -> [('How to get a refund', 1.0), ('Shipping prices', 0.707)]
cannot sign in -> [('Reset your password', 1.0), ('How to get a refund', 0.0)]
no known words: [('How to get a refund', 0.0)]
0 [0, 1, 0] Refunds are paid within five days. Parcels arrive
1 [0, 2, 0] Parcels arrive in three days. Use the courier
2 [0, 3, 1] the courier link to track a parcel. Reset
3 [0, 1, 3] parcel. Reset the password by email.
mixed dimensions: 1.0
```

### Walkthrough

- The `vectors` line is the index: each article was turned into a vector once in advance. "How to get a refund" is `[5, 0, 0]` (all words about money), "Shipping prices" is `[2, 2, 0]` (a mix of two concepts).
- The query "I want my money back" contains none of the words of the title "How to get a refund" but is found with similarity 1.0: the words `money` and `refund` lie on the same axis. This is the difference from keyword search. Second comes "Shipping prices" with 0.707: the article is half about money. The query "where is my parcel" leads to the article about a parcel.
- The query "hello there" contains no known words: its vector is zero, the similarity with all is 0.0 and `search` still returns the "first" article simply because all are equal. Search by meaning always returns `k` results; it does not itself say "nothing suitable". For that a similarity threshold is introduced.
- Chunking: a window of 8 words with overlap 2 gives four chunks and each has its own vector. Chunk 3 `[0, 1, 3]` is almost entirely about an account, chunk 1 `[0, 2, 0]` about delivery. If the whole policy were one vector a `[0, 3, 4]`-like mix would not be close to any topic. Small chunks are more precise but lose context; overlap softens the break at the border. The word `Refunds` in the first chunk is not counted (counter 0): the toy tokenization does not know word forms — real models do not have such a problem.
- The last line: vectors of different lengths did not cause an error — `zip` cuts the long one and the similarity `1.0` is wrong. This is how mixing models looks: if different models were used when building the index and when querying, numbers come out but have no meaning. The dimension and the model are stored with the index and checked.

## When to use what

| Approach | Finds | Weak spot |
|---|---|---|
| embeddings | close in meaning, paraphrases | codes, identifiers, rare names |
| keyword search (BM25) | exact words and identifiers | synonyms and paraphrases |
| DBMS full-text search | words with morphology | meaning |
| a structured query | exact field values | free text |
| a tool ([module 05](../05-tool-use/basics.en.md)) | data by identifier | an unknown identifier |

Comparison: embeddings and keywords complement each other. An embedding finds the order number A-100 badly and the phrase "the parcel did not arrive" well; in practice they are often combined (hybrid search). Vectors are stored in special indexes or in an ordinary DBMS with an extension ([PostgreSQL and pgvector](../../../postgresql/overview.en.md)).

## Try it yourself

1. Run `search("money money money", k=1)`. Does the similarity change compared with "money"?
2. Run `search("refunds", k=1)`. What is returned and why can the result not be trusted?
3. Call `cosine([1, 0, 0], [1, 0])`. Will there be an error?

<details>
<summary>Answers</summary>

1. No, `1.0`: the vectors `[3, 0, 0]` and `[1, 0, 0]` point the same way and the cosine does not depend on length.
2. "How to get a refund" with similarity `0.0` is returned: the form `refunds` is not in the dictionary, the vector is `[0, 0, 0]` and the article came first only by dictionary order with equal scores. A similarity threshold is needed.
3. No, the result is `1.0`: `zip` silently cuts the long vector. Lengths must be compared explicitly.

</details>

## Summary

- An embedding is a vector of fixed length; texts close in meaning give close vectors.
- Closeness is measured by cosine: the vector length does not matter.
- Documents are encoded in advance, the query by the same model; models must not be mixed.
- Text is cut into chunks with overlap: small ones are more precise, large ones keep context.
- Search always returns `k` results; "nothing found" is determined by a threshold.

**Next:** the found chunks still have to be given to a model so that it answers from them. How to connect search and generation is in the module [RAG](../07-rag/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [05 · Tool use](../05-tool-use/overview.en.md)

## Sources

- [Embeddings — Anthropic docs](https://docs.anthropic.com/en/docs/build-with-claude/embeddings)
- [Cosine similarity — Wikipedia](https://en.wikipedia.org/wiki/Cosine_similarity)
