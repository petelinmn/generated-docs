---
title: "Quiz: File formats"
lang: en
track: data-engineering
kind: module
doc: quiz
slug: 02-file-formats
part: 1
tags: [data-engineering, file-formats, parquet, avro, schema-evolution, compression]
versions: "Python 3.13; pyarrow 27; fastavro 1.15"
status: draft
updated: 2026-12-30
---

# Quiz: File formats

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which format does not store types?

- A) Parquet
- B) Avro
- C) CSV
- D) ORC

<details><summary>Answer</summary>

**C.** The others are binary and carry a schema.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What suits analytics over two columns out of a hundred?

<details><summary>Answer</summary>

A columnar format.

</details>

## 3. 🟢 Why is JSON Lines large?

<details><summary>Answer</summary>

Field names repeat in every line.

</details>

## 4. 🟢 Can a row be appended to Parquet?

<details><summary>Answer</summary>

No.

</details>

## 5. 🟡 `id` go in order, four groups. How many to read for `id = 80000`?

<details><summary>Answer</summary>

One — the last.

</details>

## 6. 🟡 What type does a value from `csv.DictReader` have?

<details><summary>Answer</summary>

`str`.

</details>

## 7. 🟡 Which Avro change is safe both ways?

<details><summary>Answer</summary>

Adding a field with a default.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: partitions by `order_id`

<details><summary>Answer</summary>

A directory per order, millions of small files.

</details>

## 9. 🔴 Where are Parquet metadata?

<details><summary>Answer</summary>

At the end of the file.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Choose formats for "events → queue → lake → report"

<details><summary>Key points of a good answer</summary>

- Avro or Protobuf in the queue with a schema;
- a raw layer as is;
- Parquet partitioned by date;
- compaction.

</details>
