---
title: "Alternatives: expert theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: expert
slug: 15-alternatives
part: 3
tags: [protobuf, avro, thrift, flatbuffers, connect, serialization]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35, fastavro, msgpack"
status: draft
updated: 2026-12-16
---

# Alternatives: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## How they evolve

Protobuf and Thrift rely on field numbers. Avro matches the writer's and reader's schemas by names and uses default values; that is why a schema registry is used in streams.

## Zero-copy

FlatBuffers and Cap'n Proto lay data out so that a field is read by offset straight from the buffer. The price is size because of alignment and a less convenient API.

## How to choose

Who the clients are, whether readability is needed, where the data lives (a request or a storage), which languages, what the team already uses. Changing a format is expensive: data and clients live long.

## Reference

| Task | A reasonable choice |
|---|---|
| service to service | gRPC + protobuf |
| a public web API | REST + JSON |
| events in Kafka | Avro or protobuf with a schema registry |
| reading without parsing | FlatBuffers, Cap'n Proto |
| protobuf and simple HTTP clients | Connect or JSON transcoding |

## Gotchas

### Gotcha 1. Choosing by one benchmark

The result depends on the data shape and language.

### Gotcha 2. Avro without the writer's schema

The bytes cannot be read: there are no names or numbers.

### Gotcha 3. "Binary, so protected"

Any format is readable with the schema and often without it; TLS is needed.

## Code review checklist

- [ ] The choice is justified by requirements
- [ ] All consumers are taken into account
- [ ] There is a schema evolution plan
- [ ] Size and speed are measured on your data
- [ ] Compression is considered
- [ ] Tools and debugging are available to the team

## Interview questions

**1. How does Avro differ from protobuf?**

<details><summary>Answer</summary>

No numbers in the data, the writer's schema is needed.

</details>

**2. What is zero-copy?**

<details><summary>Answer</summary>

Reading fields straight from the buffer.

</details>

**3. What is MessagePack?**

<details><summary>Answer</summary>

A binary analogue of JSON.

</details>

**4. What is Thrift?**

<details><summary>Answer</summary>

An RPC and serialization framework from Facebook, now Apache.

</details>

**5. What does Connect give?**

<details><summary>Answer</summary>

A protobuf API over plain HTTP and gRPC compatibility.

</details>

**6. Trick: is protobuf always the most compact?**

<details><summary>Answer</summary>

No, Avro without the schema is smaller, and compression changes the picture.

</details>

**7. Where is a schema registry needed?**

<details><summary>Answer</summary>

In streams with Avro or protobuf.

</details>

**8. When is REST better?**

<details><summary>Answer</summary>

Public and browser clients.

</details>

**9. What matters more than size?**

<details><summary>Answer</summary>

Evolution, tooling, ecosystem.

</details>

**10. Can they be mixed?**

<details><summary>Answer</summary>

Yes: gRPC inside, REST outside.

</details>

## Cheat sheet

```text
protobuf: numbers in data; avro: writer schema needed
flatbuffers/capnp: read without parsing
connect: protobuf APIs over plain HTTP, gRPC compatible
measure on your data
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Apache Avro specification](https://avro.apache.org/docs/current/specification/)
- [Apache Thrift](https://thrift.apache.org/docs/)
- [FlatBuffers](https://flatbuffers.dev/)
- [Cap'n Proto](https://capnproto.org/)
- [Connect protocol](https://connectrpc.com/docs/protocol/)
- [MessagePack](https://msgpack.org/)
