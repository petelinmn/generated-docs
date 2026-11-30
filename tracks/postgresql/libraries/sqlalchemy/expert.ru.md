---
title: "SQLAlchemy: экспертная теория"
lang: ru
track: postgresql
kind: library
doc: expert
slug: sqlalchemy
part: 2
tags: [sqlalchemy,orm,python,n-plus-one,unit-of-work]
versions: "SQLAlchemy 2.1.9, psycopg 3.3.9, PostgreSQL 17"
status: draft
updated: 2026-11-30
---

# SQLAlchemy: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

`Session` реализует паттерн «единица работы» (unit of work) и карту идентичности (identity map): одна строка — один объект в пределах сессии. Изменения накапливаются и отправляются при `flush` (автоматически перед запросами и при `commit`) в порядке зависимостей.

```mermaid
stateDiagram-v2
  transient --> pending: add
  pending --> persistent: flush
  persistent --> deleted: delete + flush
  persistent --> detached: close
```

## Справочник

| Область | Что есть |
|---|---|
| объявление | `DeclarativeBase`, `Mapped`, `mapped_column`, `relationship`, `ForeignKey` |
| запросы | `select`, `where`, `join`, `outerjoin`, `group_by`, `having`, `order_by`, `limit`, CTE, подзапросы, оконные функции |
| результаты | `scalars`, `scalar`, `one`, `one_or_none`, `first`, `all`, `unique` |
| загрузка | `lazy`, `selectinload`, `joinedload`, `subqueryload`, `raiseload`, `contains_eager` |
| сессия | `add`, `delete`, `flush`, `commit`, `rollback`, `begin_nested`, `refresh`, `merge`, `get` |
| блокировки | `with_for_update(skip_locked=..., nowait=...)` |
| PostgreSQL | `postgresql.insert().on_conflict_do_update/nothing`, `JSONB`, `ARRAY`, `returning` |
| оптимистичная блокировка | `version_id_col` |
| async | `sqlalchemy.ext.asyncio`: `create_async_engine`, `AsyncSession` |
| пул | `pool_size`, `max_overflow`, `pool_timeout`, `pool_pre_ping`, `pool_recycle` |

```python
with Session(engine) as s:
    queries.clear()
    book = s.scalars(select(Book).where(Book.title == "B1").with_for_update()).one()
    print(book.title, queries[-1].split()[-2:])
```

```text
B1 ['FOR', 'UPDATE']
```

(`queries` — список из [продвинутой теории](advanced.ru.md).)

## Подвохи

### commit и повторный запрос

После `commit` внутри той же сессии `a.name` выполняет ещё один `SELECT`.

### connect() без commit

Вставка из примера с `NoCommit` не сохраняется: в 2.x нет неявной фиксации.

### autoflush

Запрос может внезапно вызвать `INSERT` накопленных объектов и ошибку ограничения «на строке SELECT».

### Каскады ORM и базы — разное

`cascade="all, delete-orphan"` работает, когда объекты удаляет ORM; массовый `delete()` и другие клиенты его не видят. Для гарантий нужен `ON DELETE` в [DDL](../../modules/03-data-modeling-ddl/overview.ru.md).

### Асинхронная сессия

Неявная ленивая загрузка в async-коде приводит к ошибке: загружайте связи явно.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| ORM | доменные объекты, единица работы | скрытые запросы |
| Core | явный SQL с композицией | ручное отображение |
| [psycopg](../psycopg/overview.ru.md) напрямую | минимум магии | всё вручную |

## Вопросы с собеседований

**1. Core против ORM?**

<details><summary>Ответ</summary>

Core строит и выполняет SQL; ORM поверх него отображает объекты и ведёт единицу работы.

</details>

**2. Что такое identity map?**

<details><summary>Ответ</summary>

Кэш объектов сессии по первичному ключу.

</details>

**3. `flush` против `commit`?**

<details><summary>Ответ</summary>

`flush` отправляет SQL внутри транзакции, `commit` фиксирует её.

</details>

**4. Что такое N+1 и как найти?**

<details><summary>Ответ</summary>

Запрос на каждый объект; искать по логу запросов (`echo=True`) или счётчиком, `raiseload` запрещает ленивую загрузку.

</details>

**5. `selectinload` против `joinedload`?**

<details><summary>Ответ</summary>

Отдельный запрос с `IN` против одного с `JOIN`.

</details>

**6. Почему `DetachedInstanceError`?**

<details><summary>Ответ</summary>

Нужна загрузка, а объект уже не в сессии.

</details>

**7. Подвох: изменил объект и закрыл сессию без `commit` — что в базе?**

<details><summary>Ответ</summary>

Ничего не изменилось.

</details>

**8. Безопасна ли сессия для потоков?**

<details><summary>Ответ</summary>

Нет: по сессии на поток или задачу.

</details>

**9. Как сделать оптимистичную блокировку?**

<details><summary>Ответ</summary>

`version_id_col`: `UPDATE` проверяет версию.

</details>

**10. Зачем `pool_pre_ping`?**

<details><summary>Ответ</summary>

Проверять соединение перед выдачей и заменять разорванное.

</details>

## Шпаргалка

- `with Session(engine) as s, s.begin()`.
- `select(...).options(selectinload(...))`.
- После ошибки — `rollback`.

## Связанные материалы

- [Миграции схемы](../../recipes/schema-migrations/overview.ru.md)
- [DDL и ограничения](../../modules/03-data-modeling-ddl/overview.ru.md)

## Источники

- [State Management](https://docs.sqlalchemy.org/en/21/orm/session_state_management.html)
- [Cascades](https://docs.sqlalchemy.org/en/21/orm/cascades.html)
- [Asynchronous I/O](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html)
- [Connection Pooling](https://docs.sqlalchemy.org/en/21/core/pooling.html)
