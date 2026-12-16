---
title: "RPC and gRPC: expert theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: expert
slug: 01-rpc-and-grpc-intro
part: 1
tags: [rpc, grpc, protobuf, http2, rest]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# RPC and gRPC: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## The mapping to HTTP/2

| gRPC element | HTTP/2 element |
|---|---|
| a call | a stream |
| a method | `:path` = `/greet.v1.Greeter/SayHello` |
| metadata | headers |
| a message | data with a length prefix (5 bytes) |
| the `grpc-status` | trailers at the end of the response |

The status travels in trailers because with a streaming reply the outcome is known only at the end. The HTTP status is usually `200` even when the call ended with a gRPC error. More in the [wire format module](../11-wire-format/basics.en.md).

## Four kinds of calls

Unary, server streaming, client streaming and bidirectional streaming: see [streaming](../04-streaming/basics.en.md).

## Channels

A client works through a **channel**, a long-lived connection (or several) on which stubs are created. Creating a channel per call is expensive.

## Reference

| Term | Meaning |
|---|---|
| service | a set of methods in `.proto` |
| message | the structure of a request or reply |
| stub / client | the generated client |
| channel | a connection to a server |
| metadata | key-value pairs of a call |
| status | the code and text of the result |
| deadline | the latest time of a call |

## Gotchas

### Gotcha 1. A remote call as a local one

Without a deadline a call can wait forever, and after a break it is unknown whether the server performed the action.

### Gotcha 2. HTTP 200 in proxy logs

A gRPC error lives in `grpc-status`, and monitoring by HTTP statuses alone will not see it.

### Gotcha 3. Expecting direct calls from a browser

The browser API gives no control over trailers and HTTP/2 frames: gRPC-Web or JSON transcoding is needed.

## Code review checklist

- [ ] There is a reason to choose gRPC over REST
- [ ] The contract is in the repository and is reviewed
- [ ] Every call has a deadline
- [ ] The channel is reused
- [ ] Monitoring looks at gRPC statuses
- [ ] Browser clients are taken into account

## Interview questions

**1. What is RPC?**

<details><summary>Answer</summary>

A call of a procedure in another process or machine as an ordinary method call.

</details>

**2. What transport does gRPC use?**

<details><summary>Answer</summary>

HTTP/2.

</details>

**3. What is `.proto`?**

<details><summary>Answer</summary>

The schema of messages and services.

</details>

**4. Why is protobuf more compact than JSON?**

<details><summary>Answer</summary>

No field names, numbers are encoded in binary.

</details>

**5. Where is the call status sent?**

<details><summary>Answer</summary>

In trailers, `grpc-status`.

</details>

**6. Trick: can a failed call have HTTP 200?**

<details><summary>Answer</summary>

Yes, it is normal.

</details>

**7. What kinds of calls are there?**

<details><summary>Answer</summary>

Unary and three streaming ones.

</details>

**8. Can gRPC be called from a browser?**

<details><summary>Answer</summary>

Through gRPC-Web or transcoding.

</details>

**9. What is a channel?**

<details><summary>Answer</summary>

The long-lived connection of a client.

</details>

**10. When to choose REST?**

<details><summary>Answer</summary>

A public API, simple clients, HTTP caching.

</details>

## Cheat sheet

```text
gRPC = .proto contract + generated code + protobuf over HTTP/2
POST /package.Service/Method, content-type application/grpc
status is in trailers (grpc-status), HTTP status is usually 200
browsers need gRPC-Web or JSON transcoding
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [gRPC: Introduction](https://grpc.io/docs/what-is-grpc/introduction/)
- [gRPC: Core concepts](https://grpc.io/docs/what-is-grpc/core-concepts/)
- [gRPC over HTTP/2](https://github.com/grpc/grpc/blob/master/doc/PROTOCOL-HTTP2.md)
- [Compare gRPC services with HTTP APIs](https://learn.microsoft.com/en-us/aspnet/core/grpc/comparison)
