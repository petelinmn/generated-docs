---
title: "12 · Конкурентность"
lang: ru
track: sqlalchemy
kind: module
doc: overview
slug: 12-concurrency
part: 3
levels: [1, 2, 3, 4]
tags: [sqlalchemy, concurrency, locking, isolation-levels, optimistic-locking, transactions]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 12 · Конкурентность

🌐 **Русский** · [English](overview.en.md)

> Две транзакции, прочитавшие одно и то же, могут стереть работу друг друга. Защита бывает трёх видов: вычисление в базе, блокировка строки и номер версии.

## Коротко

Модуль продаёт одну пачку чая двум покупателям сразу, ловит потерянное обновление, сериализует транзакции с повтором и строит очередь заданий.

## Ключевые идеи

- «Прочитал, изменил, записал» без защиты теряет изменения.
- `count = count - 1` в SQL безопасен сам по себе.
- `with_for_update` — пессимистичная блокировка, `version_id_col` — оптимистичная.
- `SERIALIZABLE` требует повтора транзакции.
- Блокировки берут в одном и том же порядке.

## Минимальный пример

Без блокировки, с блокировкой и с вычислением в базе; `db.py` описан в [базовой теории](basics.ru.md):

```python
from threading import Barrier

from sqlalchemy import select, update
from sqlalchemy.orm import Session

from db import Stock, engine, prepare, run_together

both_have_read = Barrier(2)


def careless(_):
    with Session(engine) as session, session.begin():
        stock = session.get(Stock, "Sencha")
        both_have_read.wait()  # both sellers saw the same number
        stock.count -= 1


def locking(_):
    with Session(engine) as session, session.begin():
        stock = session.get(Stock, "Sencha", with_for_update=True)
        stock.count -= 1


def in_database(_):
    with Session(engine) as session, session.begin():
        session.execute(update(Stock).where(Stock.tea == "Sencha").values(count=Stock.count - 1))


for function in (careless, locking, in_database):
    prepare(Sencha=10)
    run_together(function, 1, 2)
    with Session(engine) as session:
        print(f"{function.__name__}: sold 2, left", session.scalar(select(Stock.count)))
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| счётчик, остаток | `UPDATE … SET count = count - 1` |
| проверка нескольких условий, потом запись | `with_for_update` |
| форма, которую правят минутами | номер версии |
| правило по многим строкам | `SERIALIZABLE` |
| очередь заданий | `skip_locked` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | потерянное обновление, `FOR UPDATE`, номер версии |
| [2. Продвинутая теория](advanced.ru.md) | `SERIALIZABLE` с повтором, очередь заданий |
| [3. Экспертная теория](expert.ru.md) | взаимная блокировка, рекомендательные блокировки, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn sqlalchemy 12-concurrency level 5` |
| 6. Тесты | пока не создан — `/learn sqlalchemy 12-concurrency level 6` |

## Связанные материалы

- [Сессия](../04-session/overview.ru.md)
- [Тестирование](../10-testing/overview.ru.md)
- [Транзакции PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md)
- [MVCC и VACUUM](../../../postgresql/modules/06a-mvcc-and-vacuum/overview.ru.md)
- [Конкурентность в EF Core](../../../entity-framework-core/modules/09-concurrency/overview.ru.md)
