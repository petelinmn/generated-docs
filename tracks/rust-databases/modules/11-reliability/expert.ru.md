---
title: "11 · Надёжность: экспертная теория"
lang: ru
track: rust-databases
kind: module
doc: expert
slug: 11-reliability
part: 3
tags: [rust, sqlx, resilience, timeout, retry, idempotency, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 11 · Надёжность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Потерянный ответ на COMMIT

Связь оборвалась после отправки `COMMIT`. Зафиксирована ли транзакция, программа не знает. Повтор без ключа создаст второй заказ. Варианты: ключ идемпотентности в той же транзакции; либо `pg_current_xact_id()` до фиксации и `pg_xact_status(id)` после переподключения.

## Перезапуск и переключение сервера

- Пул проверяет соединение перед выдачей (`test_before_acquire(true)` по умолчанию): это лишний обмен, зато мёртвое соединение заменяется.
- Первые запросы после перезапуска падают с `57P01`, `57P03` или ошибкой ввода-вывода: повтор с паузой сглаживает секунды недоступности.
- При переключении на реплику старый адрес DNS живёт в соединениях: ограничьте `max_lifetime` (по умолчанию 30 минут).
- Реплика отстаёт: только что созданный заказ на ней не виден. Читайте своё с основного сервера.

## Запуск без базы

Если сервис требует базу при старте, он падает вместе с ней. `connect_lazy` откладывает соединение до первого запроса, а готовность сообщает [`/ready`](../../../rust-web/modules/10-reliability/basics.ru.md).

## Подвохи

- После отмены будущего посреди запроса соединение содержит непрочитанный ответ. SQLx дочитывает его при следующем использовании: следующий запрос ждёт завершения брошенного.
- Ошибка внутри транзакции делает её непригодной: `25P02` на всё, кроме `ROLLBACK`. Для частичной неудачи нужна точка сохранения.
- `lock_timeout` не действует на ожидание соединения, а `acquire_timeout` — на запрос.
- `statement_timeout` мешает миграциям и отчётам: им нужна отдельная роль или `SET LOCAL`.
- Повторы на `SERIALIZABLE` под высокой конкуренцией съедают выигрыш: `UPDATE … SET n = n + 1` проще.
- `ON CONFLICT DO NOTHING` тратит номер последовательности даже без вставки.

## Вопросы с собеседований

<details>
<summary>Почему одного таймаута в программе мало?</summary>


Сервер продолжает выполнять запрос и держать блокировки.


</details>

<details>
<summary>Какие ошибки PostgreSQL повторяют?</summary>


`40001`, `40P01`, обрывы и перезапуск; нарушения ограничений — нет.


</details>

<details>
<summary>Почему повторяют всю транзакцию?</summary>


Решения приняты по данным, которые уже изменились.


</details>

<details>
<summary>Как сделать `INSERT` идемпотентным?</summary>


Уникальный ключ намерения и `ON CONFLICT`.


</details>

<details>
<summary>Что делать при обрыве на `COMMIT`?</summary>


Проверить по ключу, выполнено ли действие, а не угадывать.


</details>

<details>
<summary>Как работает `SKIP LOCKED`?</summary>


Пропускает строки, заблокированные другими, вместо ожидания.


</details>

<details>
<summary>«Ровно один раз» возможно?</summary>


Доставка — нет; эффект — да, с идемпотентным получателем.


</details>

<details>
<summary>Очередь в таблице или брокер?</summary>


Таблица — до сотен задач в секунду и при общей транзакции; брокер — для большего потока и многих потребителей.


</details>

<details>
<summary>Почему после перезапуска базы сервис не ожил?</summary>


Держал мёртвые соединения без проверки или исчерпал попытки при старте.


</details>

<details>
<summary>Чем опасно чтение с реплики?</summary>


Отставанием: своя запись может быть не видна.


</details>

## Чек-лист code review

- Заданы `statement_timeout`, `lock_timeout`, `acquire_timeout`.
- Повторяются только временные ошибки, с пределом и паузой.
- Изменяющие операции имеют ключ.
- В повторяемом блоке нет внешних действий.
- Фоновые задачи переживают падение процесса.

## Связанные материалы

- [Транзакции](../03-transactions/overview.ru.md)
- [Надёжность веб-сервиса](../../../rust-web/modules/10-reliability/overview.ru.md)
- [Транзакции PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)

## Источники

- [PoolOptions: max_lifetime](https://docs.rs/sqlx/0.9.1/sqlx/pool/struct.PoolOptions.html#method.max_lifetime)
- [PostgreSQL: serialization failure handling](https://www.postgresql.org/docs/17/mvcc-serialization-failure-handling.html)
- [PostgreSQL: pg_xact_status](https://www.postgresql.org/docs/17/functions-info.html#FUNCTIONS-INFO-SNAPSHOT)
