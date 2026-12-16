---
title: "Alternatives: advanced theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 15-alternatives
part: 3
tags: [protobuf, avro, thrift, flatbuffers, connect, serialization]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35, fastavro, msgpack"
status: draft
updated: 2026-12-16
---

# Alternatives: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Comparing formats

| Format | Schema | Feature | Strong in |
|---|---|---|---|
| JSON | optional | human readable | public APIs |
| MessagePack | optional | binary JSON | cache, simple exchange |
| Protocol Buffers | required | field numbers | RPC between services |
| Avro | needed on reading | schema next to the data or in a registry | data pipelines |
| Thrift | required | own RPC and formats | existing systems |
| FlatBuffers, Cap'n Proto | required | access without unpacking | games, low latency |

> ⚠️ Verify: Thrift, FlatBuffers, Cap'n Proto and Connect were not run here; the descriptions follow the documentation.

## Connect

Connect uses the same `.proto` and can speak the Connect, gRPC and gRPC-Web protocols. A unary Connect call is an ordinary POST with JSON or protobuf and can be made with `curl`. .NET is not among the main libraries of the project.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Apache Avro specification](https://avro.apache.org/docs/current/specification/)
- [Apache Thrift](https://thrift.apache.org/docs/)
- [FlatBuffers](https://flatbuffers.dev/)
- [Cap'n Proto](https://capnproto.org/)
- [Connect protocol](https://connectrpc.com/docs/protocol/)
- [MessagePack](https://msgpack.org/)
