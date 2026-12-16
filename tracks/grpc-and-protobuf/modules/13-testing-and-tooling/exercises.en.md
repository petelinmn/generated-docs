---
title: "Exercises: testing and tooling"
lang: en
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 13-testing-and-tooling
part: 3
tags: [grpc, testing, grpcurl, reflection, buf, lint]
status: draft
updated: 2026-12-16
---

# Exercises: testing and tooling

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A deadline test

Write a check of `DEADLINE_EXCEEDED`.

<details><summary>Hint</summary>

A delay in the handler.

</details>

<details><summary>Solution</summary>

```python
with pytest.raises(grpc.RpcError) as error:
    stub.SayHello(request, timeout=0.05)
assert error.value.code() == grpc.StatusCode.DEADLINE_EXCEEDED
```
The handler in the test must sleep longer, for example `time.sleep(0.2)`.

</details>

## 2. CI

Write two schema check commands for a pipeline.

<details><summary>Hint</summary>

Comparison with the main branch.

</details>

<details><summary>Solution</summary>

```bash
buf lint
buf breaking --against '.git#branch=main'
```

</details>

## 3. A call

How to send metadata with `grpcurl`?

<details><summary>Hint</summary>

The `-H` flag.

</details>

<details><summary>Solution</summary>

```bash
grpcurl -plaintext -H 'authorization: Bearer <token>' HOST:PORT list
```

</details>
