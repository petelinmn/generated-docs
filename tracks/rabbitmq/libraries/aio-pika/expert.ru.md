---
title: "aio-pika: экспертный уровень"
lang: ru
track: rabbitmq
kind: library
doc: expert
slug: aio-pika
part: 2
tags: [rabbitmq,aio-pika,asyncio,python,connect-robust,publisher-confirms]
versions: "aio-pika 10.2.3 (aiormq 7.2.6); RabbitMQ 4.4.1; Python 3.15"
status: draft
updated: 2026-12-01
---

# aio-pika: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Справочник

| Вызов | Умолчания и поведение |
|---|---|
| `connect_robust(url)` | соединение с восстановлением |
| `connect(url)` | без восстановления |
| `connection.channel()` | `publisher_confirms=True`, `on_return_raises=False` |
| `channel.set_qos(prefetch_count=n)` | ограничение неподтверждённых |
| `exchange.publish(message, routing_key)` | `mandatory=True`; возвращает подтверждение `Ack` |
| `message.process()` | `requeue=False`, `reject_on_redelivered=False`, `ignore_processed=False` |
| `queue.get()` | `QueueEmpty` на пустой; `fail=False` → `None` |
| `queue.iterator(timeout=…)` | `TimeoutError` по истечении |
| `queue.consume(callback)` | возвращает тег; отмена — `queue.cancel(tag)` |

## Подвохи

1. **Немаршрутизированная публикация не бросает исключение** при `on_return_raises=False`: вместо `Ack` возвращается `DeliveredMessage` с `reply_text` `NO_ROUTE`. Проверяйте результат или откройте канал с `on_return_raises=True`.
2. **`process()` без dead-letter теряет сообщение** при исключении.
3. **`process(requeue=True)` с ядовитым сообщением** зацикливается (в quorum-очереди остановит `delivery-limit`, по умолчанию 20).
4. **Без `set_qos`** брокер отдаст всё, что есть, и число одновременных задач ничем не ограничено.
5. **Блокирующий код в обработчике** останавливает весь цикл событий, включая heartbeat; используйте `asyncio.to_thread`.
6. **`default_exchange`** не нужно объявлять и привязывать.
7. **Повторное объявление с другими аргументами** даёт `ChannelPreconditionFailed`.
8. **Переподключение не гарантирует доставку** прерванной публикации.

## Вопросы с собеседований

<details><summary>1. Чем `connect_robust` отличается от `connect`?</summary>

Восстанавливает соединение и объявленные объекты после обрыва.

</details>
<details><summary>2. Включены ли подтверждения?</summary>

Да, `publisher_confirms=True`.

</details>
<details><summary>3. Как ограничить параллельность?</summary>

`set_qos(prefetch_count=…)`.

</details>
<details><summary>4. Что делает `process()`?</summary>

Ack при нормальном выходе из блока, reject при исключении.

</details>
<details><summary>5. Как заметить немаршрутизированное сообщение?</summary>

Проверить результат `publish` или `on_return_raises=True`.

</details>
<details><summary>6. Почему блокирующий вызов опасен?</summary>

Он останавливает цикл событий.

</details>
<details><summary>7. Как остановить потребителя?</summary>

`await queue.cancel(tag)`, дождаться обработчиков, закрыть соединение.

</details>
<details><summary>8. Что происходит с неподтверждёнными при обрыве?</summary>

Возвращаются в очередь.

</details>
<details><summary>9. Нужна ли идемпотентность при переподключении?</summary>

Да: возможна повторная доставка.

</details>
<details><summary>10. Вопрос с подвохом: `await publish(...)` без исключения — сообщение точно в очереди?</summary>

Нет: при отсутствии маршрута придёт не `Ack`, а возвращённое сообщение.

</details>

## Связанные материалы

- [Очередь задач с повторами](../../recipes/task-queue-with-retries/overview.ru.md)

## Источники

- [aio-pika API](https://docs.aio-pika.com/apidoc.html)
