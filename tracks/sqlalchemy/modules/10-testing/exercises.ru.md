---
title: "Упражнения: 10 · Тестирование"
lang: ru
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

# Упражнения: 10 · Тестирование

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Проверить, что ничего не списано

**Задача:** дополните `test_not_enough_tea`: остаток в **базе** не изменился.

<details>
<summary>Решение</summary>


```python
session.expire_all()
assert session.get(Stock, "Sencha").count == 10
```

Без `expire_all` вернулся бы объект из памяти, а не из базы.


</details>

## 2. Удобный счётчик

**Задача:** сделайте менеджер контекста `max_queries(engine, 1)`, который падает со списком запросов.

<details>
<summary>Решение</summary>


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

## 3. База на процесс

**Задача:** настройте `engine` для `pytest-xdist`.

<details>
<summary>Подсказка</summary>


`os.environ.get("PYTEST_XDIST_WORKER", "main")`.


</details>

<details>
<summary>Решение</summary>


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

`CREATE DATABASE` не работает в транзакции, поэтому нужен `AUTOCOMMIT`.


</details>
