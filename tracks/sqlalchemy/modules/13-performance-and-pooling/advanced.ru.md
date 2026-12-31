---
title: "13 · Производительность и пул: продвинутая теория"
lang: ru
track: sqlalchemy
kind: module
doc: advanced
slug: 13-performance-and-pooling
part: 3
tags: [sqlalchemy, performance, connection-pool, bulk-insert, caching]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 13 · Производительность и пул: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Кэш компиляции

Превратить `select(...)` в текст SQL — заметная работа. SQLAlchemy запоминает результат по структуре запроса, а не по значениям:

```python
import logging
import re

from sqlalchemy import Column, Integer, MetaData, String, Table, create_engine, literal_column, select

engine = create_engine("sqlite:///:memory:")
tea = Table("tea", MetaData(), Column("id", Integer, primary_key=True), Column("name", String))
tea.create(engine)
keys = []


class Notes(logging.Handler):
    def emit(self, record):
        if found := re.search(r"\[(generated|cached|no key)[^\]]*\]", record.getMessage()):
            keys.append(found[1])


logging.getLogger("sqlalchemy.engine").addHandler(Notes())
logging.getLogger("sqlalchemy.engine").setLevel(logging.INFO)
logging.getLogger("sqlalchemy.engine").propagate = False

with engine.connect() as connection:
    for title, build in (
        ("a parameter", lambda n: select(tea).where(tea.c.id == n)),
        ("a value inside the text", lambda n: select(tea).where(literal_column(f"{n} = tea.id"))),
        ("IN of different length", lambda n: select(tea).where(tea.c.id.in_(range(n)))),
    ):
        keys.clear()
        for n in range(1, 5):
            connection.execute(build(n))
        print(f"{title}: {keys}")
```

```text
a parameter: ['generated', 'cached', 'cached', 'cached']
a value inside the text: ['generated', 'generated', 'generated', 'generated']
IN of different length: ['generated', 'cached', 'cached', 'cached']
```

- Параметр не входит в ключ: со второго раза — `cached`.
- Значение, вклеенное в текст, каждый раз даёт новый запрос: компиляция заново, кэш забит, плюс риск инъекции.
- `IN` любой длины SQLAlchemy разворачивает уже после кэша.

Размер кэша — 500 запросов (`query_cache_size` у `create_engine`). В журнале движка пометки `[generated in …]` и `[cached since …]` показывают, работает ли он.

## Оборванные соединения

```python
from sqlalchemy import create_engine, text
from sqlalchemy.exc import OperationalError

URL = "postgresql+psycopg://postgres:postgres@127.0.0.1:5432/postgres"
admin = create_engine(URL, isolation_level="AUTOCOMMIT")

for pre_ping in (False, True):
    engine = create_engine(URL, pool_pre_ping=pre_ping)
    with engine.connect() as connection:
        pid = connection.scalar(text("SELECT pg_backend_pid()"))
    with admin.connect() as connection:  # as if the server or a firewall dropped the connection
        connection.execute(text("SELECT pg_terminate_backend(:pid)"), {"pid": pid})
    try:
        with engine.connect() as connection:
            print(f"pool_pre_ping={pre_ping}: answer", connection.scalar(text("SELECT 1")))
    except OperationalError as error:
        print(f"pool_pre_ping={pre_ping}: {type(error.orig).__name__}, invalidated={error.connection_invalidated}")
```

```text
pool_pre_ping=False: AdminShutdown, invalidated=True
pool_pre_ping=True: answer 1
```

База перезапустилась или межсетевой экран закрыл молчащее соединение, а пул об этом не знает. `pool_pre_ping=True` проверяет соединение перед выдачей ценой одной короткой поездки. Без него первый запрос упадёт, но пул отметит соединения негодными и дальше откроет новые. `pool_recycle=1800` закрывает соединения старше получаса — полезно, если прокси обрывает их по времени.

## Связанные материалы

- [Engine и соединения](../01-engine-and-connections/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [Производительность и EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Производительность Django ORM](../../../django/modules/11-orm-performance/overview.ru.md)
- [Производительность EF Core](../../../entity-framework-core/modules/13-performance/overview.ru.md)
- [Производительность баз в Rust](../../../rust-databases/modules/09-performance/overview.ru.md)

## Источники

- [SQL compilation caching](https://docs.sqlalchemy.org/en/21/core/connections.html#sql-compilation-caching)
- [Dealing with disconnects](https://docs.sqlalchemy.org/en/21/core/pooling.html#dealing-with-disconnects)
