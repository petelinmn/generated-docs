---
title: "Alternatives"
lang: en
track: grpc-and-protobuf
kind: module
doc: overview
slug: 15-alternatives
part: 3
levels: [1, 2, 3, 4]
tags: [protobuf, avro, thrift, flatbuffers, connect, serialization]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35, fastavro, msgpack"
status: draft
updated: 2026-12-16
---

# Alternatives

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Protobuf and gRPC are not the only choice: **Avro** is handy in data pipelines, **FlatBuffers** and **Cap'n Proto** read without parsing, **Thrift** is an earlier analogue, **Connect** keeps protobuf but also works over plain HTTP.

## Key ideas

- The format is chosen by the task
- Names in data cost a lot
- Avro needs the schema
- Connect is a bridge to HTTP
- Measure on your data

## Minimal example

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

## When you need this

- **Change the format:** when requirements are not met and it is measured.
- **Do not change:** for fashion or someone else's benchmark.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | sizes on the same data |
| [2. Advanced](advanced.en.md) | comparing formats and Connect |
| [3. Expert](expert.en.md) | evolution, zero-copy, the choice |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [The wire format](../11-wire-format/overview.en.md)
- [Kafka: Avro and Schema Registry](../../../kafka/overview.en.md)
- [ClickHouse: columnar storage](../../../clickhouse/overview.en.md)
- [Architecture and system design](../../../system-design/overview.en.md)
- [Track glossary](../../glossary.en.md)
