---
title: "Protocol Buffers: базовая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: basics
slug: 02-protobuf-basics
part: 1
tags: [protobuf, serialization, schema, field-numbers]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Protocol Buffers: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [RPC и gRPC](../01-rpc-and-grpc-intro/overview.ru.md) · **Время:** ~2 ч

Модуль о том, как описывать сообщения и как ведут себя сгенерированные классы. Вывод скопирован из запуска: .NET SDK 11 с `Grpc.AspNetCore` 2.85 и `Grpc.Tools`, Python с `grpcio` 1.86 и `protobuf` 7.37 (protoc 35.1). Серверы слушают свободный порт на loopback.

## Схема

`shop.proto`:

```protobuf
syntax = "proto3";

package shop.v1;

enum Status {
  STATUS_UNSPECIFIED = 0;   // the zero value is the default
  STATUS_NEW = 1;
  STATUS_PAID = 2;
}

message Item {
  string sku = 1;
  uint32 quantity = 2;
}

message Order {
  int64 id = 1;
  Status status = 2;
  repeated Item items = 3;
  map<string, string> labels = 4;
  optional string comment = 5;
  oneof payment {
    string card_token = 6;
    string invoice_number = 7;
  }
}
```

## Генерация и сериализация

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. shop.proto
```

```python
from google.protobuf import json_format
import shop_pb2

order = shop_pb2.Order(id=7, status=shop_pb2.STATUS_PAID, labels={"source": "web"})
order.items.add(sku="tea", quantity=2)

data = order.SerializeToString()
copy = shop_pb2.Order.FromString(data)
print(len(data), "bytes")
print(copy, end="")
print(json_format.MessageToJson(copy, indent=None))
```

```text
28 bytes
id: 7
status: STATUS_PAID
items {
  sku: "tea"
  quantity: 2
}
labels {
  key: "source"
  value: "web"
}
{"id": "7", "status": "STATUS_PAID", "items": [{"sku": "tea", "quantity": 2}], "labels": {"source": "web"}}
```

В JSON-представлении `int64` — строка, а enum — имя значения.

## Типы

| Тип | Примеры |
|---|---|
| целые | `int32`, `int64`, `uint32`, `sint32`, `fixed64` |
| дробные | `float`, `double` |
| прочие скаляры | `bool`, `string` (UTF-8), `bytes` |
| составные | `message`, `enum`, `repeated`, `map`, `oneof` |

## Что запомнить

- Поле — это номер
- Значения по умолчанию не передаются
- `optional` даёт присутствие
- Enum открытые
- Байты не каноничны

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Language Guide (proto3)](https://protobuf.dev/programming-guides/proto3/)
- [Field presence](https://protobuf.dev/programming-guides/field_presence/)
- [Proto best practices](https://protobuf.dev/best-practices/dos-donts/)
- [ProtoJSON format](https://protobuf.dev/programming-guides/json/)
- [Python generated code guide](https://protobuf.dev/reference/python/python-generated/)
