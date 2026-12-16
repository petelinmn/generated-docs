---
title: "Exercises: the first service"
lang: en
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 03-first-service
part: 1
tags: [grpc, unary, csharp, python, code-generation]
status: draft
updated: 2026-12-16
---

# Exercises: the first service

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A new method

Add `SayBye`.

<details><summary>Hint</summary>

An rpc and an override.

</details>

<details><summary>Solution</summary>

```protobuf
rpc SayBye(HelloRequest) returns (HelloReply);
```
```csharp
public override Task<HelloReply> SayBye(HelloRequest r, ServerCallContext c) =>
    Task.FromResult(new HelloReply { Message = $"Bye, {r.Name}" });
```

</details>

## 2. Client only

What to change in `.csproj` for a project that needs only the client?

<details><summary>Hint</summary>

`GrpcServices`.

</details>

<details><summary>Solution</summary>

`<Protobuf Include="greet.proto" GrpcServices="Client" />` and the packages `Grpc.Net.Client`, `Google.Protobuf`, `Grpc.Tools`.

</details>

## 3. A deadline in Python

How to set 2 seconds?

<details><summary>Hint</summary>

A call parameter.

</details>

<details><summary>Solution</summary>

```python
stub.SayHello(request, timeout=2)
```

</details>
