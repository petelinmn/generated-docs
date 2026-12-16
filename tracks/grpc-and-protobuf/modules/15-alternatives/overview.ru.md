---
title: "Альтернативы"
lang: ru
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

# Альтернативы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Protobuf и gRPC — не единственный выбор: **Avro** удобен в конвейерах данных, **FlatBuffers** и **Cap'n Proto** читают без разбора, **Thrift** — ранний аналог, **Connect** сохраняет protobuf, но работает и поверх обычного HTTP.

## Ключевые идеи

- Формат выбирают по задаче
- Имена в данных дорого стоят
- Avro нужна схема
- Connect — мост к HTTP
- Измеряйте на своих данных

## Минимальный пример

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

## Когда это нужно

- **Менять формат:** когда требования не выполняются и это измерено.
- **Не менять:** ради моды или чужого бенчмарка.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | размеры на одних данных |
| [2. Продвинутая](advanced.ru.md) | сравнение форматов и Connect |
| [3. Экспертная](expert.ru.md) | эволюция, zero-copy, выбор |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Формат на проводе](../11-wire-format/overview.ru.md)
- [Kafka: Avro и Schema Registry](../../../kafka/overview.ru.md)
- [ClickHouse: колоночное хранение](../../../clickhouse/overview.ru.md)
- [Архитектура и system design](../../../system-design/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
