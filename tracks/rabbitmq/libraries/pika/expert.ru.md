---
title: "pika: экспертный уровень"
lang: ru
track: rabbitmq
kind: library
doc: expert
slug: pika
part: 2
tags: [rabbitmq,pika,python,publisher-confirms,heartbeat,thread-safety]
versions: "pika 1.5.0; RabbitMQ 4.4.1; Python 3.15"
status: draft
updated: 2026-12-01
---

# pika: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Параметры `ConnectionParameters` по умолчанию (1.5.0)

| Параметр | Значение |
|---|---|
| `host`, `port` | `localhost`, `5672` |
| `virtual_host` | `/` |
| `heartbeat` | `None` — принимается предложение брокера |
| `blocked_connection_timeout` | `None` — ждать бесконечно |
| `connection_attempts`, `retry_delay` | `1`, `2.0` |
| `socket_timeout`, `stack_timeout` | `10.0`, `15.0` |
| `channel_max`, `frame_max` | `65535`, `131072` |

## Исключения

| Исключение | Когда |
|---|---|
| `AMQPConnectionError` | не удалось подключиться |
| `ProbableAuthenticationError` | отказ входа (403 `ACCESS_REFUSED`) |
| `ChannelClosedByBroker` | ошибка канала, например 406 |
| `ChannelWrongStateError` | обращение к закрытому каналу |
| `ConnectionClosedByBroker` | брокер закрыл соединение, например 541 |
| `StreamLostError` | поток данных оборвался |
| `UnroutableError` | `mandatory=True` и нет очереди (с подтверждениями) |
| `NackError` | брокер отверг публикацию, например `x-overflow: reject-publish` |

## Подвохи

1. **`basic_publish` возвращает `None`** в `BlockingConnection`: об ошибке говорит только исключение.
2. **Без `confirm_delivery` потерянная публикация не видна.**
3. **Повторный `basic_ack`** одного тега закрывает канал: 406 `unknown delivery tag`.
4. **Пойманная ошибка канала может прилететь ещё раз.** В 1.5.0 после перехваченного `ChannelClosedByBroker` следующий `process_data_events` поднял это же исключение повторно, следующий за ним — прошёл. Надёжнее после такой ошибки создать новое соединение или обработать исключение и в цикле потребления.
5. **`BlockingConnection` не потокобезопасен**: из другого потока допустим только `add_callback_threadsafe`.
6. **Долгий обработчик** рвёт соединение (см. [продвинутую теорию](advanced.ru.md#долгий-обработчик)).
7. **Временная неэксклюзивная очередь** закрывает соединение кодом 541 в RabbitMQ 4.4.1.
8. **Автоматического переподключения нет** — это ваш цикл с паузой.

## Вопросы с собеседований

<details><summary>1. Чем канал отличается от соединения?</summary>

Соединение — TCP, каналы — логические потоки внутри него.

</details>
<details><summary>2. Как узнать, что брокер принял сообщение?</summary>

Подтверждения издателя: `confirm_delivery()`.

</details>
<details><summary>3. Что даёт `mandatory`?</summary>

Возврат сообщения, не попавшего ни в одну очередь.

</details>
<details><summary>4. Почему обрывается соединение при долгой задаче?</summary>

Не обслуживаются heartbeat.

</details>
<details><summary>5. Можно ли делить соединение между потоками?</summary>

`BlockingConnection` — нет; потокобезопасный `Connection` — да.

</details>
<details><summary>6. Что случится с неподтверждённым сообщением при обрыве?</summary>

Вернётся в очередь и придёт с `redelivered=True`.

</details>
<details><summary>7. Как ограничить нагрузку на потребителя?</summary>

`basic_qos(prefetch_count=…)`.

</details>
<details><summary>8. Что делать после `ChannelClosedByBroker`?</summary>

Устранить причину и открыть новый канал.

</details>
<details><summary>9. Гарантируют ли подтверждения отсутствие дубликатов?</summary>

Нет: после обрыва без ответа повторная публикация может задвоить.

</details>
<details><summary>10. Вопрос с подвохом: `auto_ack=True` — это ускорение без последствий?</summary>

Нет: сообщение считается доставленным до обработки и теряется при падении.

</details>

## Связанные материалы

- [Управление потоком](../../modules/10-performance/overview.ru.md)

## Источники

- [pika](https://pika.readthedocs.io/en/stable/)
- [Publisher confirms](https://www.rabbitmq.com/docs/confirms)
