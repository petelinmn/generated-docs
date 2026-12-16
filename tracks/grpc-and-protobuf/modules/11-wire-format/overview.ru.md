---
title: "Формат на проводе"
lang: ru
track: grpc-and-protobuf
kind: module
doc: overview
slug: 11-wire-format
part: 3
levels: [1, 2, 3, 4]
tags: [protobuf, wire-format, varint, zigzag, http2, framing]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Формат на проводе

🌐 **Русский** · [English](overview.en.md)

## Коротко

Сообщение protobuf — это записи «тег + значение», где числа кодируются **varint**. gRPC добавляет к каждому сообщению 5-байтовый префикс и передаёт его в кадрах **HTTP/2**.

## Ключевые идеи

- Имён в байтах нет
- Числа переменной длины
- Отрицательные — `sint`
- 5 байт префикса на сообщение
- Статус — в trailers

## Минимальный пример

```python
import wire_pb2


def varint(n):
    out = bytearray()
    while True:
        byte, n = n & 0x7F, n >> 7
        out.append(byte | (0x80 if n else 0))     # high bit: "more bytes follow"
        if not n:
            return bytes(out)


def zigzag(n):
    return (n << 1) ^ (n >> 31)                   # small negatives become small positives


print("150      ->", varint(150).hex(" "))
tag = lambda field, wire_type: varint(field << 3 | wire_type)
mine = tag(1, 0) + varint(150) + tag(2, 2) + varint(2) + b"hi" + tag(3, 0) + varint(zigzag(-1))
real = wire_pb2.Sample(a=150, b="hi", c=-1).SerializeToString()
print("by hand :", mine.hex(" "))
print("protobuf:", real.hex(" "))
print("int32 -1:", len(wire_pb2.Sample(d=-1).SerializeToString()), "bytes")
print("sint32 -1:", len(wire_pb2.Sample(c=-1).SerializeToString()), "bytes")
print("packed  :", wire_pb2.Sample(e=[1, 2, 300]).SerializeToString().hex(" "))
```

```text
150      -> 96 01
by hand : 08 96 01 12 02 68 69 18 01
protobuf: 08 96 01 12 02 68 69 18 01
int32 -1: 11 bytes
sint32 -1: 2 bytes
packed  : 2a 04 01 02 ac 02
```

## Когда это нужно

- **Полезно:** отладка, оценка размеров, выбор типов.
- **Не нужно:** для обычной разработки сервисов.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | varint, теги, ZigZag вручную |
| [2. Продвинутая](advanced.ru.md) | кадры HTTP/2 через прокси |
| [3. Экспертная](expert.ru.md) | типы на проводе, HPACK |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: производительность](../12-performance/overview.ru.md)
- [Эволюция схемы](../06-schema-evolution/overview.ru.md)
- [Сети: HTTP/2](../../../networks/overview.ru.md)
- [Архитектура компьютера: представление чисел](../../../computer-architecture/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
