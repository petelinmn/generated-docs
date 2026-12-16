---
title: "RPC и gRPC: экспертная теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: expert
slug: 01-rpc-and-grpc-intro
part: 1
tags: [rpc, grpc, protobuf, http2, rest]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# RPC и gRPC: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Отображение на HTTP/2

| Элемент gRPC | Элемент HTTP/2 |
|---|---|
| вызов | stream |
| метод | `:path` = `/greet.v1.Greeter/SayHello` |
| метаданные | заголовки |
| сообщение | данные с префиксом длины (5 байт) |
| статус `grpc-status` | trailers в конце ответа |

Статус передаётся в trailers, потому что при потоковом ответе итог известен только в конце. HTTP-статус при этом обычно `200`, даже если вызов завершился ошибкой gRPC. Подробнее — в [модуле о формате на проводе](../11-wire-format/basics.ru.md).

## Четыре вида вызовов

Unary, server streaming, client streaming и bidirectional streaming — см. [стриминг](../04-streaming/basics.ru.md).

## Каналы

Клиент работает через **channel** — долгоживущее подключение (или несколько), поверх которого создаются stub. Создавать канал на каждый вызов дорого.

## Справочник

| Термин | Значение |
|---|---|
| service | набор методов в `.proto` |
| message | структура запроса или ответа |
| stub / client | сгенерированный клиент |
| channel | соединение с сервером |
| metadata | пары ключ-значение при вызове |
| status | код и текст результата |
| deadline | крайний срок вызова |

## Подвохи

### Подвох 1. Удалённый вызов как локальный

Без deadline вызов может ждать бесконечно, а после обрыва неизвестно, выполнил ли сервер действие.

### Подвох 2. HTTP 200 в логах прокси

Ошибка gRPC лежит в `grpc-status`, и мониторинг только по HTTP-статусам её не увидит.

### Подвох 3. Ожидание прямых вызовов из браузера

Браузерный API не даёт управлять trailers и кадрами HTTP/2: нужен gRPC-Web или JSON transcoding.

## Чек-лист code review

- [ ] Есть причина выбрать gRPC, а не REST
- [ ] Контракт лежит в репозитории и проходит ревью
- [ ] У каждого вызова есть deadline
- [ ] Канал переиспользуется
- [ ] Мониторинг смотрит на gRPC-статусы
- [ ] Браузерные клиенты учтены

## Вопросы с собеседований

**1. Что такое RPC?**

<details><summary>Ответ</summary>

Вызов процедуры на другом процессе или машине в виде обычного вызова метода.

</details>

**2. Какой транспорт у gRPC?**

<details><summary>Ответ</summary>

HTTP/2.

</details>

**3. Что такое `.proto`?**

<details><summary>Ответ</summary>

Схема сообщений и сервисов.

</details>

**4. Почему protobuf компактнее JSON?**

<details><summary>Ответ</summary>

Нет имён полей, числа кодируются бинарно.

</details>

**5. Где передаётся статус вызова?**

<details><summary>Ответ</summary>

В trailers, `grpc-status`.

</details>

**6. Подвох: может ли ошибочный вызов иметь HTTP 200?**

<details><summary>Ответ</summary>

Да, это норма.

</details>

**7. Какие бывают виды вызовов?**

<details><summary>Ответ</summary>

Unary и три потоковых.

</details>

**8. Можно ли вызывать gRPC из браузера?**

<details><summary>Ответ</summary>

Через gRPC-Web или transcoding.

</details>

**9. Что такое channel?**

<details><summary>Ответ</summary>

Долгоживущее подключение клиента.

</details>

**10. Когда выбрать REST?**

<details><summary>Ответ</summary>

Публичный API, простые клиенты, кэширование HTTP.

</details>

## Шпаргалка

```text
gRPC = .proto contract + generated code + protobuf over HTTP/2
POST /package.Service/Method, content-type application/grpc
status is in trailers (grpc-status), HTTP status is usually 200
browsers need gRPC-Web or JSON transcoding
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [gRPC: Introduction](https://grpc.io/docs/what-is-grpc/introduction/)
- [gRPC: Core concepts](https://grpc.io/docs/what-is-grpc/core-concepts/)
- [gRPC over HTTP/2](https://github.com/grpc/grpc/blob/master/doc/PROTOCOL-HTTP2.md)
- [Compare gRPC services with HTTP APIs](https://learn.microsoft.com/en-us/aspnet/core/grpc/comparison)
