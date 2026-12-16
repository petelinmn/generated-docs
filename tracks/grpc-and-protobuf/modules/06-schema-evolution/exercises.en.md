---
title: "Exercises: schema evolution"
lang: en
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 06-schema-evolution
part: 2
tags: [protobuf, schema-evolution, backward-compatibility, editions]
status: draft
updated: 2026-12-16
---

# Exercises: schema evolution

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Removing a field

Remove `name` (number 2) properly.

<details><summary>Hint</summary>

`reserved`.

</details>

<details><summary>Solution</summary>

```protobuf
reserved 2;
reserved "name";
```

</details>

## 2. Changing a type

You need to replace `int32 price` with a `Money` message. How?

<details><summary>Hint</summary>

A type cannot change in place.

</details>

<details><summary>Solution</summary>

Add `Money price_v2 = N`, write both, move readers, then delete the old one and reserve its number.

</details>

## 3. A check

Write a compatibility test in Python.

<details><summary>Hint</summary>

Serialize with the old, parse with the new.

</details>

<details><summary>Solution</summary>

```python
old = v1_pb2.User(id=1).SerializeToString()
assert v2_pb2.User.FromString(old).id == 1
```

</details>
