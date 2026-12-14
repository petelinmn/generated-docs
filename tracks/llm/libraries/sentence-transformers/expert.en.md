---
title: "sentence-transformers: expert"
lang: en
track: llm
kind: library
doc: expert
slug: sentence-transformers
part: 1
tags: [embeddings, sentence-transformers, semantic-search, reranking]
versions: "sentence-transformers 6.3.0, torch 2.15.0, all-MiniLM-L6-v2"
status: draft
updated: 2026-12-07
---

# sentence-transformers: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## encode parameters

| Parameter | Meaning |
|---|---|
| `batch_size` | batch size (32 by default) |
| `normalize_embeddings` | scale vectors to length 1 |
| `convert_to_tensor` | return a torch tensor instead of numpy |
| `show_progress_bar` | progress bar |
| `prompt_name`, `prompt` | an instruction prefix if the model needs one |
| `device` | `cpu`, `cuda`, `mps` |
| `truncate_dim` | shorten the vector (for Matryoshka models) |

There are `encode_query` and `encode_document` methods that apply the model's prompts for queries and documents.

## Storing the index

```python
import numpy as np
from common import model

vectors = model.encode(["one", "two", "three"], normalize_embeddings=True, batch_size=2)
np.save("index.npy", vectors)
loaded = np.load("index.npy")
print(loaded.shape, bool((loaded == vectors).all()))
print(np.argsort(-(loaded @ loaded[0]))[0])
```

```text
(3, 384) True
0
```

A file with an array is enough for small sets. Store the model name and version with the vectors. Large or changing sets belong in a vector database.

## Reranking and training

A `CrossEncoder` reads the query-document pair as a whole and scores it more accurately but yields no vectors, so it reranks only the first few dozen candidates:

```python
from sentence_transformers import CrossEncoder

ranker = CrossEncoder("cross-encoder/ms-marco-MiniLM-L6-v2")
ranked = ranker.rank("how to reset a password", ["doc one", "doc two"])
```
Models can be fine-tuned on your own pairs (`SentenceTransformerTrainer`).

> ⚠️ Check: `CrossEncoder` and training were not run here.

## Choosing a model

| Criterion | What to check |
|---|---|
| Language | multilingual or not |
| Text length | `max_seq_length` |
| Dimension | memory and search speed |
| Quality | your own query set, not only the MTEB leaderboard |
| Licence | the model card |
| Safety | the safetensors format; do not enable `trust_remote_code` unreviewed |

## Interview questions

<details><summary>1. What is this model's vector length?</summary>

384\.

→ [basics](basics.en.md#vectors-and-similarity)

</details>

<details><summary>2. Why are documents without shared words found?</summary>

Vectors reflect meaning, not word overlap.

→ [basics](basics.en.md#semantic-search)

</details>

<details><summary>3. What happens to text longer than the window?</summary>

The tail is dropped without an error.

→ [advanced](advanced.en.md#long-texts)

</details>

<details><summary>4. How to handle several languages?</summary>

Use a multilingual model.

→ [advanced](advanced.en.md#another-language)

</details>

<details><summary>5. Why a threshold?</summary>

Search always returns something.

→ [advanced](advanced.en.md#a-threshold-and-nothing-found)

</details>

<details><summary>6. What is recall@k?</summary>

The share of queries with the right document in the top k.

→ [advanced](advanced.en.md#evaluating-quality)

</details>

<details><summary>7. What does `normalize_embeddings` do?</summary>

Scales vectors to unit length.

→ [expert](expert.en.md#encode-parameters)

</details>

<details><summary>8. What to store with vectors?</summary>

The model name and version.

→ [expert](expert.en.md#storing-the-index)

</details>

<details><summary>9. How does a cross-encoder differ from a bi-encoder?</summary>

It scores the pair jointly, more accurate and costlier, yielding no vectors.

→ [expert](expert.en.md#reranking-and-training)

</details>

<details><summary>10. Why not trust the leaderboard alone?</summary>

Your data and language may differ.

→ [expert](expert.en.md#choosing-a-model)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [06 · Embeddings and vector search](../../modules/06-embeddings/overview.en.md)
- [07 · RAG](../../modules/07-rag/overview.en.md)
- [Qdrant](../qdrant/overview.en.md)
- [pgvector](../pgvector/overview.en.md)

## Sources

- [Sentence Transformers: computing embeddings](https://sbert.net/examples/sentence_transformer/applications/computing-embeddings/README.html)
- [Semantic search](https://sbert.net/examples/sentence_transformer/applications/semantic-search/README.html)
- [Cross-encoders](https://sbert.net/docs/cross_encoder/usage/usage.html)
- [SentenceTransformer API](https://sbert.net/docs/package_reference/sentence_transformer/model.html)
- [all-MiniLM-L6-v2 model card](https://huggingface.co/sentence-transformers/all-MiniLM-L6-v2)
