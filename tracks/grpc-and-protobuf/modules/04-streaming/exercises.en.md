---
title: "Exercises: streaming"
lang: en
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 04-streaming
part: 1
tags: [grpc, streaming, async-streams, backpressure, cancellation]
status: draft
updated: 2026-12-16
---

# Exercises: streaming

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Even only

Change `Countdown` to return even numbers.

<details><summary>Hint</summary>

A condition before writing.

</details>

<details><summary>Solution</summary>

```csharp
for (var i = request.Value; i > 0; i--)
    if (i % 2 == 0)
        await responses.WriteAsync(new Number { Value = i });
```

</details>

## 2. An average

Return the average of a client stream in Python.

<details><summary>Hint</summary>

Count the items.

</details>

<details><summary>Solution</summary>

```python
values = [n.value for n in request_iterator]
return pb.Number(value=sum(values) // len(values))
```
Add a check for an empty stream.

</details>

## 3. Resuming

How can a client continue a subscription after a break?

<details><summary>Hint</summary>

A position in the request.

</details>

<details><summary>Solution</summary>

Each message carries a number or token; the new request contains `after = the last processed one`.

</details>
