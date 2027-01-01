---
title: "03 · Контракты и эволюция: экспертная теория"
lang: ru
track: go-microservices
kind: module
doc: expert
slug: 03-contracts
part: 1
tags: [go, microservices, api-contract, schema-evolution, protobuf, openapi]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 03 · Контракты и эволюция: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Незнакомое в protobuf сохраняется

`proto/shop/orders/v1/orders.proto`:

```protobuf
syntax = "proto3";
package shop.orders.v1;
option go_package = "shop/gen/orders/v1;ordersv1";

message OrderV1 { int64 number = 1; }
message OrderV2 { int64 number = 1; string city = 2; Status status = 3; }
enum Status { STATUS_UNSPECIFIED = 0; STATUS_PAID = 1; STATUS_GIFT = 2; }
```

`cmd/main.go`:

```go
package main

import (
	"fmt"

	"google.golang.org/protobuf/encoding/protojson"
	"google.golang.org/protobuf/proto"

	ordersv1 "shop/gen/orders/v1"
)

func main() {
	sent, _ := proto.Marshal(&ordersv1.OrderV2{Number: 1001, City: "Omsk", Status: ordersv1.Status_STATUS_GIFT})

	var old ordersv1.OrderV1 // an old service knows only the number
	fmt.Println(proto.Unmarshal(sent, &old), old.GetNumber(), "unknown bytes:", len(old.ProtoReflect().GetUnknown()))

	passed, _ := proto.Marshal(&old) // and passes the message on
	var again ordersv1.OrderV2
	proto.Unmarshal(passed, &again)
	fmt.Println("city survived:", again.GetCity(), again.GetStatus())

	text, _ := protojson.Marshal(&old)
	fmt.Println("through JSON:", string(text))
}
```

```bash
buf generate
go run ./cmd
```

```text
<nil> 1001 unknown bytes: 8
city survived: Omsk STATUS_GIFT
through JSON: {"number":"1001"}
```

Старый сервис знает только номер. Остальные 8 байт он сохранил в «неизвестных полях» и отдал дальше: город и статус уцелели. Но стоит пройти через JSON — и они пропали. Поэтому посредник не должен переводить protobuf в JSON и обратно.

Тут же видно: `int64` в JSON — строка `"1001"`. JavaScript не хранит большие целые точно, и `protojson` защищает от этого.

## Перечисления

Новое значение — скрытая поломка. Старый читатель получит число 2, которого не знает: `switch` без `default` молча ничего не сделает.

- Первое значение — `…_UNSPECIFIED = 0`: «не прислали».
- В `switch` есть `default` с понятным поведением: чаще всего — отложить сообщение.
- Сначала обновляют читателей, потом отправитель начинает слать новое значение.

## Порядок выпуска

| Изменение | Кто первый | Почему |
|---|---|---|
| новое поле в ответе | сервер | клиенты его пропустят |
| новое необязательное поле в запросе | сервер | клиенту есть куда слать |
| новое обязательное поле | никогда сразу | сначала необязательное, потом проверка |
| новое значение перечисления | читатели | иначе встретят незнакомое |
| удаление поля из ответа | клиенты | пока читают — нельзя |
| откат | предыдущая версия должна читать уже записанное | проверьте до выпуска |

Последняя строка — самая забытая: новая версия записала в базу или брокер новую форму, выпуск откатили, и старый код её не понимает.

## Справочник правил buf

| Группа | Что запрещает |
|---|---|
| `FILE` (по умолчанию) | всё, что ломает сгенерированный код, даже перенос в другой файл |
| `PACKAGE` | то же в пределах пакета |
| `WIRE_JSON` | поломки двоичного вида и JSON |
| `WIRE` | только двоичного вида |

`FILE` нужен, если сгенерированный код раздаёте соседям. `WIRE_JSON` — минимум для сервисов.

## Где хранить контракты

| Место | Плюс | Минус |
|---|---|---|
| в репозитории сервера | рядом с кодом, одно слияние | соседи копируют или тянут модуль |
| отдельный репозиторий | всё видно, общие правила | два слияния на одно изменение |
| реестр (BSR, Apicurio) | версии, проверка на входе | ещё одна система |

Для Go удобен первый способ: сервер публикует пакет `gen` как модуль с версией, сосед делает `go get`.

## Подвохи

- **Семантическая поломка:** поле то же, а смысл другой. Инструмент молчит.
- **Ужесточение проверки** — тоже поломка: вчера принимали 300 символов, сегодня 100.
- **Порядок в списке** читатели считают обещанием, даже если вы его не давали (закон Хайрама).
- **Сообщения protobuf в хеше или подписи:** порядок байтов не гарантирован между версиями библиотеки.
- **`encoding/json` не различает регистр** имён при чтении: `City` и `city` попадут в одно поле.

## Вопросы с собеседований

<details>
<summary>Что такое прямая совместимость?</summary>


Старый код читает новые сообщения.


</details>

<details>
<summary>Почему нельзя переиспользовать номер поля?</summary>


Старые сообщения с этим номером прочтутся как другое поле.


</details>

<details>
<summary>Переименование поля protobuf ломает что-нибудь?</summary>


Двоичный вид — нет, JSON и сгенерированный код — да.


</details>

<details>
<summary>Как удалить поле?</summary>


Убедиться, что его не читают, удалить и занять номер и имя через `reserved`.


</details>

<details>
<summary>Чем опасно новое значение перечисления?</summary>


Старый читатель его не знает; нужны `default` и обновление читателей первыми.


</details>

<details>
<summary>Как поменять тип поля?</summary>


Добавить новое поле, писать оба, перевести читателей, удалить старое.


</details>

<details>
<summary>Что такое «терпимый читатель»?</summary>


Берёт только нужные поля и пропускает незнакомые.


</details>

<details>
<summary>Почему `int64` в protojson — строка?</summary>


Чтобы JavaScript не потерял точность.


</details>

<details>
<summary>Где проверять совместимость?</summary>


В CI, сравнивая с выпущенной версией.


</details>

<details>
<summary>Что проверить перед выпуском, кроме соседей?</summary>


Что прежняя версия прочтёт данные новой при откате.


</details>

## Чек-лист code review

- Изменение контракта прошло `buf breaking` или `oasdiff`.
- Удалённое занято через `reserved`.
- У перечисления есть `UNSPECIFIED`, у `switch` — `default`.
- Отличаются «ноль» и «не прислано».
- Описан порядок выпуска и откат.
- Известно, кто пользуется старой версией.

## Связанные материалы

- [gRPC](../02-grpc/overview.ru.md)
- [Брокеры сообщений](../04-messaging/overview.ru.md)
- [Версии и эволюция микросервисов](../../../microservices/modules/15-versioning-and-evolution/overview.ru.md)
- [Эволюция схем protobuf](../../../grpc-and-protobuf/modules/06-schema-evolution/overview.ru.md)

## Источники

- [Protocol Buffers: proto best practices](https://protobuf.dev/best-practices/dos-donts/)
- [Buf: breaking rules](https://buf.build/docs/breaking/rules/)
- [Protocol Buffers: unknown fields](https://protobuf.dev/programming-guides/proto3/#unknowns)
