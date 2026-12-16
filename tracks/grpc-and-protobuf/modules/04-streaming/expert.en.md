---
title: "Streaming: expert theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: expert
slug: 04-streaming
part: 1
tags: [grpc, streaming, async-streams, backpressure, cancellation]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Streaming: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Flow control

HTTP/2 has flow control windows: if the receiver does not read, the sender pauses, `WriteAsync` stops completing at once. This is natural backpressure, as long as you do not pile messages into your own unbounded queue.

## Lifetime

A stream occupies one HTTP/2 stream and is tied to one connection and one server: balancing chooses a server only at the start of the call. Long subscriptions are restarted from time to time and can resume from a position.

## A stream or many calls

| Stream | Separate calls |
|---|---|
| less overhead per message | simpler retries and balancing |
| order and common context | each call is independent |
| a resume protocol after a break | repeat one call |

## Reference

| Kind | Server (C#) | Client (C#) |
|---|---|---|
| server streaming | `IServerStreamWriter<T>` | `ResponseStream.ReadAllAsync()` |
| client streaming | `IAsyncStreamReader<T>` | `RequestStream.WriteAsync`, `CompleteAsync` |
| bidirectional | both | both |

## Gotchas

### Gotcha 1. A forgotten `CompleteAsync`

The server keeps waiting, the call hangs until the deadline.

### Gotcha 2. Parallel `WriteAsync`

A second call before the first completes throws.

### Gotcha 3. A deadline on a long subscription

A deadline limits the whole stream, not one message: it breaks a healthy subscription too.

## Code review checklist

- [ ] A stream is really needed
- [ ] The client closes its side
- [ ] The server honors cancellation
- [ ] Writing happens in one place
- [ ] No unbounded buffers
- [ ] There is a way to resume after a break

## Interview questions

**1. What kinds of streams are there?**

<details><summary>Answer</summary>

Server, client, bidirectional.

</details>

**2. Is the order guaranteed?**

<details><summary>Answer</summary>

Yes, within one call and direction.

</details>

**3. How does the server learn that requests are over?**

<details><summary>Answer</summary>

The client closes its side (`CompleteAsync`).

</details>

**4. What is backpressure here?**

<details><summary>Answer</summary>

HTTP/2 flow control slows the sender down.

</details>

**5. Can two tasks write?**

<details><summary>Answer</summary>

No, writes must be serialized.

</details>

**6. How is a stream balanced?**

<details><summary>Answer</summary>

A server is chosen only when it is opened.

</details>

**7. Trick: does a bidirectional stream require alternation?**

<details><summary>Answer</summary>

No, the order of reads and writes is set by the application protocol.

</details>

**8. How to cancel a stream?**

<details><summary>Answer</summary>

With a cancellation token or by disposing the call.

</details>

**9. Where is the status of a stream?**

<details><summary>Answer</summary>

In trailers after all messages.

</details>

**10. When is a stream not needed?**

<details><summary>Answer</summary>

When a few independent calls are enough.

</details>

## Cheat sheet

```text
stream in request and/or response
client streaming: WriteAsync..., CompleteAsync, await call
one writer at a time; reader and writer are independent
deadline covers the whole stream; honor CancellationToken
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [gRPC: Core concepts, RPC life cycle](https://grpc.io/docs/what-is-grpc/core-concepts/)
- [gRPC services with C#: streaming](https://learn.microsoft.com/en-us/aspnet/core/grpc/basics)
- [gRPC performance best practices: streaming](https://learn.microsoft.com/en-us/aspnet/core/grpc/performance)
- [gRPC Python basics](https://grpc.io/docs/languages/python/basics/)
