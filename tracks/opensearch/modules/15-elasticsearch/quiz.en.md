---
title: "Quiz: elasticsearch and how it differs from OpenSearch"
lang: en
track: opensearch
kind: module
doc: quiz
slug: 15-elasticsearch
part: 3
tags: [elasticsearch, opensearch, es-ql, dense-vector, data-stream, ilm, licensing, migration]
versions: "Elasticsearch 9.6.0; elasticsearch-py 9.6.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# Quiz: elasticsearch and how it differs from OpenSearch

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which Elasticsearch version was OpenSearch forked from?

a) 6.8
b) 7.10.2
c) 8.0

<details><summary>Answer</summary>

**b.** The fork was made from the last Apache 2.0 version; 6.8 is older, and 8.0 was released under the new license.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What happens when the `elasticsearch` client calls `info()` on an OpenSearch node?

a) вернётся версия 3.10.1 / returns version 3.10.1
b) `UnsupportedProductError`
c) таймаут / timeout

<details><summary>Answer</summary>

**b.** The client checks that the server is Elasticsearch. No version is returned, and there is no timeout: the answer arrives at once.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Which field type stores vectors in Elasticsearch?

a) `knn_vector`
b) `dense_vector`
c) `flat_object`

<details><summary>Answer</summary>

**b.** `knn_vector` and `flat_object` are OpenSearch types; the latter has nothing to do with vectors.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which of these is the same in both engines? Choose all.

a) `bool`-запрос / the `bool` query
b) `_bulk`
c) `/_ilm/policy`
d) агрегация `terms` / the `terms` aggregation

<details><summary>Answer</summary>

**a, b, d.** These are the common heritage. `/_ilm/policy` exists only in Elasticsearch; OpenSearch uses ISM.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does an ES|QL query without `LIMIT` do?

a) вернёт все строки / returns all rows
b) добавит лимит 1000 и предупредит / adds a limit of 1000 and warns
c) вернёт ошибку / fails

<details><summary>Answer</summary>

**b.** The server adds a default limit. You do not get all rows, and it is not an error.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the problem: documents are written to `logs-app-default`, and a year later the disk is full although "logs are rotated".

<details><summary>Answer</summary>

The built-in `logs` policy only rolls over (30 days or 50 GB), it has no delete phase. Add deletion in ILM, or move to data stream lifecycle with a retention and turn `prefer_ilm` off.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What comes back in `_source` after indexing `{"title": "x", "v": [1, 0, 0]}` where `v` is `dense_vector`?

a) оба поля / both fields
b) только `title` / only `title`
c) пусто / nothing

<details><summary>Answer</summary>

**b.** Vectors are excluded from `_source` by default; other fields stay. The vector can be returned with `exclude_vectors: false`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which features return 403 on the basic license? Choose all.

a) `retriever` с `rrf` / with `rrf`
b) `knn` вместе с `query` / together with `query`
c) роль с ограничением по документам / a role with document level security
d) ключ API / an API key

<details><summary>Answer</summary>

**a, c.** These are paid features. Combining `knn` with `query` and API keys are free.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 A `min_score: 1.0` threshold was moved from Elasticsearch to OpenSearch 3 and half of the results vanished. Why?

<details><summary>Answer</summary>

BM25 scores in OpenSearch 3 are smaller by `k1 + 1 = 2.2`: a constant factor was removed from the formula. The order is the same, but absolute thresholds and weights must be recalculated.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: log search must move from Elasticsearch to OpenSearch without stopping ingestion. Describe a plan.

<details><summary>Key points of a good answer</summary>

- Inventory the incompatibilities: clients, ILM → ISM, ES|QL → PPL/SQL, `dense_vector`, permissions.
- Create templates, policies and roles in the new cluster.
- Dual writing (or fan-out from a queue such as [Kafka](../../../kafka/overview.en.md)).
- Move the history or wait until it expires by retention.
- Compare results and performance, switch reads, keep a way back.

→ [Expert](expert.en.md)

</details>
