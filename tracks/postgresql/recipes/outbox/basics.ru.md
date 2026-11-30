---
title: "Transactional outbox: минимальное решение"
lang: ru
track: postgresql
kind: recipe
doc: basics
slug: outbox
part: 3
tags: [transactional-outbox,messaging,idempotency,skip-locked]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Transactional outbox: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [транзакции](../../modules/06-transactions/basics.ru.md), [JSON](../../modules/08-json-and-operators/basics.ru.md) · **Время:** ~1 ч

Нужно записать заказ в базу и отправить событие в брокер. Две системы не входят в одну транзакцию: можно записать и не отправить, или отправить и не записать. Outbox сохраняет событие в таблицу **той же транзакцией**, а отдельный процесс (relay) отправляет его потом.

```sql
CREATE TABLE orders (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, total numeric NOT NULL);
CREATE TABLE outbox (
    id           bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    event_id     uuid NOT NULL DEFAULT gen_random_uuid(),
    topic        text NOT NULL,
    payload      jsonb NOT NULL,
    created_at   timestamptz NOT NULL DEFAULT now(),
    published_at timestamptz
);
CREATE INDEX outbox_unpublished ON outbox (id) WHERE published_at IS NULL;

BEGIN;
WITH o AS (INSERT INTO orders (total) VALUES (10) RETURNING id, total)
INSERT INTO outbox (topic, payload)
SELECT 'order.created', jsonb_build_object('order_id', id, 'total', total) FROM o;
COMMIT;

SELECT id, topic, payload, published_at FROM outbox;
```

```text
 id |     topic     |           payload            | published_at
----+---------------+------------------------------+--------------
  1 | order.created | {"total": 10, "order_id": 1} |
```

Если транзакция откатится, не будет ни заказа, ни события.

## Связанные материалы

- [Сообщения и события](../../../system-design/modules/08-messaging-and-events/overview.ru.md)

## Источники

- [Transactions](https://www.postgresql.org/docs/17/tutorial-transactions.html)
