---
title: "Exercises: errors and deadlines"
lang: en
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 05-errors-and-deadlines
part: 1
tags: [grpc, status-codes, deadline, cancellation, error-handling]
status: draft
updated: 2026-12-16
---

# Exercises: errors and deadlines

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Not found

Throw an error for an unknown user.

<details><summary>Hint</summary>

`NotFound`.

</details>

<details><summary>Solution</summary>

```csharp
throw new RpcException(new Status(StatusCode.NotFound, $"user {id} not found"));
```

</details>

## 2. Handling on the client

Catch only an expired time.

<details><summary>Hint</summary>

A `when` filter.

</details>

<details><summary>Solution</summary>

```csharp
catch (RpcException e) when (e.StatusCode == StatusCode.DeadlineExceeded)
```

</details>

## 3. A deadline in Python

Give a call 0.3 seconds and print the code.

<details><summary>Hint</summary>

`timeout` and `grpc.RpcError`.

</details>

<details><summary>Solution</summary>

```python
try:
    stub.SayHello(request, timeout=0.3)
except grpc.RpcError as error:
    print(error.code())
```

</details>
