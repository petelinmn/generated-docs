---
title: "04 · Сессия: базовая теория"
lang: ru
track: sqlalchemy
kind: module
doc: basics
slug: 04-session
part: 1
tags: [sqlalchemy, session, unit-of-work, identity-map, transactions]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 04 · Сессия: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-orm-mapping/basics.ru.md), [транзакции](../01-engine-and-connections/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 03](../03-orm-mapping/basics.ru.md) объекты «Лавки чая» добавляли в `Session` и сохраняли через `commit`. Дальше возникают вопросы: когда именно уходит SQL, почему два запроса вернули один объект, что станет с объектом после ошибки. Ответы — в устройстве сессии. К концу модуля читатель умеет:

- определять состояние объекта;
- различать `flush`, `commit` и `rollback`;
- правильно ограничивать время жизни сессии.

## Модель: черновик и чистовик

**Единица работы** (unit of work) — накопление изменений с последующей записью разом. Сессия — это черновик: в нём создают, меняют и удаляют объекты, а в базу всё переносится в нужном порядке.

```mermaid
stateDiagram-v2
  [*] --> transient: Product()
  transient --> pending: add
  pending --> persistent: flush
  persistent --> deleted: delete + flush
  persistent --> detached: close
  detached --> persistent: add
```

| Состояние | Значение |
|---|---|
| transient | обычный объект, сессия о нём не знает |
| pending | добавлен, строки ещё нет |
| persistent | связан со строкой и сессией |
| deleted | удалён в ещё не зафиксированной транзакции |
| detached | строка есть, сессии нет |

## Подготовка

Файл `db.py`: модель, `engine`, печать отправленного SQL и пересоздание таблиц.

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

## От нового объекта до записи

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

Разбор:

- `add` не отправил SQL: объект только поставлен в очередь, `id` ещё нет.
- `flush` выполнил `INSERT`, и `id` стал известен. Транзакция ещё открыта: другие соединения строки не видят.
- `commit` зафиксировал транзакцию и пометил атрибуты **устаревшими**: чтение `name` вызвало `SELECT`.
- Изменение атрибута попало в `dirty`; `UPDATE` ушёл при `commit`.
- После выхода из `with` объект отсоединён.

`flush` выполняется и сам — перед запросом (**autoflush**), чтобы запрос видел несохранённые изменения.

## Одна строка — один объект

```python
from sqlalchemy import select
from sqlalchemy.orm import Session

from db import Product, engine, reset

reset()
with Session(engine) as session, session.begin():
    session.add_all([Product(name="Sencha", stock=5), Product(name="Assam", stock=2)])

with Session(engine) as session:
    first = session.get(Product, 1)
    second = session.get(Product, 1)
    print("same object:", first is second)
    third = session.scalars(select(Product).where(Product.name == "Sencha")).one()
    print("after query:", third is first)

with Session(engine) as other:
    print("other session:", other.get(Product, 1) is first)
```

```bash
python identity.py
```

```text
    SQL: INSERT ('Sencha', 5)
    SQL: INSERT ('Assam', 2)
    SQL: SELECT (1,)
same object: True
    SQL: SELECT ('Sencha',)
after query: True
    SQL: SELECT (1,)
other session: False
```

**Identity map** — словарь сессии «первичный ключ → объект». Второй `get` не обращался к базе. Запрос по имени отправил `SELECT`, но вернул уже известный объект. Поэтому две части кода в одной сессии не получат две расходящиеся копии. У другой сессии свой словарь и свой объект.

## Ошибки и откат

```python
from sqlalchemy import func, select
from sqlalchemy.exc import IntegrityError, PendingRollbackError
from sqlalchemy.orm import Session

from db import Product, engine, reset

reset()
with Session(engine) as session, session.begin():
    session.add(Product(name="Sencha", stock=5))

with Session(engine) as session:
    session.add(Product(name="Sencha"))
    try:
        session.flush()
    except IntegrityError as error:
        print(type(error).__name__, error.orig)
    try:
        session.get(Product, 1)
    except PendingRollbackError:
        print("PendingRollbackError")
    session.rollback()
    print(session.scalar(select(func.count()).select_from(Product)))

try:
    with Session(engine) as session, session.begin():
        session.add(Product(name="Assam"))
        session.flush()
        raise RuntimeError("payment failed")
except RuntimeError as error:
    print(error)

with Session(engine) as session:
    print(session.scalars(select(Product.name)).all())
```

```bash
python rollback.py
```

```text
    SQL: INSERT ('Sencha', 5)
    SQL: INSERT ('Sencha', 0)
IntegrityError UNIQUE constraint failed: product.name
PendingRollbackError
    SQL: SELECT ()
1
    SQL: INSERT ('Assam', 0)
payment failed
    SQL: SELECT ()
['Sencha']
```

- После неудачного `flush` сессия отказывается работать, пока не вызван `rollback`.
- Конструкция `with Session(engine) as session, session.begin()` фиксирует транзакцию при успехе и откатывает при любом исключении. `Assam` не сохранился.

## Когда использовать

Обычное правило: **одна сессия на одну операцию** — веб-запрос, команду, задачу. Сессия не предназначена для одновременного использования из нескольких потоков или задач asyncio.

| Подход | Подходит | Не подходит |
|---|---|---|
| сессия на операцию | веб, фоновые задачи | — |
| одна сессия на всё приложение | — | накапливает объекты и старые данные |
| соединение Core | массовые операции, отчёты | изменения связанных объектов |

## Попробуйте сами

<details>
<summary>Перед `session.commit()` в `states.py` выполните `session.rollback()`. Останется ли товар?</summary>


Нет. `flush` записал строку внутри транзакции, и откат её отменил; объект вернётся в состояние transient.


</details>

<details>
<summary>Что напечатает `identity.py`, если между двумя `get` вызвать `session.expunge_all()`?</summary>


`same object: False`: словарь очищен, второй `get` отправит `SELECT` и создаст новый объект.


</details>

## Ошибки новичка

- ❌ Считать `flush` сохранением → ✅ без `commit` данных нет.
- ❌ Ловить ошибку `flush` и продолжать → ✅ `rollback`.
- ❌ Глобальная сессия → ✅ сессия на операцию.
- ❌ `commit` внутри каждой функции → ✅ границу транзакции задаёт вызывающий.

## Итоги

- Сессия накапливает изменения и пишет их при `flush`.
- `commit` фиксирует, `rollback` отменяет.
- Identity map даёт один объект на строку в пределах сессии.
- После `commit` данные читаются заново.

**Дальше:** товар принадлежит категории, заказ состоит из позиций. Как сессия ведёт связанные объекты — [модуль 05](../05-relationships/overview.ru.md).

## Связанные материалы

- [Отображение ORM](../03-orm-mapping/overview.ru.md)
- [Связи](../05-relationships/overview.ru.md)
- [Отслеживание изменений в EF Core](../../../entity-framework-core/modules/08-change-tracking/overview.ru.md)

## Источники

- [Session basics](https://docs.sqlalchemy.org/en/21/orm/session_basics.html)
- [Object states](https://docs.sqlalchemy.org/en/21/orm/session_state_management.html)
- [Transactions and connection management](https://docs.sqlalchemy.org/en/21/orm/session_transaction.html)
