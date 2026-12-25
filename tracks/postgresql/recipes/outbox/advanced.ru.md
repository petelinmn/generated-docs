---
title: "Transactional outbox: для production"
lang: ru
track: postgresql
kind: recipe
doc: advanced
slug: outbox
part: 3
tags: [transactional-outbox,messaging,idempotency,skip-locked]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Transactional outbox: для production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Таблицы — из [минимального решения](basics.ru.md).

## Relay

Несколько экземпляров relay разбирают очередь без пересечений через `FOR UPDATE SKIP LOCKED`:

```sql
BEGIN;
SELECT id, topic FROM outbox
WHERE published_at IS NULL
ORDER BY id
LIMIT 10
FOR UPDATE SKIP LOCKED;
-- publish to the broker here, then mark what was sent
UPDATE outbox SET published_at = now() WHERE id = 1;
COMMIT;
```

## Доставка минимум один раз

Если relay отправил сообщение и упал до `COMMIT`, после перезапуска он отправит его снова. Поэтому гарантия — **at-least-once**, а потребитель обязан быть идемпотентным:

```sql
CREATE TABLE processed (event_id uuid PRIMARY KEY);
INSERT INTO processed SELECT event_id FROM outbox WHERE id = 1 ON CONFLICT DO NOTHING;
INSERT INTO processed SELECT event_id FROM outbox WHERE id = 1 ON CONFLICT DO NOTHING;
```

```text
INSERT 0 1
INSERT 0 0
```

`INSERT 0 0` — событие уже обработано, действие пропускается. Эта вставка и эффект обработки должны быть в одной транзакции потребителя.

## Повторы и «ядовитые» сообщения

Сообщение, которое брокер отвергает всегда, не должно крутиться в начале очереди бесконечно. Строке добавляют счётчик попыток, время следующей попытки и отметку окончательной неудачи:

```sql
CREATE TABLE outbox (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    topic text NOT NULL,
    attempts int NOT NULL DEFAULT 0,
    next_attempt_at timestamptz NOT NULL DEFAULT now(),
    published_at timestamptz,
    failed_at timestamptz
);

-- after a failed publish
UPDATE outbox SET
    attempts = attempts + 1,
    next_attempt_at = now() + make_interval(secs => least(300, power(2, attempts))),
    failed_at = CASE WHEN attempts + 1 >= 3 THEN now() END
WHERE id = 1;
```

Три неудачи подряд дают задержки 1, 2 и 4 секунды, после третьей строка получает `failed_at`. Relay выбирает `WHERE published_at IS NULL AND failed_at IS NULL AND next_attempt_at <= now()`. Строки с `failed_at` требуют оповещения и разбора человеком. Пропуск такого сообщения нарушает порядок внутри объекта: если порядок важен, останавливают все события этого объекта.

## Лучшие практики

- Мониторьте возраст самого старого неотправленного события.
- Удаляйте или архивируйте отправленные; при больших объёмах — [секционирование](../../modules/10-partitioning/overview.ru.md).
- Держите пакет небольшим, а таймаут отправки коротким: строки заблокированы всё это время.
- Кладите в событие версию формата.

## Частые ошибки

- ❌ Отправить в брокер внутри бизнес-транзакции → ✅ это та же проблема двойной записи.
- ❌ Рассчитывать на exactly-once → ✅ идемпотентный потребитель.

## Источники

- [SELECT: locking clause](https://www.postgresql.org/docs/17/sql-select.html)
- [INSERT: ON CONFLICT](https://www.postgresql.org/docs/17/sql-insert.html)
