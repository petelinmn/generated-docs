---
title: "01 · Engine и соединения: экспертная теория"
lang: ru
track: sqlalchemy
kind: module
doc: expert
slug: 01-engine-and-connections
part: 1
tags: [sqlalchemy, engine, connection, transactions, sql-injection]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 01 · Engine и соединения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Пул соединений

Класс пула зависит от базы: для файловой SQLite и серверных СУБД — `QueuePool`, для SQLite в памяти — пул, держащий одно соединение на поток, иначе база исчезала бы.

```python
import os
import tempfile

from sqlalchemy import create_engine, text
from sqlalchemy.exc import TimeoutError
from sqlalchemy.pool import QueuePool

path = os.path.join(tempfile.mkdtemp(), "shop.db").replace("\\", "/")
engine = create_engine(f"sqlite:///{path}", poolclass=QueuePool, pool_size=1, max_overflow=0, pool_timeout=0.2)
print(engine.dialect.name, engine.driver, type(engine.pool).__name__)
print(type(create_engine("sqlite:///:memory:").pool).__name__)

first = engine.connect()
try:
    engine.connect()
except TimeoutError as error:
    print(str(error).split(" (")[0])
first.close()  # returns the connection to the pool, does not close it
with engine.connect() as second:
    print(second.execute(text("SELECT 1")).scalar_one())
engine.dispose()
```

```text
sqlite pysqlite QueuePool
SingletonThreadPool
QueuePool limit of size 1 overflow 0 reached, connection timed out, timeout 0.20
1
```

| Параметр | Смысл | По умолчанию |
|---|---|---|
| `pool_size` | постоянные соединения | 5 |
| `max_overflow` | временные сверх того | 10 |
| `pool_timeout` | ожидание свободного, с | 30 |
| `pool_recycle` | возраст, после которого соединение заменяется | −1 (нет) |
| `pool_pre_ping` | проверять соединение перед выдачей | `False` |

`close()` возвращает соединение в пул с откатом; `engine.dispose()` закрывает все. Пул не наследуют между процессами: после `fork` вызывают `engine.dispose(close=False)`.

## Autobegin

Соединение само открывает транзакцию при первом `execute`.

```python
from sqlalchemy import create_engine, text

engine = create_engine("sqlite:///:memory:")
with engine.connect() as conn:
    print(conn.in_transaction())
    conn.execute(text("SELECT 1"))
    print(conn.in_transaction())  # a transaction started implicitly
    try:
        conn.begin()
    except Exception as error:
        print(type(error).__name__)
    conn.commit()
    with conn.begin():
        print(conn.execute(text("SELECT 2")).scalar_one())
```

```text
False
True
InvalidRequestError
2
```

Поэтому «без `commit`» означает откат, а `begin()` после запроса — ошибка.

## Подвох: двоеточие и пропущенный параметр

```python
from sqlalchemy import create_engine, text

engine = create_engine("sqlite:///:memory:")
with engine.connect() as conn:
    print(conn.execute(text(r"SELECT 'at 10\:30', :n"), {"n": 1}).one())
    try:
        conn.execute(text("SELECT :a, :b"), {"a": 1})
    except Exception as error:
        print(type(error).__name__, "|", str(error).split("\n")[0])
```

```text
('at 10:30', 1)
StatementError | (sqlalchemy.exc.InvalidRequestError) A value is required for bind parameter 'b'
```

Двоеточие внутри строки SQL экранируют обратной косой чертой. Пропущенный параметр — ошибка до обращения к базе.

## Уровень изоляции

`create_engine(..., isolation_level="SERIALIZABLE")` или `conn.execution_options(isolation_level=…)` до начала транзакции. Значение `AUTOCOMMIT` выполняет каждый оператор отдельно: нужно для `CREATE DATABASE` или `VACUUM` в PostgreSQL.

## Справочник

| Вызов | Что даёт |
|---|---|
| `engine.connect()` | соединение, фиксация вручную |
| `engine.begin()` | соединение в транзакции |
| `conn.begin()`, `conn.begin_nested()` | транзакция, savepoint |
| `conn.execute(stmt, params)` | выполнить конструкцию SQLAlchemy |
| `conn.exec_driver_sql(sql)` | строка напрямую драйверу |
| `conn.execution_options(...)` | изоляция, `yield_per`, `stream_results` |
| `conn.run_sync` | только в asyncio |

## Вопросы с собеседований

<details>
<summary>Что делает `create_engine`?</summary>


Создаёт объект с диалектом и пулом; соединение открывается при первом использовании.


</details>

<details>
<summary>Зачем пул соединений?</summary>


Открытие соединения дорого, а число соединений у сервера ограничено.


</details>

<details>
<summary>Чем `begin()` отличается от `connect()`?</summary>


`begin()` фиксирует транзакцию сам при успешном выходе.


</details>

<details>
<summary>Что происходит с незафиксированными изменениями при закрытии?</summary>


Откатываются.


</details>

<details>
<summary>Как защититься от SQL-инъекции?</summary>


Параметры; имена объектов — из белого списка.


</details>

<details>
<summary>Что такое `pool_pre_ping`?</summary>


Проверочный запрос перед выдачей: мёртвое соединение заменяется.


</details>

<details>
<summary>Что такое savepoint?</summary>


Точка внутри транзакции, до которой можно откатиться.


</details>

<details>
<summary>Что такое диалект?</summary>


Слой, учитывающий особенности СУБД и драйвера: SQL, типы, параметры.


</details>

<details>
<summary>Как посмотреть выполняемый SQL?</summary>


`echo=True` или логгер `sqlalchemy.engine`.


</details>

<details>
<summary>Почему пул исчерпывается?</summary>


Соединения не закрывают или транзакции длятся долго; нагрузка больше `pool_size + max_overflow`.


</details>

## Чек-лист code review

- Один engine на процесс.
- Соединения в `with`.
- Все значения — параметрами.
- Транзакция не охватывает сетевые вызовы.
- Размер пула согласован с лимитом сервера и числом процессов.
- Пароль из окружения и не попадает в журнал.

## Связанные материалы

- [Трек SQL](../../../sql/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)
- [Entity Framework Core](../../../entity-framework-core/overview.ru.md)
- [Модели Django](../../../django/modules/03-models-and-migrations/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [Connection Pooling](https://docs.sqlalchemy.org/en/21/core/pooling.html)
- [Setting Transaction Isolation Levels](https://docs.sqlalchemy.org/en/21/core/connections.html#setting-transaction-isolation-levels-including-dbapi-autocommit)
- [Textual SQL](https://docs.sqlalchemy.org/en/21/core/sqlelement.html#sqlalchemy.sql.expression.text)
