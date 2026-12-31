---
title: "13 · Performance and pooling: advanced"
lang: en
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

# 13 · Performance and pooling: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## The compilation cache

Turning a `select(...)` into SQL text is noticeable work. SQLAlchemy remembers the result by the structure of a query and not by its values:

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

- A parameter is not in the key: from the second time it is `cached`.
- A value glued into the text gives a new query every time: compiled again, the cache is clogged, plus the risk of an injection.
- SQLAlchemy expands an `IN` of any length after the cache.

The size of the cache is 500 queries (`query_cache_size` of `create_engine`). In the engine's log the marks `[generated in …]` and `[cached since …]` show whether it works.

## Broken connections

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

The database restarted or a firewall closed a silent connection, and the pool does not know. `pool_pre_ping=True` checks a connection before giving it out at the price of one short trip. Without it the first query fails, but the pool marks the connections unusable and opens new ones after that. `pool_recycle=1800` closes connections older than half an hour, which is useful if a proxy cuts them by time.

## Related materials

- [Engine and connections](../01-engine-and-connections/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [Performance and EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.en.md)
- [Django ORM performance](../../../django/modules/11-orm-performance/overview.en.md)
- [EF Core performance](../../../entity-framework-core/modules/13-performance/overview.en.md)
- [Database performance in Rust](../../../rust-databases/modules/09-performance/overview.en.md)

## Sources

- [SQL compilation caching](https://docs.sqlalchemy.org/en/21/core/connections.html#sql-compilation-caching)
- [Dealing with disconnects](https://docs.sqlalchemy.org/en/21/core/pooling.html#dealing-with-disconnects)
