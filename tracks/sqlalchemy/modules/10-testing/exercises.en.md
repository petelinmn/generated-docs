---
title: "Exercises: 10 · Testing"
lang: en
track: sqlalchemy
kind: module
doc: exercises
slug: 10-testing
part: 2
tags: [sqlalchemy, testing, pytest, fixtures, transactions, n-plus-one]
versions: "SQLAlchemy 2.1, pytest 9; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 10 · Testing

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Checking that nothing was written off

**Task:** extend `test_not_enough_tea`: the remainder in the **database** did not change.

<details>
<summary>Solution</summary>


```python
session.expire_all()
assert session.get(Stock, "Sencha").count == 10
```

Without `expire_all` the object from memory and not from the database would be returned.


</details>

## 2. A convenient counter

**Task:** make a context manager `max_queries(engine, 1)` that fails with a list of queries.

<details>
<summary>Solution</summary>


```python
@contextmanager
def max_queries(engine, limit):
    seen = []

    def record(conn, cursor, statement, *args):
        if not statement.startswith("SAVEPOINT"):
            seen.append(statement)

    event.listen(engine, "before_cursor_execute", record)
    try:
        yield
    finally:
        event.remove(engine, "before_cursor_execute", record)
    assert len(seen) <= limit, "\n".join(seen)
```


</details>

## 3. A database per process

**Task:** set `engine` up for `pytest-xdist`.

<details>
<summary>Hint</summary>


`os.environ.get("PYTEST_XDIST_WORKER", "main")`.


</details>

<details>
<summary>Solution</summary>


```python
@pytest.fixture(scope="session")
def engine():
    worker = os.environ.get("PYTEST_XDIST_WORKER", "main")
    url = make_url(os.environ["TEST_DATABASE_URL"])
    name = f"{url.database}_{worker}"
    admin = create_engine(url, isolation_level="AUTOCOMMIT")
    with admin.connect() as connection:
        connection.execute(text(f'DROP DATABASE IF EXISTS "{name}"'))
        connection.execute(text(f'CREATE DATABASE "{name}"'))
    engine = create_engine(url.set(database=name))
    Base.metadata.create_all(engine)
    yield engine
    engine.dispose()
```

`CREATE DATABASE` does not work in a transaction, so `AUTOCOMMIT` is needed.


</details>
