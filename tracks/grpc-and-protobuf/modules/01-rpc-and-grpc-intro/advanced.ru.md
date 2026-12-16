---
title: "RPC и gRPC: продвинутая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 01-rpc-and-grpc-intro
part: 1
tags: [rpc, grpc, protobuf, http2, rest]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# RPC и gRPC: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Размер сообщения

Одни и те же данные в protobuf и JSON:

`order.proto`:

```protobuf
syntax = "proto3";

message Order {
  int64 id = 1;
  string customer = 2;
  double total = 3;
  bool paid = 4;
}
```

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. order.proto
```

```python
import json
import order_pb2

order = order_pb2.Order(id=1234567, customer="Ann", total=99.5, paid=True)
binary = order.SerializeToString()
text = json.dumps({"id": 1234567, "customer": "Ann", "total": 99.5, "paid": True}, separators=(",", ":"))

print("protobuf", len(binary), binary.hex(" "))
print("json    ", len(text), text)
```

```text
protobuf 20 08 87 ad 4b 12 03 41 6e 6e 19 00 00 00 00 00 e0 58 40 20 01
json     56 {"id":1234567,"customer":"Ann","total":99.5,"paid":true}
```

В protobuf нет имён полей — только их номера и значения. Отсюда компактность и обратная сторона: без схемы байты не прочитать осмысленно.

## gRPC или REST

| Критерий | gRPC | REST + JSON |
|---|---|---|
| контракт | обязателен, `.proto` | по желанию (OpenAPI) |
| формат | бинарный | текстовый |
| транспорт | HTTP/2 | любой HTTP |
| потоки | в обе стороны | нет штатно (SSE, WebSocket отдельно) |
| браузер | только через gRPC-Web или прокси | напрямую |
| отладка | нужны инструменты (`grpcurl`) | `curl`, DevTools |

GraphQL решает другую задачу: клиент сам выбирает поля ответа.

## Где уместен

Вызовы между своими сервисами, потоковые данные, разные языки на клиенте и сервере, жёсткие требования к задержке и трафику. Для публичного API с неизвестными клиентами обычно проще REST.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [gRPC: Introduction](https://grpc.io/docs/what-is-grpc/introduction/)
- [gRPC: Core concepts](https://grpc.io/docs/what-is-grpc/core-concepts/)
- [gRPC over HTTP/2](https://github.com/grpc/grpc/blob/master/doc/PROTOCOL-HTTP2.md)
- [Compare gRPC services with HTTP APIs](https://learn.microsoft.com/en-us/aspnet/core/grpc/comparison)
