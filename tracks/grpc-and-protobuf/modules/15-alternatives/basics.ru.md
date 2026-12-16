---
title: "Альтернативы: базовая теория"
lang: ru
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

# Альтернативы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Protocol Buffers](../02-protobuf-basics/overview.ru.md), [RPC и gRPC](../01-rpc-and-grpc-intro/overview.ru.md) · **Время:** ~2 ч

Модуль сравнивает форматы и фреймворки. Вывод скопирован из запуска: .NET SDK 11 с `Grpc.AspNetCore` 2.85 и `Grpc.Tools`, Python с `grpcio` 1.86 и `protobuf` 7.37 (protoc 35.1). Серверы слушают свободный порт на loopback.

## Размер на одних данных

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

1000 одинаковых по структуре записей; `formats.py`:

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

- JSON и MessagePack повторяют имена полей в каждой записи.
- Protobuf заменяет имена номерами.
- Avro не пишет и номеров: читателю нужна схема писателя; в файле она хранится один раз.

Это размеры без сжатия и для одной формы данных: выводы о скорости отсюда не следуют.

## Что запомнить

- Формат выбирают по задаче
- Имена в данных дорого стоят
- Avro нужна схема
- Connect — мост к HTTP
- Измеряйте на своих данных

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Apache Avro specification](https://avro.apache.org/docs/current/specification/)
- [Apache Thrift](https://thrift.apache.org/docs/)
- [FlatBuffers](https://flatbuffers.dev/)
- [Cap'n Proto](https://capnproto.org/)
- [Connect protocol](https://connectrpc.com/docs/protocol/)
- [MessagePack](https://msgpack.org/)
