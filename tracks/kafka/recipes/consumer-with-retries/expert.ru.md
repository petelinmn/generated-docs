---
title: "Потребитель с повторами и dead-letter-темой: экспертная теория"
lang: ru
track: kafka
kind: recipe
doc: expert
slug: consumer-with-retries
part: 2
tags: [kafka, retry, dead-letter-queue, error-handling, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Потребитель с повторами и dead-letter-темой: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Порядок и «ядовитые» сообщения

- Если порядок по ключу важен, перемещение одного события в тему повторов позволяет следующим обогнать его. Варианты: блокирующие повторы; или помечать ключ «заблокированным» и отправлять его следующие события туда же.
- Ошибка десериализации — постоянная; обрабатывайте её до бизнес-логики, иначе потребитель будет падать на одном смещении бесконечно.
- Ограничивайте общее число повторов заголовком-счётчиком, иначе сообщение будет кружить между темами.
- Не отправляйте в DLT при общей аварии зависимости: размыкатель цепи (circuit breaker) и `pause` сохранят порядок и не создадут завал.

## Производительность

- Синхронный `commit` и `flush` на каждое сообщение, как в примерах, просты и медленны. В рабочем коде фиксируют пачками: обработать пачку, `flush`, затем один `commit`.
- Альтернатива — `enable.auto.offset.store=false` и `store_offsets` после обработки при включённом авто-коммите.
- Параллельная обработка внутри партиции требует учёта: фиксировать можно только непрерывный префикс готовых смещений.

> ⚠️ Проверить: 

## Эксплуатация и альтернативы

- Алерт на появление сообщений в DLT и на её рост.
- Для DLT задайте долгое хранение и ограничьте доступ: там лежат реальные данные.
- Kafka Connect имеет встроенную dead-letter-тему для sink-коннекторов (`errors.tolerance`, `errors.deadletterqueue.topic.name`).
- Share groups дают подтверждение отдельных записей и повторную доставку силами брокера, без гарантии порядка.
- Spring Kafka и Kafka Streams предлагают свои готовые обработчики ошибок.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Какие ошибки не повторяют?</summary>

Постоянные: плохие данные.

→ [основы](basics.ru.md#обработчик-и-политика-повторов)

</details>

<details><summary>2. Когда фиксировать смещение?</summary>

После обработки или записи в DLT.

→ [основы](basics.ru.md#основной-цикл)

</details>

<details><summary>3. Зачем заголовки в DLT?</summary>

Причина и источник без изменения значения.

→ [основы](basics.ru.md#что-в-dead-letter-теме)

</details>

<details><summary>4. Почему `pause`, а не `sleep`?</summary>

Нужно продолжать `poll`.

→ [продвинутая](advanced.ru.md#темы-повторов-с-задержкой)

</details>

<details><summary>5. Почему смещение не годится как идентификатор события?</summary>

У копии оно другое.

→ [продвинутая](advanced.ru.md#идемпотентный-обработчик)

</details>

<details><summary>6. Что учесть при возврате из DLT?</summary>

Порядок потерян.

→ [продвинутая](advanced.ru.md#возврат-из-dlt)

</details>

<details><summary>7. Как сохранить порядок при повторах?</summary>

Блокирующие повторы или блокировка ключа.

→ [эксперт](expert.ru.md#порядок-и-ядовитые-сообщения)

</details>

<details><summary>8. Что можно фиксировать при параллельной обработке?</summary>

Только непрерывный префикс.

→ [эксперт](expert.ru.md#производительность)

</details>

<details><summary>9. Что гарантируют share groups о порядке?</summary>

Ничего.

→ [эксперт](expert.ru.md#эксплуатация-и-альтернативы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Потребители и группы](../../modules/03-consumers-and-groups/overview.ru.md)
- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [confluent-kafka](../../libraries/confluent-kafka/overview.ru.md)
- [RabbitMQ: очередь задач с повторами](../../../rabbitmq/recipes/task-queue-with-retries/overview.ru.md)
- [System design: ретраи и таймауты](../../../system-design/modules/09-reliability-patterns/overview.ru.md)

## Источники

- [Consumer configuration](https://kafka.apache.org/43/documentation/#consumerconfigs)
- [confluent-kafka Consumer API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#pythonclient-consumer)
- [Kafka Connect error handling](https://kafka.apache.org/43/documentation/#sinkconnectorconfigs_errors.deadletterqueue.topic.name)
