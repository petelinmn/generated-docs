---
title: "Exercises: API design"
lang: en
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 14-api-design
part: 3
tags: [api-design, pagination, field-mask, long-running-operations, versioning]
status: draft
updated: 2026-12-16
---

# Exercises: API design

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A filter

Add a filter by author to the list.

<details><summary>Hint</summary>

A request field and the token.

</details>

<details><summary>Solution</summary>

```protobuf
string author = 3;
```
A token is valid only for the same filter: the server must check it.

</details>

## 2. A mask

How to update only `year`?

<details><summary>Hint</summary>

`paths`.

</details>

<details><summary>Solution</summary>

```python
field_mask_pb2.FieldMask(paths=["year"])
```

</details>

## 3. An operation

Sketch a contract of an export taking minutes.

<details><summary>Hint</summary>

Start and poll.

</details>

<details><summary>Solution</summary>

```protobuf
rpc ExportBooks(ExportBooksRequest) returns (google.longrunning.Operation);
```
The client calls `GetOperation` until `done` is `true`.

</details>
