---
title: "Metadata and interceptors: expert theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: expert
slug: 07-metadata-and-interceptors
part: 2
tags: [grpc, metadata, interceptors, logging, tracing]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Metadata and interceptors: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Which calls are intercepted

`Interceptor` has separate methods for each call kind (`UnaryServerHandler`, `ServerStreamingServerHandler` and so on). An interceptor that overrides only unary lets streaming calls pass.

## Interceptor or middleware

| gRPC interceptor | ASP.NET Core middleware |
|---|---|
| sees messages and `ServerCallContext` | sees the HTTP request and the byte stream |
| gRPC only | the whole pipeline |
| message checks, status codes | TLS, routing, authentication |

## Python

`ServerInterceptor.intercept_service` chooses a handler by the method name; to wrap execution a new `RpcMethodHandler` must be returned. Here the interceptor only reads metadata.

## Reference

| Action | C# | Python |
|---|---|---|
| send metadata | `new Metadata { { "k", "v" } }` | `metadata=(("k","v"),)` |
| read on the server | `context.RequestHeaders` | `context.invocation_metadata()` |
| response headers | `WriteResponseHeadersAsync` | `send_initial_metadata` |
| trailers | `context.ResponseTrailers` | `set_trailing_metadata` |
| client interceptor | `channel.Intercept(...)` | `grpc.intercept_channel` |
| server interceptor | `AddGrpc(o => o.Interceptors.Add<T>())` | `grpc.server(interceptors=[...])` |

## Gotchas

### Gotcha 1. An interceptor for unary only

Streaming methods are left without a log and a permission check.

### Gotcha 2. Headers after the first message

Response headers are already sent: they cannot be extended.

### Gotcha 3. Secrets in a log

An interceptor writing all metadata keeps `authorization`.

## Code review checklist

- [ ] Cross-cutting logic is in interceptors, not methods
- [ ] The needed call kinds are covered
- [ ] The interceptor order is considered
- [ ] Tokens are not logged
- [ ] Interceptor errors become clear statuses
- [ ] The request identifier is passed on

## Interview questions

**1. What is metadata?**

<details><summary>Answer</summary>

Key-value pairs of a call.

</details>

**2. Headers against trailers?**

<details><summary>Answer</summary>

Before the data and after it.

</details>

**3. What is an interceptor?**

<details><summary>Answer</summary>

A wrapper around a call.

</details>

**4. What tasks does it solve?**

<details><summary>Answer</summary>

Logs, metrics, authorization, tracing.

</details>

**5. Trick: does a unary interceptor cover streams?**

<details><summary>Answer</summary>

No.

</details>

**6. How to send a binary value?**

<details><summary>Answer</summary>

A `-bin` key.

</details>

**7. In what order do they run?**

<details><summary>Answer</summary>

In registration order, the first outermost.

</details>

**8. How does it differ from middleware?**

<details><summary>Answer</summary>

It works at the level of a gRPC call.

</details>

**9. Can a client interceptor change the deadline?**

<details><summary>Answer</summary>

Yes, through `CallOptions`.

</details>

**10. Where to keep big data?**

<details><summary>Answer</summary>

In messages, not in metadata.

</details>

## Cheat sheet

```text
metadata = headers (before) + trailers (after)
Interceptor: separate overrides per call type
global interceptors run before per-service ones
binary keys end with -bin; grpc- prefix is reserved
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [gRPC: Metadata](https://grpc.io/docs/guides/metadata/)
- [gRPC: Interceptors](https://grpc.io/docs/guides/interceptors/)
- [gRPC interceptors on .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/interceptors)
- [gRPC Python API: interceptors](https://grpc.github.io/grpc/python/grpc.html)
