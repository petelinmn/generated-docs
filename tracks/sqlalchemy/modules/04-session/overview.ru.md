---
title: "04 · Сессия"
lang: ru
track: sqlalchemy
kind: module
doc: overview
slug: 04-session
part: 1
levels: [1, 2, 3, 4]
tags: [sqlalchemy, session, unit-of-work, identity-map, transactions]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 04 · Сессия

🌐 **Русский** · [English](overview.en.md)

> Сессия — рабочее пространство ORM: следит за объектами, накапливает изменения и записывает их одной транзакцией.

## Коротко

Модуль разбирает состояния объектов, разницу между `flush` и `commit`, identity map, откат и устаревание атрибутов.

## Ключевые идеи

- Изменения объектов копятся и записываются при `flush` — это unit of work.
- `commit` делает `flush` и фиксирует транзакцию.
- В одной сессии одна строка — один объект.
- После ошибки `flush` нужен `rollback`.
- После `commit` атрибуты читаются из базы заново.

## Минимальный пример

```python
from sqlalchemy import create_engine, event, inspect
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column


class Base(DeclarativeBase):
    pass


class Product(Base):
    __tablename__ = "product"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str] = mapped_column(unique=True)
    stock: Mapped[int] = mapped_column(default=0)


# autocommit=False makes the sqlite3 driver open real transactions (savepoints need it)
engine = create_engine("sqlite:///shop.db", connect_args={"autocommit": False})


@event.listens_for(engine, "before_cursor_execute")
def show_sql(conn, cursor, statement, parameters, context, executemany):
    if not statement.lstrip().startswith(("PRAGMA", "CREATE", "DROP")):
        print("    SQL:", statement.split()[0], tuple(parameters))


def state(obj) -> str:
    info = inspect(obj)
    return next(s for s in ("transient", "pending", "persistent", "deleted", "detached") if getattr(info, s))


def reset():
    Base.metadata.drop_all(engine)
    Base.metadata.create_all(engine)
```

```python
from sqlalchemy.orm import Session

from db import Product, engine, reset, state

reset()
with Session(engine) as session:
    sencha = Product(name="Sencha", stock=5)
    print("new:", state(sencha), sencha.id)
    session.add(sencha)
    print("added:", state(sencha), sencha.id)
    session.flush()
    print("flushed:", state(sencha), sencha.id)
    session.commit()
    print("committed; reading name")
    print(sencha.name)
    sencha.stock -= 1
    print("changed, dirty:", sencha in session.dirty)
    session.commit()
print("closed:", state(sencha))
```

```bash
python states.py
```

```text
new: transient None
added: pending None
    SQL: INSERT ('Sencha', 5)
flushed: persistent 1
committed; reading name
    SQL: SELECT (1,)
Sencha
changed, dirty: True
    SQL: UPDATE (4, 1)
closed: detached
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Работа с объектами и правилами | сессия ORM |
| Массовое изменение множества строк | `update` и `delete` с условием |
| Отчёт только на чтение | `select` по столбцам, можно Core |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | состояния объекта, `flush`, `commit`, `rollback` |
| [2. Продвинутая теория](advanced.ru.md) | identity map, устаревание атрибутов, `merge`, savepoint |
| [3. Экспертная теория](expert.ru.md) | порядок записи, конкурентные изменения, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn sqlalchemy 04-session level 5` |
| 6. Тесты | пока не создан — `/learn sqlalchemy 04-session level 6` |

## Связанные материалы

- [Отображение ORM](../03-orm-mapping/overview.ru.md)
- [Связи](../05-relationships/overview.ru.md)
- [Отслеживание изменений в EF Core](../../../entity-framework-core/modules/08-change-tracking/overview.ru.md)
- [06 · SeaORM (Rust databases)](../../../rust-databases/modules/06-sea-orm/overview.ru.md)
- [07 · База данных (FastAPI)](../../../fastapi/modules/07-database/overview.ru.md)
- [10 · Тестирование (SQLAlchemy)](../10-testing/overview.ru.md)
- [12 · Конкурентность (SQLAlchemy)](../12-concurrency/overview.ru.md)
