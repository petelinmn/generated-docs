---
title: "03 · Контракты и эволюция: базовая теория"
lang: ru
track: go-microservices
kind: module
doc: basics
slug: 03-contracts
part: 1
tags: [go, microservices, api-contract, schema-evolution, protobuf, openapi]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 03 · Контракты и эволюция: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [gRPC](../02-grpc/overview.ru.md), [эволюция схем protobuf](../../../grpc-and-protobuf/modules/06-schema-evolution/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Команда заказов переименовала поле, выпустила версию в пятницу, и склад перестал резервировать чай. Сборка прошла, тесты каждой команды зелёные: ошибка живёт **между** сервисами. К концу модуля читатель умеет:

- отличать безопасное изменение от опасного;
- поставить автоматическую проверку;
- менять контракт в несколько шагов.

## Модель: расписание автобусов

Расписание напечатано и висит у тысяч людей дома. Добавить рейс можно: старое расписание останется верным. Убрать рейс в 9:00 нельзя просто так: кто-то придёт на остановку. Сначала объявляют, что рейс исчезнет, ждут, пока все возьмут новое расписание, и только потом отменяют.

```mermaid
flowchart LR
  A["добавить новое"] --> B["перевести всех"] --> C["убедиться: старым не пользуются"] --> D["убрать старое"]
```

## Две стороны совместимости

Во время выпуска старые и новые копии работают вместе, поэтому нужны обе:

- **обратная**: новый код читает старые сообщения;
- **прямая**: старый код читает новые сообщения.

| Изменение | Protobuf | JSON |
|---|---|---|
| добавить поле | ✅ | ✅, если читатель терпит незнакомое |
| удалить поле | ⚠️ занять номер (`reserved`) | ❌, если его читают |
| переименовать | ✅ в двоичном виде, ❌ в JSON | ❌ |
| сменить тип | ❌ почти всегда | ❌ |
| сменить номер | ❌ | — |
| новое обязательное поле в запросе | ❌ | ❌ |
| новое значение перечисления | ⚠️ читатель должен ждать незнакомого | ⚠️ |

## Проверка инструментом

Сохранённый слепок выпущенной версии есть в [обзоре](overview.ru.md): `v1.binpb`. Настройка проверки:

`buf.yaml`:

```yaml
version: v2
modules:
  - path: proto
breaking:
  use: [WIRE_JSON]
```

Теперь неудачная попытка: тип номера сменили, `sku` удалили, `count` переименовали.

`broken.proto`:

```protobuf
syntax = "proto3";
package shop.orders.v1;
option go_package = "shop/gen/orders/v1;ordersv1";

message OrderCreated {
  string number = 1; // was int64
  int32 quantity = 3; // was count
}
```

```bash
cp broken.proto proto/shop/orders/v1/orders.proto
buf breaking --against v1.binpb || echo "exit code $?"
```

```text
proto/shop/orders/v1/orders.proto:5:1:Previously present field "2" with name "sku" on message "OrderCreated" was deleted without reserving the name "sku".
proto/shop/orders/v1/orders.proto:5:1:Previously present field "2" with name "sku" on message "OrderCreated" was deleted without reserving the number "2".
proto/shop/orders/v1/orders.proto:6:3:Field "1" with name "number" on message "OrderCreated" changed type from "int64" to "string".
proto/shop/orders/v1/orders.proto:7:3:Field "3" with name "quantity" on message "OrderCreated" changed option "json_name" from "count" to "quantity".
proto/shop/orders/v1/orders.proto:7:9:Field "3" on message "OrderCreated" changed name from "count" to "quantity".
exit code 100
```

Каждая строка — поломка у соседа:

- `sku` исчез, а номер 2 свободен: кто-нибудь займёт его другим полем, и старые сообщения прочтутся неверно.
- `int64` → `string`: старые данные не разобрать.
- `count` → `quantity`: в двоичном виде всё хорошо, но в JSON имя другое. Правило `WIRE_JSON` проверяет оба вида.

Код выхода не ноль — CI остановит слияние. Сравнивают с главной веткой: `buf breaking --against '.git#branch=main'`.

## Удалить правильно

`reserved.proto`:

```protobuf
syntax = "proto3";
package shop.orders.v1;
option go_package = "shop/gen/orders/v1;ordersv1";

message OrderCreated {
  reserved 2;
  reserved "sku";
  int64 number = 1;
  int32 count = 3;
}
```

```bash
cp reserved.proto proto/shop/orders/v1/orders.proto
buf breaking --against v1.binpb && echo "compatible on the wire"
```

```text
compatible on the wire
```

`reserved` навсегда запрещает номер и имя. Инструмент доволен, но он не знает, **читает** ли кто-то `sku`. Это выясняют отдельно: по метрикам, по коду соседей, вопросом в общем канале.

## Когда использовать

| Инструмент | Для чего |
|---|---|
| `buf breaking` | protobuf |
| `oasdiff` | OpenAPI |
| реестр схем ([Kafka](../../../kafka/modules/06-schemas-and-serialization/overview.ru.md)) | события Avro, Protobuf, JSON Schema |
| [контрактные тесты](../10-testing/overview.ru.md) | смысл, а не только форма |

**Не подходит:** проверка формы не заметит, что `price` вместо рублей стал копейками. Для этого — новое поле и тесты.

## Попробуйте сами

<details>
<summary>Замените в `buf.yaml` правило на `WIRE` и проверьте переименование `count`.</summary>


Жалобы на имя исчезнут: двоичному виду оно безразлично. Если кто-то читает JSON, защита пропала.


</details>

<details>
<summary>Добавьте поле с номером 2 и типом `string` вместо удалённого `sku`.</summary>


`buf` пожалуется на другое имя поля с тем же номером. Без проверки старые сообщения показали бы артикул в чужом поле.


</details>

## Ошибки новичка

- ❌ «Мы всех предупредили» → ✅ проверка в CI.
- ❌ Переиспользовать номер поля → ✅ `reserved`.
- ❌ Изменить смысл поля → ✅ новое поле с новым именем.
- ❌ Выпустить все сервисы разом → ✅ изменения, которые этого не требуют.

## Итоги

- Добавляйте; не удаляйте и не переименовывайте без подготовки.
- Совместимость проверяет машина, использование — люди.
- Удаление — последний шаг из четырёх.

**Дальше:** не всем соседям нужен ответ сразу — [модуль 04](../04-messaging/overview.ru.md).

## Связанные материалы

- [gRPC](../02-grpc/overview.ru.md)
- [Брокеры сообщений](../04-messaging/overview.ru.md)
- [Версии и эволюция микросервисов](../../../microservices/modules/15-versioning-and-evolution/overview.ru.md)
- [Эволюция схем protobuf](../../../grpc-and-protobuf/modules/06-schema-evolution/overview.ru.md)

## Источники

- [Buf: breaking change detection](https://buf.build/docs/breaking/)
- [Protocol Buffers: updating a message type](https://protobuf.dev/programming-guides/proto3/#updating)
- [oasdiff](https://github.com/oasdiff/oasdiff)
