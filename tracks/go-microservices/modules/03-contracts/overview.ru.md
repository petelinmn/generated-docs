---
title: "03 · Контракты и эволюция"
lang: ru
track: go-microservices
kind: module
doc: overview
slug: 03-contracts
part: 1
levels: [1, 2, 3, 4]
tags: [go, microservices, api-contract, schema-evolution, protobuf, openapi]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 03 · Контракты и эволюция

🌐 **Русский** · [English](overview.en.md)

> Соседей нельзя обновить одновременно. Поэтому контракт меняют так, чтобы старая и новая версии понимали друг друга.

## Коротко

Модуль о том, какие изменения контракта безопасны, как поручить проверку инструменту и что делать, когда безопасно не получается.

## Ключевые идеи

- Добавить поле можно, удалить или переименовать — ломает соседей.
- В protobuf важен номер поля, в JSON — имя.
- Проверка совместимости — шаг CI: `buf breaking`, `oasdiff`.
- Большая перемена — это две версии рядом, а не одна замена.

## Минимальный пример

Первая версия события:

`proto/shop/orders/v1/orders.proto`:

```protobuf
syntax = "proto3";
package shop.orders.v1;
option go_package = "shop/gen/orders/v1;ordersv1";

message OrderCreated {
  int64 number = 1;
  string sku = 2;
  int32 count = 3;
}
```

```bash
buf build -o v1.binpb && echo "saved the released contract"
```

```text
saved the released contract
```

Добавили город:

`next.proto`:

```protobuf
syntax = "proto3";
package shop.orders.v1;
option go_package = "shop/gen/orders/v1;ordersv1";

message OrderCreated {
  int64 number = 1;
  string sku = 2;
  int32 count = 3;
  string city = 4; // new
}
```

```bash
cp next.proto proto/shop/orders/v1/orders.proto
buf breaking --against v1.binpb && echo "compatible"
```

```text
compatible
```

## Когда применять и когда нет

| Ситуация | Что делать |
|---|---|
| сервисы выпускаются отдельно | проверка в CI обязательна |
| события хранятся месяцами | старые версии читаются вечно |
| одна программа, одна команда | компилятор и тесты |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | какие изменения безопасны, проверка `buf breaking` |
| [2. Продвинутая теория](advanced.ru.md) | JSON и нулевые значения, версии событий, OpenAPI |
| [3. Экспертная теория](expert.ru.md) | неизвестные поля, перечисления, порядок выпуска, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-microservices 03-contracts level 5` |
| 6. Тесты | пока не создан — `/learn go-microservices 03-contracts level 6` |

## Связанные материалы

- [gRPC](../02-grpc/overview.ru.md)
- [Брокеры сообщений](../04-messaging/overview.ru.md)
- [Версии и эволюция микросервисов](../../../microservices/modules/15-versioning-and-evolution/overview.ru.md)
- [Эволюция схем protobuf](../../../grpc-and-protobuf/modules/06-schema-evolution/overview.ru.md)
