---
title: "04 · Сессия: продвинутая теория"
lang: ru
track: sqlalchemy
kind: module
doc: advanced
slug: 04-session
part: 1
tags: [sqlalchemy, session, unit-of-work, identity-map, transactions]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 04 · Сессия: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Устаревшие данные и `expire_on_commit`

```python
from sqlalchemy import update
from sqlalchemy.orm import Session
from sqlalchemy.orm.exc import DetachedInstanceError

from db import Product, engine, reset

reset()
with Session(engine) as session, session.begin():
    session.add(Product(name="Sencha", stock=5))

with Session(engine) as session:
    product = session.get(Product, 1)
    session.execute(
        update(Product).values(stock=Product.stock - 2),
        execution_options={"synchronize_session": False},
    )
    print("stale:", product.stock)
    session.refresh(product)
    print("refreshed:", product.stock)

with Session(engine) as session:
    product = session.get(Product, 1)
    session.commit()
try:
    print(product.stock)
except DetachedInstanceError:
    print("DetachedInstanceError")

with Session(engine, expire_on_commit=False) as session:
    product = session.get(Product, 1)
    session.commit()
print("kept:", product.stock)
```

```bash
python expire.py
```

```text
    SQL: INSERT ('Sencha', 5)
    SQL: SELECT (1,)
    SQL: UPDATE (2,)
stale: 5
    SQL: SELECT (1,)
refreshed: 3
    SQL: SELECT (1,)
DetachedInstanceError
    SQL: SELECT (1,)
kept: 5
```

- Массовый `update` с отключённой синхронизацией прошёл мимо объекта: в памяти старое значение, пока не вызван `refresh`.
- Отсоединённый объект с устаревшими атрибутами не может их загрузить: `DetachedInstanceError`.
- `expire_on_commit=False` оставляет значения после `commit` — они могут отличаться от базы.

По умолчанию ORM сам старается синхронизировать объекты при `update` и `delete` через сессию.

## `merge` и savepoint

```python
from sqlalchemy import select
from sqlalchemy.exc import IntegrityError
from sqlalchemy.orm import Session

from db import Product, engine, reset

reset()
with Session(engine) as session, session.begin():
    session.add(Product(name="Sencha", stock=5))

incoming = Product(id=1, name="Sencha", stock=50)
with Session(engine) as session, session.begin():
    managed = session.merge(incoming)
    print("merge returns another object:", managed is not incoming)

with Session(engine) as session, session.begin():
    for name in ("Assam", "Sencha", "Puer"):
        try:
            with session.begin_nested():
                session.add(Product(name=name))
        except IntegrityError:
            print("skipped", name)

with Session(engine) as session:
    print(session.scalars(select(Product.name)).all())
```

```bash
python merge.py
```

```text
    SQL: INSERT ('Sencha', 5)
    SQL: SELECT (1,)
merge returns another object: True
    SQL: UPDATE (50, 1)
    SQL: SAVEPOINT ()
    SQL: INSERT ('Assam', 0)
    SQL: RELEASE ()
    SQL: SAVEPOINT ()
    SQL: INSERT ('Sencha', 0)
    SQL: ROLLBACK ()
skipped Sencha
    SQL: SAVEPOINT ()
    SQL: INSERT ('Puer', 0)
    SQL: RELEASE ()
    SQL: SELECT ()
['Assam', 'Puer', 'Sencha']
```

- `merge` переносит состояние постороннего объекта в объект этой сессии и возвращает **его**: при наличии строки получится `UPDATE`, иначе `INSERT`.
- `begin_nested` создаёт **savepoint** — точку отката внутри транзакции: ошибка одной строки не отменяет остальные.

Для SQLite это требует `connect_args={"autocommit": False}` из `db.py`: в прежнем режиме драйвера `sqlite3` транзакция открывается не перед каждым оператором, и savepoint ведёт себя неверно.

## Связанные материалы

- [Отображение ORM](../03-orm-mapping/overview.ru.md)
- [Связи](../05-relationships/overview.ru.md)
- [Отслеживание изменений в EF Core](../../../entity-framework-core/modules/08-change-tracking/overview.ru.md)

## Источники

- [Refreshing / expiring](https://docs.sqlalchemy.org/en/21/orm/session_state_management.html#refreshing-expiring)
- [Merging](https://docs.sqlalchemy.org/en/21/orm/session_state_management.html#merging)
- [SQLite: savepoints and transactional DDL](https://docs.sqlalchemy.org/en/21/dialects/sqlite.html#serializable-isolation-savepoints-transactional-ddl)
