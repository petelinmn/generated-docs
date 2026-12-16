---
title: "Exercises: performance"
lang: en
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 12-performance
part: 3
tags: [grpc, performance, compression, message-size, connection-pooling]
status: draft
updated: 2026-12-16
---

# Exercises: performance

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Chunks

Describe a file upload contract.

<details><summary>Hint</summary>

A client stream.

</details>

<details><summary>Solution</summary>

```protobuf
rpc Upload(stream Chunk) returns (UploadResult);
message Chunk { bytes data = 1; }
```

</details>

## 2. Compressing a call

Switch gzip on for one call in Python.

<details><summary>Hint</summary>

The `compression` parameter.

</details>

<details><summary>Solution</summary>

```python
stub.Get(request, compression=grpc.Compression.Gzip)
```

</details>

## 3. A server limit

Let a .NET server receive up to 8 MB.

<details><summary>Hint</summary>

The `AddGrpc` settings.

</details>

<details><summary>Solution</summary>

```csharp
builder.Services.AddGrpc(o => o.MaxReceiveMessageSize = 8 * 1024 * 1024);
```

</details>
