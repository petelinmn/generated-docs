---
title: "Alternatives: basics"
lang: en
track: grpc-and-protobuf
kind: module
doc: basics
slug: 15-alternatives
part: 3
tags: [protobuf, avro, thrift, flatbuffers, connect, serialization]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35, fastavro, msgpack"
status: draft
updated: 2026-12-16
---

# Alternatives: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Protocol Buffers](../02-protobuf-basics/overview.en.md), [RPC and gRPC](../01-rpc-and-grpc-intro/overview.en.md) · **Time:** ~2 h

The module compares formats and frameworks. The output is copied from a run: .NET SDK 11 with `Grpc.AspNetCore` 2.85 and `Grpc.Tools`, Python with `grpcio` 1.86 and `protobuf` 7.37 (protoc 35.1). Servers listen on a free loopback port.

## Size on the same data

`reading.proto`:

```protobuf
syntax = "proto3";
package iot.v1;

message Reading {
  string sensor = 1;
  int64 timestamp = 2;
  double value = 3;
}

message Batch { repeated Reading readings = 1; }
```

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. reading.proto
```

1000 records of one structure; `formats.py`:

```python
import io
import json

import fastavro
import msgpack

import reading_pb2

rows = [{"sensor": f"room-{i % 3}", "timestamp": 1_760_000_000 + i, "value": 20.5} for i in range(1000)]

schema = fastavro.parse_schema({"type": "record", "name": "Reading", "fields": [
    {"name": "sensor", "type": "string"},
    {"name": "timestamp", "type": "long"},
    {"name": "value", "type": "double"}]})
plain, container = io.BytesIO(), io.BytesIO()
for row in rows:
    fastavro.schemaless_writer(plain, schema, row)
fastavro.writer(container, schema, rows)

sizes = {
    "JSON": len(json.dumps(rows, separators=(",", ":")).encode()),
    "MessagePack": len(msgpack.packb(rows)),
    "Protocol Buffers": len(reading_pb2.Batch(readings=rows).SerializeToString()),
    "Avro, values only": len(plain.getvalue()),
    "Avro, file with schema": len(container.getvalue()),
}
for name, size in sizes.items():
    print(f"{name:24}{size:7}")
```

```text
JSON                      56001
MessagePack               45003
Protocol Buffers          25000
Avro, values only         20000
Avro, file with schema    20256
```

- JSON and MessagePack repeat field names in every record.
- Protobuf replaces names with numbers.
- Avro writes no numbers either: the reader needs the writer's schema; in a file it is stored once.

These are sizes without compression and for one data shape: no conclusions about speed follow.

## What to remember

- The format is chosen by the task
- Names in data cost a lot
- Avro needs the schema
- Connect is a bridge to HTTP
- Measure on your data

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Apache Avro specification](https://avro.apache.org/docs/current/specification/)
- [Apache Thrift](https://thrift.apache.org/docs/)
- [FlatBuffers](https://flatbuffers.dev/)
- [Cap'n Proto](https://capnproto.org/)
- [Connect protocol](https://connectrpc.com/docs/protocol/)
- [MessagePack](https://msgpack.org/)
