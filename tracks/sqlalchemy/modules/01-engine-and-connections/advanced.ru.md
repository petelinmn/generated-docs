---
title: "01 · Engine и соединения: продвинутая теория"
lang: ru
track: sqlalchemy
kind: module
doc: advanced
slug: 01-engine-and-connections
part: 1
tags: [sqlalchemy, engine, connection, transactions, sql-injection]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 01 · Engine и соединения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Чтение результата

`CursorResult` читается один раз. Способ чтения выражает ожидание о числе строк.

```python
from sqlalchemy import create_engine, text
from sqlalchemy.exc import MultipleResultsFound, NoResultFound

engine = create_engine("sqlite:///:memory:")
with engine.begin() as conn:
    conn.execute(text("CREATE TABLE p (id INTEGER, name TEXT)"))
    conn.execute(text("INSERT INTO p VALUES (1, 'Sencha'), (2, 'Assam')"))

query = text("SELECT id, name FROM p ORDER BY id")
with engine.connect() as conn:
    print(conn.execute(query).all())
    print(conn.execute(query).first())
    print(conn.execute(query).scalars().all())
    print(conn.execute(query).mappings().all())
    result = conn.execute(query)
    print([tuple(part) for part in result.fetchmany(1)], len(result.all()), result.all())
    for sql in ["SELECT id FROM p", "SELECT id FROM p WHERE id = 9"]:
        try:
            conn.execute(text(sql)).scalar_one()
        except (MultipleResultsFound, NoResultFound) as error:
            print(type(error).__name__)
    print(conn.execute(text("SELECT id FROM p WHERE id = 9")).scalar_one_or_none())
    print(conn.execute(text("UPDATE p SET name = upper(name)")).rowcount)
```

```text
[(1, 'Sencha'), (2, 'Assam')]
(1, 'Sencha')
[1, 2]
[{'id': 1, 'name': 'Sencha'}, {'id': 2, 'name': 'Assam'}]
[(1, 'Sencha')] 1 []
MultipleResultsFound
NoResultFound
None
2
```

- `scalar_one` требует ровно одну строку, `scalar_one_or_none` допускает отсутствие.
- `scalars()` берёт первый столбец, `mappings()` даёт словари.
- После чтения всех строк повторный `all()` пуст.
- `rowcount` у `UPDATE` и `DELETE` — число затронутых строк.

## Частичный откат: savepoint

`begin_nested()` ставит точку сохранения внутри транзакции: ошибка откатывает только её. Для SQLite нужна настройка, без неё встроенный драйвер `sqlite3` сам управляет `BEGIN` и savepoint ведут себя неверно.

```python
from sqlalchemy import create_engine, event, text
from sqlalchemy.exc import IntegrityError

engine = create_engine("sqlite:///:memory:")


# the standard SQLite recipe: let SQLAlchemy control BEGIN so that SAVEPOINT works
@event.listens_for(engine, "connect")
def on_connect(dbapi_connection, record):
    dbapi_connection.isolation_level = None


@event.listens_for(engine, "begin")
def on_begin(conn):
    conn.exec_driver_sql("BEGIN")


with engine.begin() as conn:
    conn.execute(text("CREATE TABLE tag (name TEXT UNIQUE)"))
    for name in ["green", "black", "green", "japan"]:
        try:
            with conn.begin_nested():  # SAVEPOINT
                conn.execute(text("INSERT INTO tag VALUES (:name)"), {"name": name})
        except IntegrityError as error:
            print("skipped", name, "|", error.orig)

with engine.connect() as conn:
    print(conn.execute(text("SELECT name FROM tag")).scalars().all())
```

```text
skipped green | UNIQUE constraint failed: tag.name
['green', 'black', 'japan']
```

`error.orig` — исходное исключение драйвера. Ошибки драйвера SQLAlchemy оборачивает в свои: `IntegrityError`, `OperationalError`, `ProgrammingError`.

## Что на самом деле уходит в базу

Параметр `echo=True` у `create_engine` или логгер `sqlalchemy.engine` показывают SQL и параметры.

```python
import logging
import sys

from sqlalchemy import create_engine, text

logging.basicConfig(stream=sys.stdout, format="%(message)s")
engine = create_engine("sqlite:///:memory:")
engine.connect().close()  # first connect: dialect initialisation, not interesting here
logging.getLogger("sqlalchemy.engine").setLevel(logging.INFO)
with engine.connect() as conn:  # the log level is read when a connection is created
    conn.execute(text("SELECT :a + :b"), {"a": 2, "b": 3})
```

```text
BEGIN (implicit)
SELECT ? + ?
[generated in 0.00074s] (2, 3)
ROLLBACK
```

`:a` превратился в `?` — так параметры пишет драйвер SQLite. Диалект переводит запрос в форму драйвера. В production журнал SQL с параметрами может содержать персональные данные.

## Типичные ошибки

- Перехватить ошибку внутри `engine.begin()` и продолжить: транзакция в PostgreSQL уже прервана — нужен savepoint.
- Держать транзакцию открытой во время вызова внешнего сервиса.
- Читать огромный результат целиком вместо `yield_per`.

## Связанные материалы

- [Трек SQL](../../../sql/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)
- [Entity Framework Core](../../../entity-framework-core/overview.ru.md)
- [Модели Django](../../../django/modules/03-models-and-migrations/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [Working with Connections](https://docs.sqlalchemy.org/en/21/core/connections.html)
- [SQLite dialect: transactions](https://docs.sqlalchemy.org/en/21/dialects/sqlite.html)
- [Configuring Logging](https://docs.sqlalchemy.org/en/21/core/engines.html#configuring-logging)
