---
title: "Exercises: the wire format"
lang: en
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 11-wire-format
part: 3
tags: [protobuf, wire-format, varint, zigzag, http2, framing]
status: draft
updated: 2026-12-16
---

# Exercises: the wire format

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Encode

What is the varint of 300?

<details><summary>Hint</summary>

7 bits per byte, low first.

</details>

<details><summary>Solution</summary>

`ac 02`: 300 = 0b10_0101100.

</details>

## 2. A tag

How many bytes is the tag of field 16 of type 0?

<details><summary>Hint</summary>

`16 << 3`.

</details>

<details><summary>Solution</summary>

128, that is two bytes `80 01`: that is why numbers 1–15 are cheaper.

</details>

## 3. A decoder

Write varint reading.

<details><summary>Hint</summary>

Shift by 7.

</details>

<details><summary>Solution</summary>

```python
def read(data):
    result = shift = 0
    for byte in data:
        result |= (byte & 0x7F) << shift
        shift += 7
        if not byte & 0x80:
            return result
```

</details>
