---
title: "Transactional outbox: экспертная теория"
lang: ru
track: kafka
kind: recipe
doc: expert
slug: outbox
part: 3
tags: [kafka, outbox, dual-write, change-data-capture, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2; SQLite"
status: draft
updated: 2026-12-08
---

# Transactional outbox: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Несколько отправителей в PostgreSQL

```sql
BEGIN;
SELECT seq, event_id, topic, key, payload
FROM outbox
WHERE sent = false
ORDER BY seq
LIMIT 100
FOR UPDATE SKIP LOCKED;
-- publish, wait for acknowledgements, then:
DELETE FROM outbox WHERE seq = ANY($1);
COMMIT;
```

`SKIP LOCKED` не даёт двум отправителям взять одни строки, но тогда пачки уходят параллельно и порядок по ключу может нарушиться. Если порядок важен, держите один активный отправитель (например, под advisory lock) или делите работу по хешу ключа.

> ⚠️ Проверить: 

## CDC вместо опроса

Debezium читает журнал транзакций базы (в PostgreSQL — логическую репликацию) и публикует вставки в outbox; трансформация Outbox Event Router выбирает тему и ключ из колонок. Нет опроса таблицы и задержки интервала, порядок соответствует порядку коммитов, но появляется Kafka Connect и слот репликации, за отставанием которого нужно следить: он удерживает WAL.

> ⚠️ Проверить: 

## Эксплуатация и альтернативы

- Метрики: число неотправленных строк и возраст самой старой; алерт на рост.
- Строка, которую невозможно отправить (слишком большая, нет темы), не должна навсегда блокировать очередь: счётчик попыток и отдельный статус.
- Включайте в событие версию схемы; потребители живут дольше формата.
- Альтернативы: event sourcing (событие и есть источник истины); «сначала Kafka», а база строится потребителем; двухфазная фиксация обычно не используется.

## Вопросы с собеседований

<details><summary>1. Почему нельзя отправить событие внутри транзакции базы?</summary>

Откат не отзовёт сообщение.

→ [основы](basics.ru.md#двойная-запись)

</details>

<details><summary>2. Что атомарно в outbox?</summary>

Изменение и строка события.

→ [основы](basics.ru.md#таблица-outbox)

</details>

<details><summary>3. Когда помечать строку отправленной?</summary>

После подтверждения брокера.

→ [основы](basics.ru.md#отправитель)

</details>

<details><summary>4. Какая гарантия доставки у outbox?</summary>

Не менее раза.

→ [продвинутая](advanced.ru.md#сбой-отправителя)

</details>

<details><summary>5. Чем отсеивать дубликаты?</summary>

Идентификатором события.

→ [продвинутая](advanced.ru.md#идемпотентный-получатель)

</details>

<details><summary>6. Почему не «seq больше последнего»?</summary>

Меньший номер может закоммититься позже.

→ [продвинутая](advanced.ru.md#порядок)

</details>

<details><summary>7. Что нарушают несколько отправителей?</summary>

Порядок.

→ [эксперт](expert.ru.md#несколько-отправителей-в-postgresql)

</details>

<details><summary>8. Чем опасен отставший слот репликации?</summary>

Накапливает WAL.

→ [эксперт](expert.ru.md#cdc-вместо-опроса)

</details>

<details><summary>9. Что мониторить?</summary>

Возраст старейшей неотправленной строки.

→ [эксперт](expert.ru.md#эксплуатация-и-альтернативы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [08 · Kafka Connect](../../modules/08-kafka-connect/overview.ru.md)
- [Конвейер exactly-once](../../recipes/exactly-once-pipeline/overview.ru.md)
- [RabbitMQ: outbox](../../../rabbitmq/recipes/outbox/overview.ru.md)
- [System design: распределённые транзакции](../../../system-design/modules/10-distributed-transactions/overview.ru.md)

## Источники

- [Debezium outbox event router](https://debezium.io/documentation/reference/stable/transformations/outbox-event-router.html)
- [PostgreSQL SELECT: the locking clause](https://www.postgresql.org/docs/current/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [Message delivery semantics](https://kafka.apache.org/43/documentation/#semantics)
