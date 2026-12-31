---
title: "12 · Конкурентность: экспертная теория"
lang: ru
track: sqlalchemy
kind: module
doc: expert
slug: 12-concurrency
part: 3
tags: [sqlalchemy, concurrency, locking, isolation-levels, optimistic-locking, transactions]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 12 · Конкурентность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Взаимная блокировка и пределы ожидания

```python
from threading import Barrier

from sqlalchemy import select, text
from sqlalchemy.exc import OperationalError
from sqlalchemy.orm import Session

from db import Stock, engine, prepare, run_together

barrier = Barrier(2)


def move(route):
    first, second = route
    try:
        with Session(engine) as session, session.begin():
            session.get(Stock, first, with_for_update=True)
            barrier.wait()
            session.get(Stock, second, with_for_update=True)
    except OperationalError as error:
        print("one of the two:", type(error.orig).__name__)


def move_ordered(route):
    with Session(engine) as session, session.begin():
        rows = select(Stock).where(Stock.tea.in_(route)).order_by(Stock.tea).with_for_update()
        session.scalars(rows).all()


prepare(Assam=5, Sencha=5)
run_together(move, ("Assam", "Sencha"), ("Sencha", "Assam"))
run_together(move_ordered, ("Assam", "Sencha"), ("Sencha", "Assam"))
print("the same order: no deadlock")

with Session(engine) as holder, holder.begin():
    holder.get(Stock, "Assam", with_for_update=True)
    for title, options in (("nowait", {"nowait": True}), ("lock_timeout", {})):
        try:
            with Session(engine) as session, session.begin():
                session.execute(text("SET LOCAL lock_timeout = '200ms'"))
                session.get(Stock, "Assam", with_for_update=options or True)
        except OperationalError as error:
            print(f"{title}: {type(error.orig).__name__}: {str(error.orig).splitlines()[0]}")
```

```bash
python dead.py
```

```text
one of the two: DeadlockDetected
the same order: no deadlock
nowait: LockNotAvailable: could not obtain lock on row in relation "stock"
lock_timeout: LockNotAvailable: canceling statement due to lock timeout
```

- Каждый взял первую строку и ждёт вторую. PostgreSQL через секунду (`deadlock_timeout`) отменил одну транзакцию.
- Одинаковый порядок (`ORDER BY` вместе с `FOR UPDATE`) убирает причину.
- `nowait` отказывает сразу, `lock_timeout` — через заданное время.

## Рекомендательная блокировка

```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from db import engine, prepare

prepare()
KEY = 42  # "the nightly report"
with Session(engine) as first, Session(engine) as second:
    print("first:", first.scalar(select(func.pg_try_advisory_xact_lock(KEY))))
    print("second:", second.scalar(select(func.pg_try_advisory_xact_lock(KEY))))
    first.commit()
    print("second after the commit:", second.scalar(select(func.pg_try_advisory_xact_lock(KEY))))
```

```bash
python advisory.py
```

```text
first: True
second: False
second after the commit: True
```

Блокируется число, а не строка. Удобно, чтобы ночной отчёт запускала одна копия приложения. Вариант `xact` освобождается вместе с транзакцией; вариант без него живёт до закрытия соединения и с пулом опасен.

## Уровни изоляции PostgreSQL

| Уровень | Что ещё возможно |
|---|---|
| `READ COMMITTED` (по умолчанию) | потерянное обновление, неповторяющееся чтение |
| `REPEATABLE READ` | аномалия записи (write skew); конфликт строк даёт `40001` |
| `SERIALIZABLE` | ничего, но нужен повтор |
| `AUTOCOMMIT` в SQLAlchemy | это режим без транзакции, а не уровень |

## Справочник `with_for_update`

| Параметр | SQL | Когда |
|---|---|---|
| — | `FOR UPDATE` | строка изменится |
| `read=True` | `FOR SHARE` | не дать изменить |
| `key_share=True` | `FOR NO KEY UPDATE` | ключ не меняется: не мешает внешним ключам |
| `nowait=True` | `NOWAIT` | лучше ошибка, чем ожидание |
| `skip_locked=True` | `SKIP LOCKED` | очередь |
| `of=Order` | `OF orders` | при `JOIN` заблокировать одну таблицу |

## Подвохи

- Объект уже в сессии: `select … with_for_update()` перечитает строку, но значения атрибутов обновятся только с `populate_existing`. `session.get(..., with_for_update=True)` делает это сам.
- `FOR UPDATE` с `LEFT JOIN` не работает для таблицы, которой может не быть: укажите `of`.
- Массовый `update()` не проверяет `version_id_col`.
- Сессия, забытая без `commit`, держит блокировки: `idle in transaction`.
- После ошибки `40001` сессию нужно откатить; продолжать в той же транзакции нельзя.
- `StaleDataError` приходит при `flush`, а не при присваивании.

## Вопросы с собеседований

<details>
<summary>Что такое потерянное обновление?</summary>


Двое прочитали одно значение, и запись второго стёрла запись первого.


</details>

<details>
<summary>Чем пессимистичная блокировка отличается от оптимистичной?</summary>


Первая заставляет ждать, вторая обнаруживает конфликт при записи.


</details>

<details>
<summary>Как работает `version_id_col`?</summary>


Добавляет версию в `WHERE` и проверяет число изменённых строк.


</details>

<details>
<summary>Когда нужен `SERIALIZABLE`?</summary>


Когда правило зависит от строк, которые сама транзакция не меняет.


</details>

<details>
<summary>Что повторять при `40001`?</summary>


Всю транзакцию с чтения.


</details>

<details>
<summary>Как избежать взаимной блокировки?</summary>


Брать строки в одном порядке, держать транзакции короткими.


</details>

<details>
<summary>Для чего `SKIP LOCKED`?</summary>


Для очередей: каждый работник берёт свободную строку.


</details>

<details>
<summary>Почему нельзя держать блокировку между HTTP-запросами?</summary>


Соединение занято, остальные ждут, клиент может не вернуться.


</details>

<details>
<summary>Что такое write skew?</summary>


Две транзакции читают общее, меняют разное и вместе нарушают правило.


</details>

<details>
<summary>Как запустить задачу только в одной копии?</summary>


Рекомендательная блокировка или строка с блокировкой.


</details>

## Чек-лист code review

- Нет «прочитал, изменил, записал» без защиты.
- В транзакции нет сетевых вызовов.
- Повтор охватывает всю транзакцию и не имеет внешних действий.
- Порядок блокировок одинаков.
- Есть `lock_timeout` и предел повторов.

## Связанные материалы

- [Сессия](../04-session/overview.ru.md)
- [Тестирование](../10-testing/overview.ru.md)
- [Транзакции PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md)
- [MVCC и VACUUM](../../../postgresql/modules/06a-mvcc-and-vacuum/overview.ru.md)
- [Конкурентность в EF Core](../../../entity-framework-core/modules/09-concurrency/overview.ru.md)

## Источники

- [Versioning: server side counters](https://docs.sqlalchemy.org/en/21/orm/versioning.html#server-side-version-counters)
- [PostgreSQL: explicit locking](https://www.postgresql.org/docs/17/explicit-locking.html)
