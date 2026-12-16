---
title: "Performance: expert theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: expert
slug: 12-performance
part: 3
tags: [grpc, performance, compression, message-size, connection-pooling]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Performance: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Where time goes

Setting up a connection (TCP, TLS) is expensive and done once; serialization grows with size; HTTP/2 multiplexes calls in one TCP, so a lost packet delays all streams of the connection (head-of-line blocking at the TCP level).

## Flow control windows

With a high network delay a small window limits the throughput of one stream.

## Measure

Compare on your own load profile with a tool like `ghz` or k6; look at percentiles, not the mean. No load measurements were made here: the numbers depend on the machine.

## Reference

| Setting | Where | Default |
|---|---|---|
| `MaxReceiveMessageSize` | .NET server and client | 4 MB |
| `MaxSendMessageSize` | .NET | no limit |
| `grpc.max_receive_message_length` | Python | 4 MB |
| `ResponseCompressionAlgorithm` | .NET server | off |
| `EnableMultipleHttp2Connections` | `SocketsHttpHandler` | `false` |

## Gotchas

### Gotcha 1. The limit raised to hundreds of megabytes

A message lies wholly in memory on both sides.

### Gotcha 2. Compressing small messages

The result is bigger than the source and CPU is spent.

### Gotcha 3. A channel per call

TCP and TLS every time, port exhaustion.

## Code review checklist

- [ ] The channel is reused
- [ ] Big data goes as a stream
- [ ] Limits are set deliberately
- [ ] Compression is verified by measurement
- [ ] No blocking calls
- [ ] There are latency percentile metrics

## Interview questions

**1. The default receive limit?**

<details><summary>Answer</summary>

4 MB.

</details>

**2. How to send a gigabyte file?**

<details><summary>Answer</summary>

In parts by a client or server stream.

</details>

**3. When is compression harmful?**

<details><summary>Answer</summary>

Small or already compressed data.

</details>

**4. Why reuse a channel?**

<details><summary>Answer</summary>

A connection is expensive.

</details>

**5. What limits parallel calls in one connection?**

<details><summary>Answer</summary>

The HTTP/2 stream limit.

</details>

**6. Trick: is a stream always faster than unary?**

<details><summary>Answer</summary>

No: it complicates balancing and code.

</details>

**7. What is head-of-line blocking here?**

<details><summary>Answer</summary>

A lost TCP packet slows all streams of the connection.

</details>

**8. Which code on exceeding the limit?**

<details><summary>Answer</summary>

`ResourceExhausted`.

</details>

**9. What to measure with?**

<details><summary>Answer</summary>

`ghz`, k6, server metrics.

</details>

**10. What to look at in the results?**

<details><summary>Answer</summary>

p95 and p99, errors, saturation.

</details>

## Cheat sheet

```text
reuse channels; 4 MB receive limit by default
big payloads -> streaming chunks
gzip helps repetitive data only
EnableMultipleHttp2Connections for many concurrent streams
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Performance best practices with gRPC (.NET)](https://learn.microsoft.com/en-us/aspnet/core/grpc/performance)
- [gRPC: Performance best practices](https://grpc.io/docs/guides/performance/)
- [gRPC: Compression](https://grpc.io/docs/guides/compression/)
- [Reliable gRPC services with deadlines and message limits (.NET configuration)](https://learn.microsoft.com/en-us/aspnet/core/grpc/configuration)
