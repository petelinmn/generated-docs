---
title: "Transactional outbox: масштаб и краевые случаи"
lang: ru
track: postgresql
kind: recipe
doc: expert
slug: outbox
part: 3
tags: [transactional-outbox,messaging,idempotency,skip-locked]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Transactional outbox: масштаб и краевые случаи

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Порядок

Значения identity выдаются в момент вставки, а видимы строки становятся при `COMMIT`. Транзакция с меньшим `id` может зафиксироваться позже, поэтому relay нельзя запоминать «последний обработанный id» и читать только больше него: строки потеряются. Выбирайте по `published_at IS NULL`.

Несколько relay с `SKIP LOCKED` не сохраняют общий порядок. Если порядок важен в пределах объекта, обрабатывайте один объект одним потоком (например, один relay на группу ключей).

## Уведомление вместо частого опроса

`LISTEN`/`NOTIFY` будит relay после фиксации. Уведомления не хранятся для отключившихся, поэтому периодический опрос всё равно нужен.

## Индекс только по очереди

Отправленные строки накапливаются, а relay читает лишь неотправленные. Частичный индекс содержит только их:

```sql
CREATE INDEX outbox_pending ON outbox (next_attempt_at, id)
WHERE published_at IS NULL AND failed_at IS NULL;
```

В таблице со 100 000 отправленных строк и одной ожидающей этот индекс занимает 16 kB, а индекс первичного ключа — 2208 kB. Условие в запросе relay должно повторять условие индекса.

## Когда приходит NOTIFY

```sql
LISTEN outbox;
BEGIN;
NOTIFY outbox;
NOTIFY outbox;
SELECT 'before commit' AS step;
COMMIT;
-- Asynchronous notification "outbox" received ...  (after COMMIT, once)
```

Уведомление доставляется только после фиксации, а одинаковые уведомления одной транзакции склеиваются в одно. При откате оно не отправляется.

## Альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| Опрос таблицы | просто | задержка и нагрузка опроса |
| CDC из логической репликации (например, Debezium) | без опроса, порядок коммитов | отдельная инфраструктура, [слот копит WAL](../../modules/11-replication/overview.ru.md) |
| Очередь прямо в PostgreSQL | без брокера | ограниченный масштаб |
| Двухфазная фиксация | атомарность | редко поддерживается брокерами, зависающие транзакции |

## Вопросы с собеседований

**1. Какую проблему решает outbox?**

<details><summary>Ответ</summary>

Двойную запись в базу и брокер.

</details>

**2. Какая гарантия доставки?**

<details><summary>Ответ</summary>

Минимум один раз.

</details>

**3. Зачем `SKIP LOCKED`?**

<details><summary>Ответ</summary>

Параллельные работники берут разные строки и не ждут друг друга.

</details>

**4. Подвох: почему нельзя читать «`id` больше последнего»?**

<details><summary>Ответ</summary>

Порядок выдачи `id` не равен порядку фиксации.

</details>

## Чек-лист code review

- Событие пишется в той же транзакции, что и бизнес-изменение.
- Потребитель идемпотентен по идентификатору события.
- У повторов есть предел, задержка и оповещение о неотправленных.
- Relay не запоминает «последний обработанный `id`».
- Отправленные строки удаляются или архивируются.

## Связанные материалы

- [Распределённые транзакции](../../../system-design/modules/10-distributed-transactions/overview.ru.md)
- [Семантики доставки Kafka](../../../kafka/modules/05-delivery-semantics/overview.ru.md)

## Источники

- [NOTIFY](https://www.postgresql.org/docs/17/sql-notify.html)
- [SELECT: locking clause](https://www.postgresql.org/docs/17/sql-select.html)
