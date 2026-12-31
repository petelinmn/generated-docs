---
title: "gRPC and Protocol Buffers"
lang: en
track: grpc-and-protobuf
kind: track
doc: overview
slug: grpc-and-protobuf
tags: [grpc, protobuf, rpc, http2, api]
versions: "gRPC, Protocol Buffers, .NET 11"
default_level: 4
status: draft
updated: 2026-12-28
---

# gRPC and Protocol Buffers

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

gRPC is a remote procedure call (RPC) framework on top of HTTP/2, and Protocol Buffers (protobuf) is a compact binary format and schema language. The contract is written in `.proto` and clients and servers in many languages are generated from it. The track goes from the first service to streaming, security, load balancing and the wire format.

**Prerequisites:** [C#](../csharp/overview.en.md) or [Python](../python/overview.en.md), networking basics ([networks](../networks/overview.en.md): HTTP, TLS).

## Environment

| What | Tool |
|---|---|
| Example languages | C# (.NET 11, `Grpc.AspNetCore`), Python (`grpcio`) |
| Tools | `protoc`, `buf`, `grpcurl` |
| Module code | levels 1–4 without `code/`; examples inside the documents |

## Roadmap

Modules are generated at detail level **4** by default (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · RPC and gRPC](modules/01-rpc-and-grpc-intro/overview.en.md) — why it exists, comparison with REST and GraphQL, HTTP/2
- [02 · Protocol Buffers](modules/02-protobuf-basics/overview.en.md) — `.proto`, types, field numbers, encoding
- [03 · The first service](modules/03-first-service/overview.en.md) — a unary call in C#, a client in C# and Python
- [04 · Streaming](modules/04-streaming/overview.en.md) — server, client and bidirectional
- [05 · Errors and deadlines](modules/05-errors-and-deadlines/overview.en.md) — status codes, the rich error model, deadlines, cancellation

### Part 2. Advanced topics

- [06 · Schema evolution](modules/06-schema-evolution/overview.en.md) — compatibility, `reserved`, `oneof`, `optional`, editions
- [07 · Metadata and interceptors](modules/07-metadata-and-interceptors/overview.en.md) — authorization, logging, tracing
- [08 · Security](modules/08-security/overview.en.md) — TLS and mTLS, tokens, authorization
- [09 · Retries and resilience](modules/09-retries-and-resilience/overview.en.md) — retry policy, hedging, health checking
- [10 · Load balancing and proxies](modules/10-load-balancing-and-proxies/overview.en.md) — L4 and L7, Envoy, gRPC-Web, JSON transcoding

### Part 3. Expert topics

- [11 · The wire format](modules/11-wire-format/overview.en.md) — varint, zigzag, lengths, HTTP/2 frames
- [12 · Performance](modules/12-performance/overview.en.md) — channels, connections, compression, message sizes
- [13 · Testing and tooling](modules/13-testing-and-tooling/overview.en.md) — `grpcurl`, reflection, `buf`: lint and breaking-change checks
- [14 · API design](modules/14-api-design/overview.en.md) — Google API guidelines, pagination, long-running operations, versions
- [15 · Alternatives](modules/15-alternatives/overview.en.md) — Thrift, Avro, FlatBuffers, Cap'n Proto, Connect

## Related tracks

- [ASP.NET Core](../aspnet-core/overview.en.md) — hosting gRPC services
- [Networks](../networks/overview.en.md) — HTTP/2 and TLS
- [System design](../system-design/overview.en.md) — APIs and microservices
- [Kafka](../kafka/overview.en.md) — protobuf as a message format
- [Kubernetes](../kubernetes/overview.en.md) — gRPC load balancing in a cluster
- [Distributed systems](../distributed-systems/overview.en.md) — RPC, timeouts and retries
- [Application security](../application-security/overview.en.md) — API security
- [Testing](../testing/overview.en.md)
- [Glossary](glossary.en.md) — short explanations of the track terms
- [Observability](../observability/overview.en.md)
- [REST API](../rest/overview.en.md)
- [Go: microservices](../go-microservices/overview.en.md)
- Comparing styles: [REST API · Design review and alternatives](../rest/modules/14-design-review/overview.en.md)

## Sources

- [gRPC: Introduction](https://grpc.io/docs/what-is-grpc/introduction/)
- [Protocol Buffers: Language Guide (proto3)](https://protobuf.dev/programming-guides/proto3/)
- [gRPC on .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/)
