---
title: "Миграции схемы: масштаб и краевые случаи"
lang: ru
track: postgresql
kind: recipe
doc: expert
slug: schema-migrations
part: 2
tags: [schema-migrations,ddl,locks,zero-downtime]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Миграции схемы: масштаб и краевые случаи

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Неудачный CONCURRENTLY оставляет мусор

```sql
CREATE TABLE d (v int);
INSERT INTO d VALUES (1), (1);
CREATE UNIQUE INDEX CONCURRENTLY d_v ON d (v);
SELECT indexrelid::regclass, indisvalid FROM pg_index WHERE indrelid = 'd'::regclass;
```

```text
ERROR:  could not create unique index "d_v"
DETAIL:  Key (v)=(1) is duplicated.
 indexrelid | indisvalid
------------+------------
 d_v        | f
```

Недействительный индекс не используется запросами, но обновляется при записи. Удалите его (`DROP INDEX CONCURRENTLY`) и повторите после исправления данных.

## Один исполнитель

Несколько экземпляров приложения не должны мигрировать одновременно. Подойдёт рекомендательная блокировка (advisory lock):

```sql
BEGIN;
SELECT pg_try_advisory_xact_lock(hashtext('migrations'));
COMMIT;
```

`false` означает, что миграцию уже кто-то выполняет. Транзакционная блокировка снимается сама; для нетранзакционных миграций берут сессионную.

## Очередь за блокировкой

`ALTER TABLE` ждёт завершения долгих запросов, а все новые запросы встают за ним. Поэтому даже мгновенный DDL без `lock_timeout` способен остановить приложение.

## Переписывание таблицы

Добавление столбца с константным `DEFAULT` не переписывает таблицу; изменение типа часто переписывает и держит `ACCESS EXCLUSIVE`. Проверяйте на копии данных реального размера.

## Вопросы с собеседований

**1. Как добавить `NOT NULL` в большую таблицу?**

<details><summary>Ответ</summary>

`CHECK ... NOT VALID`, `VALIDATE`, `SET NOT NULL`.

</details>

**2. Почему `lock_timeout`?**

<details><summary>Ответ</summary>

Ожидающий DDL блокирует очередь за собой.

</details>

**3. Что после неудачного `CREATE INDEX CONCURRENTLY`?**

<details><summary>Ответ</summary>

Остаётся недействительный индекс, его нужно удалить.

</details>

**4. Как переименовать столбец без простоя?**

<details><summary>Ответ</summary>

Expand/contract в несколько релизов.

</details>

## Чек-лист code review

- Миграция совместима с предыдущей версией приложения.
- Задан `lock_timeout`, есть повтор и понятный провал после него.
- Данные переносятся порциями, а не одним `UPDATE`.
- Ограничения добавляются через `NOT VALID`, индексы — `CONCURRENTLY` вне транзакции.
- Уже применённые миграции не изменены.

## Связанные материалы

- [Транзакции и блокировки](../../modules/06-transactions/overview.ru.md)
- [Секционирование: ATTACH без долгой блокировки](../../modules/10-partitioning/overview.ru.md)

## Источники

- [Advisory Locks](https://www.postgresql.org/docs/17/explicit-locking.html)
- [Building Indexes Concurrently](https://www.postgresql.org/docs/17/sql-createindex.html)
