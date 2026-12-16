---
title: "Protocol Buffers"
lang: ru
track: grpc-and-protobuf
kind: module
doc: overview
slug: 02-protobuf-basics
part: 1
levels: [1, 2, 3, 4]
tags: [protobuf, serialization, schema, field-numbers]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Protocol Buffers

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Protocol Buffers** — язык схем и бинарный формат. Поля определяются **номерами**, а не именами; у обычных полей proto3 есть значения по умолчанию, которые не передаются, а `optional`, `oneof`, `repeated` и `map` описывают остальные случаи.

## Ключевые идеи

- Поле — это номер
- Значения по умолчанию не передаются
- `optional` даёт присутствие
- Enum открытые
- Байты не каноничны

## Минимальный пример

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

## Когда это нужно

- **Подходит:** контракты между сервисами, компактное хранение и очереди.
- **Не подходит:** файлы, которые читают и правят люди.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | схема, генерация, типы |
| [2. Продвинутая](advanced.ru.md) | присутствие, oneof, enum, номера |
| [3. Экспертная](expert.ru.md) | байты, well-known types, editions |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: первый сервис](../03-first-service/overview.ru.md)
- [Эволюция схемы](../06-schema-evolution/overview.ru.md)
- [Kafka: protobuf как формат сообщений](../../../kafka/overview.ru.md)
- [Python](../../../python/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
