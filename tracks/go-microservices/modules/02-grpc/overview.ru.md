---
title: "02 · gRPC"
lang: ru
track: go-microservices
kind: module
doc: overview
slug: 02-grpc
part: 1
levels: [1, 2, 3, 4]
tags: [go, microservices, grpc, protobuf, deadline]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 02 · gRPC

🌐 **Русский** · [English](overview.en.md)

> В gRPC сервисы договариваются файлом `.proto`, а код клиента и сервера по нему пишет генератор.

## Коротко

Модуль учит склад отвечать сервису заказов по gRPC: контракт, сервер, клиент, коды ошибок и сроки.

## Ключевые идеи

- Контракт — первичен, код Go — его следствие.
- Вызов выглядит как функция, но это сеть: у каждого вызова есть срок.
- Ошибка — это код (`NotFound`, `FailedPrecondition`) и текст; решают по коду.
- Одно соединение обслуживает много вызовов сразу.

## Минимальный пример

Контракт склада:

`proto/shop/stock/v1/stock.proto`:

```protobuf
syntax = "proto3";
package shop.stock.v1;
option go_package = "shop/gen/stock/v1;stockv1";

service StockService {
  rpc Reserve(ReserveRequest) returns (ReserveResponse);
  rpc Watch(WatchRequest) returns (stream WatchResponse);
}

message ReserveRequest {
  string order_id = 1;
  string sku = 2;
  int32 count = 3;
}
message ReserveResponse { int32 left = 1; }

message WatchRequest { string sku = 1; }
message WatchResponse { int32 left = 1; }
```

Сервер и клиент — в [базовой теории](basics.ru.md).

## Когда применять и когда нет

| Ситуация | Что выбрать |
|---|---|
| сервис ↔ сервис | gRPC |
| браузер, чужие клиенты | [HTTP и JSON](../../../rest/overview.ru.md) |
| ответ не нужен сейчас | [сообщения](../04-messaging/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | контракт, генерация, сервер и клиент, коды и дедлайны |
| [2. Продвинутая теория](advanced.ru.md) | потоки, перехватчики, подробности ошибок |
| [3. Экспертная теория](expert.ru.md) | балансировка, соединения, лимиты, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-microservices 02-grpc level 5` |
| 6. Тесты | пока не создан — `/learn go-microservices 02-grpc level 6` |

## Связанные материалы

- [Каркас сервиса](../01-service-skeleton/overview.ru.md)
- [Контракты и эволюция](../03-contracts/overview.ru.md)
- [gRPC и Protocol Buffers](../../../grpc-and-protobuf/overview.ru.md)
- [Общение микросервисов](../../../microservices/modules/03-communication/overview.ru.md)
