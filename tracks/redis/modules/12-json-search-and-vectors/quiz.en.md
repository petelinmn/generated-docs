---
title: "Quiz: JSON, search and vectors"
lang: en
track: redis
kind: module
doc: quiz
slug: 12-json-search-and-vectors
part: 3
tags: [redis, json, search, vector-search, vector-set, time-series]
status: draft
updated: 2026-12-09
---

# Quiz: JSON, search and vectors

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the question level: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `JSON.GET user:1 $.name` return if the name is `Ann`?

- A) `"Ann"`
- B) `["Ann"]`
- C) `Ann`
- D) `nil`

<details><summary>Answer</summary>

**B.** A path with `$` is JSONPath, which may match in several places, so the answer is always an array. A path without `$` (`name`) would return `"Ann"`.
→ [Basic theory](basics.en.md#json)

</details>

## 2. 🟢 How do you correctly append the string `c` to the array `$.tags`?

- A) `JSON.ARRAPPEND user:1 $.tags c`
- B) `JSON.ARRAPPEND user:1 $.tags '"c"'`
- C) `JSON.SET user:1 $.tags c`
- D) `JSON.ARRAPPEND user:1 tags 'c'`

<details><summary>Answer</summary>

**B.** Values are passed as JSON, so a string comes with its quotes. A and D are not JSON, and C would overwrite the whole array.
→ [Basic theory](basics.en.md#changing-parts)

</details>

## 3. 🟢 Which command can create a new JSON key?

- A) `JSON.SET user:2 $.a 1`
- B) `JSON.SET user:2 $ '{"a":1}'`
- C) `JSON.ARRAPPEND user:2 $ 1`
- D) `JSON.MERGE` at the path `$.a`

<details><summary>Answer</summary>

**B.** A new key is created only by writing to the root (`$`). Option A gives the error `new objects must be created at the root`.
→ [Basic theory](basics.en.md#changing-parts)

</details>

## 4. 🟢 What is needed to search documents by content?

- A) Nothing: `FT.SEARCH` works on any keys
- B) Create an `FT.CREATE` index with a key prefix and field descriptions
- C) Enable `appendonly`
- D) Store documents only in lists

<details><summary>Answer</summary>

**B.** The index describes which keys (`PREFIX`) and which fields with types (`SCHEMA`) to index.
→ [Basic theory](basics.en.md#search-the-first-index)

</details>

## 5. 🟡 `FT.SEARCH idx hello` found 15 documents. How many are returned by default?

- A) 15
- B) 10
- C) 1
- D) 100

<details><summary>Answer</summary>

**B.** By default the first 10 are returned; the total counter shows 15. The rest are fetched through `LIMIT`.
→ [Advanced theory](advanced.en.md#query-behavior)

</details>

## 6. 🟡 How do you correctly search for the tag `e-mail`?

- A) `@tag:{e-mail}`
- B) `@tag:{e\-mail}`
- C) `@tag:e-mail`
- D) `@tag:"e-mail"*`

<details><summary>Answer</summary>

**B.** In tags special characters (hyphen, dot) are escaped with a backslash; without escaping the query gives a syntax error.
→ [Advanced theory](advanced.en.md#how-field-types-work)

</details>

## 7. 🟡 What happens to the documents on `FT.DROPINDEX idx`?

- A) All documents are deleted
- B) Only the index is deleted, documents remain
- C) The index is renamed
- D) Documents become unavailable to `GET`

<details><summary>Answer</summary>

**B.** Documents are deleted only with the `DD` flag.
→ [Advanced theory](advanced.en.md#index-lifecycle)

</details>

## 8. 🟡 In the query `*=>[KNN 2 @emb $q AS dist]` what does `AS dist` do?

- A) Sets the vector dimension
- B) Saves the distance to the query vector in the field `dist`
- C) Limits the radius
- D) Enables dialect 2

<details><summary>Answer</summary>

**B.** `KNN 2` sets the number of neighbors, `$q` is the vector from `PARAMS`, and `AS dist` is the name of the distance field, which can be sorted by.
→ [Advanced theory](advanced.en.md#vector-search-in-an-index)

</details>

## 9. 🟡 How is a vector set handier than an `FT.*` index with `VECTOR`?

- A) It does full-text search
- B) It is a separate key type: `VADD`/`VSIM`, attributes and filters without an index schema
- C) It stores data on disk
- D) It supports only one dimension

<details><summary>Answer</summary>

**B.** A vector set is simpler: elements, vectors, JSON attributes and the `FILTER` expression. To combine with text, tags and numbers you need an `FT.*` index.
→ [Advanced theory](advanced.en.md#vector-sets)

</details>

## 10. 🟡 How do you get the average value of a series over one-minute windows?

- A) `TS.RANGE key - + AGGREGATION avg 60000`
- B) `TS.GET key`
- C) `TS.INCRBY key 60000`
- D) `TS.MGET FILTER avg=60000`

<details><summary>Answer</summary>

**A.** The `AGGREGATION type window-size` parameter, in milliseconds. `TS.GET` returns the last point.
→ [Advanced theory](advanced.en.md#time-series)

</details>

## 11. 🔴 What happens on a repeated `TS.ADD t 2000 99` if the point 2000 already exists and the policy is the default?

- A) The value is replaced
- B) The values are added up
- C) An error: duplicate policy `BLOCK`
- D) The write is ignored without an error

<details><summary>Answer</summary>

**C.** In 8.12.2 the default policy is `BLOCK`. For replacement, a sum and so on you need `DUPLICATE_POLICY` (for example, `SUM`).
→ [Expert theory](expert.en.md#14-a-duplicate-timestamp-in-a-time-series)

</details>

## 12. 🔴 The hybrid query `(@title:car|@title:cat)=>[KNN 2 @emb $q AS dist]` returned `cat` before `car`, although `car` is closer. Why?

- A) It is an index bug
- B) The default order is not by distance; you need `SORTBY dist`
- C) `car` did not pass the filter
- D) HNSW always returns in alphabetical order

<details><summary>Answer</summary>

**B.** The distance is just a result field. To order by closeness add `SORTBY dist`.
→ [Expert theory](expert.en.md#12-knn-in-a-hybrid-query-does-not-return-by-distance)

</details>
