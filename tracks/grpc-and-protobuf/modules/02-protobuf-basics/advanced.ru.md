---
title: "Protocol Buffers: продвинутая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 02-protobuf-basics
part: 1
tags: [protobuf, serialization, schema, field-numbers]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Protocol Buffers: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Значения по умолчанию и присутствие

```python
import shop_pb2

empty = shop_pb2.Order()
print(repr(empty.id), empty.status, list(empty.items))
print("bytes:", empty.SerializeToString())

zero = shop_pb2.Order(id=0, comment="")
print("bytes:", zero.SerializeToString())        # only the optional field is written
print(zero.HasField("comment"), empty.HasField("comment"))
try:
    empty.HasField("id")
except ValueError as error:
    print(error)
```

```text
0 0 []
bytes: b''
bytes: b'*\x00'
True False
Field shop.v1.Order.id does not have presence.
```

Обычное поле proto3 не отличает «не задано» от нуля или пустой строки. Если отличие важно, пишите `optional` (или используйте вложенное сообщение).

## oneof

```python
import shop_pb2

order = shop_pb2.Order()
order.card_token = "tok_1"
print(order.WhichOneof("payment"))
order.invoice_number = "INV-5"                   # clears card_token
print(order.WhichOneof("payment"), repr(order.card_token))
```

```text
card_token
invoice_number ''
```

Из полей `oneof` задано не больше одного.

## Ошибки типов и enum

```python
import shop_pb2

order = shop_pb2.Order(status=42)                # an unknown number is accepted: proto3 enums are open
print(order.status)
try:
    order.id = "7"
except TypeError as error:
    print(type(error).__name__)
try:
    order.items.add(quantity=-1)
except ValueError as error:
    print(type(error).__name__)
```

```text
42
TypeError
ValueError
```

Неизвестный номер enum сохраняется: так новый отправитель не ломает старого получателя. Поэтому код обязан иметь ветку «неизвестное значение».

## Номера полей

- номера 1–15 занимают один байт тега — отдавайте их частым полям;
- номер после публикации не меняют и не переиспользуют;
- диапазон 19000–19999 зарезервирован реализацией.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Language Guide (proto3)](https://protobuf.dev/programming-guides/proto3/)
- [Field presence](https://protobuf.dev/programming-guides/field_presence/)
- [Proto best practices](https://protobuf.dev/best-practices/dos-donts/)
- [ProtoJSON format](https://protobuf.dev/programming-guides/json/)
- [Python generated code guide](https://protobuf.dev/reference/python/python-generated/)
