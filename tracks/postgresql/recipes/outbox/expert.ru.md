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
status: verified
updated: 2026-11-30
---

# Transactional outbox: масштаб и краевые случаи

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Порядок

Значения identity выдаются в момент вставки, а видимы строки становятся при `COMMIT`. Транзакция с меньшим `id` может зафиксироваться позже, поэтому relay нельзя запоминать «последний обработанный id» и читать только больше него: строки потеряются. Выбирайте по `published_at IS NULL`.

Несколько relay с `SKIP LOCKED` не сохраняют общий порядок. Если порядок важен в пределах объекта, обрабатывайте один объект одним потоком (например, один relay на группу ключей).

## Уведомление вместо частого опроса

`LISTEN`/`NOTIFY` будит relay после фиксации. Уведомления не хранятся для отключившихся, поэтому периодический опрос всё равно нужен.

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

## Связанные материалы

- [Распределённые транзакции](../../../system-design/modules/10-distributed-transactions/overview.ru.md)
- [Семантики доставки Kafka](../../../kafka/modules/05-delivery-semantics/overview.ru.md)

## Источники

- [NOTIFY](https://www.postgresql.org/docs/17/sql-notify.html)
- [SELECT: locking clause](https://www.postgresql.org/docs/17/sql-select.html)
