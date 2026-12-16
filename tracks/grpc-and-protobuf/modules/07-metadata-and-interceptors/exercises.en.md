---
title: "Exercises: metadata and interceptors"
lang: en
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 07-metadata-and-interceptors
part: 2
tags: [grpc, metadata, interceptors, logging, tracing]
status: draft
updated: 2026-12-16
---

# Exercises: metadata and interceptors

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Call time

Add duration measurement to the server interceptor.

<details><summary>Hint</summary>

`Stopwatch`.

</details>

<details><summary>Solution</summary>

```csharp
var sw = Stopwatch.StartNew();
try { return await next(request, context); }
finally { Console.WriteLine($"{context.Method} {sw.ElapsedMilliseconds} ms"); }
```

</details>

## 2. A tenant check

Reject a call without `x-tenant`.

<details><summary>Hint</summary>

`Unauthenticated` or `InvalidArgument`.

</details>

<details><summary>Solution</summary>

```csharp
if (context.RequestHeaders.GetValue("x-tenant") is null)
    throw new RpcException(new Status(StatusCode.InvalidArgument, "x-tenant is required"));
```

</details>

## 3. Metadata in Python

Send the client language.

<details><summary>Hint</summary>

`metadata`.

</details>

<details><summary>Solution</summary>

```python
stub.SayHello(request, metadata=(("x-lang", "ru"),))
```

</details>
