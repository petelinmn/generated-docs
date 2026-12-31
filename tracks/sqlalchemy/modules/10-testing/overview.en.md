---
title: "10 · Testing"
lang: en
track: sqlalchemy
kind: module
doc: overview
slug: 10-testing
part: 2
levels: [1, 2, 3, 4]
tags: [sqlalchemy, testing, pytest, fixtures, transactions, n-plus-one]
versions: "SQLAlchemy 2.1, pytest 9; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 10 · Testing

🌐 [Русский](overview.ru.md) · **English**

> A test puts data into a real database inside a transaction and rolls it back at the end. The next test starts from a clean sheet, and tables are created once.

## In short

The module checks placing an order on PostgreSQL: isolation with a transaction, a counter of queries, a race for the last packs of tea.

## Key ideas

- Test on the same DBMS as in production.
- An outer transaction and a savepoint cancel even a `commit` inside the code.
- Every test prepares its own data.
- The number of queries is a result too.
- Races are checked without a shared transaction, with real connections.

## Minimal example

The `session` fixture; the rest of the code is in [the basics](basics.en.md):

```python
@pytest.fixture
def session(engine):
    with engine.connect() as connection:
        outer = connection.begin()
        with Session(connection, join_transaction_mode="create_savepoint") as session:
            yield session
        outer.rollback()
```

## When to use it and when not

| What is checked | How |
|---|---|
| calculating a discount | an ordinary test without a database |
| queries, constraints, relationships | a database and a rollback |
| locks, races | a database without a rollback, separate cleaning |
| migrations | [migration tests](../08-alembic/expert.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a transaction per test, savepoints, database constraints |
| [2. Advanced](advanced.en.md) | the number of queries, SQLite against PostgreSQL, asynchronous tests |
| [3. Expert](expert.en.md) | races, running in parallel, `join_transaction_mode`, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn sqlalchemy 10-testing level 5` |
| 6. Tests | not created yet — `/learn sqlalchemy 10-testing level 6` |

## Related materials

- [The session](../04-session/overview.en.md)
- [Alembic migrations](../08-alembic/overview.en.md)
- [Testing FastAPI](../../../fastapi/modules/09-testing/overview.en.md)
- [Testing Django](../../../django/modules/08-testing/overview.en.md)
- [Testing with EF Core](../../../entity-framework-core/modules/14-testing/overview.en.md)
