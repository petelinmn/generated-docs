---
title: "Exercises: alternatives"
lang: en
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 15-alternatives
part: 3
tags: [protobuf, avro, thrift, flatbuffers, connect, serialization]
status: draft
updated: 2026-12-16
---

# Exercises: alternatives

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Compression

Add `gzip` to each size. What changes?

<details><summary>Hint</summary>

Repetitions compress well.

</details>

<details><summary>Solution</summary>

```python
import gzip
len(gzip.compress(data))
```
The gap between formats shrinks noticeably, especially for JSON.

</details>

## 2. A choice

An event stream is kept for years and read by analytics. What to take?

<details><summary>Hint</summary>

Schema evolution.

</details>

<details><summary>Solution</summary>

Avro (or protobuf) with a schema registry; then a columnar format for analytics.

</details>

## 3. A field

Add a `unit` string to `Reading` and estimate the growth of protobuf.

<details><summary>Hint</summary>

Tag, length, bytes.

</details>

<details><summary>Solution</summary>

For `"C"` it is 3 bytes per record, that is 3000 bytes.

</details>
