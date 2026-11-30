---
title: "SQLAlchemy: advanced"
lang: en
track: postgresql
kind: library
doc: advanced
slug: sqlalchemy
part: 2
tags: [sqlalchemy,orm,python,n-plus-one,unit-of-work]
versions: "SQLAlchemy 2.1.9, psycopg 3.3.9, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# SQLAlchemy: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Models and data come from [basics](basics.en.md).

## The N+1 problem

Lazy loading issues a query per object. Count the queries:

```python
queries = []
event.listen(engine, "before_cursor_execute", lambda *args: queries.append(args[2]))

def count(*opts):
    queries.clear()
    with Session(engine) as s:
        authors = s.scalars(select(Author).options(*opts).order_by(Author.name)).unique().all()
        [len(a.books) for a in authors]
    return len(queries)

print("lazy", count())
print("selectin", count(selectinload(Author.books)))
print("joined", count(joinedload(Author.books)))
```

```text
lazy 3
selectin 2
joined 1
```

Lazy loading costs 1 + the number of authors. `selectinload` runs a second query with `IN` and suits collections; `joinedload` joins into one query and suits many-to-one. With `joinedload` of a collection you must call `unique()`, otherwise `InvalidRequestError`.

## Object state after commit

By default `commit` expires objects (`expire_on_commit=True`): the next attribute access queries again. Outside the session it fails:

```python
with Session(engine) as s:
    a = s.scalars(select(Author).where(Author.name == "Ann")).one()
    s.commit()
a.name
```

```text
DetachedInstanceError: Instance <Author at 0x...> is not bound to a Session; attribute refresh operation cannot proceed
```

The same happens with an unloaded relationship after the session closes: `lazy load operation of attribute 'books' cannot proceed`. Fixes: load what you need up front, return plain structures from the data layer, or `expire_on_commit=False`.

## An error during flush

After a failed `flush` the session is unusable until `rollback`:

```python
with Session(engine) as s:
    s.add(Author(name="Ann"))
    try:
        s.flush()
    except Exception as e:
        print(type(e).__name__, type(e.orig).__name__)
    try:
        s.execute(text("select 1"))
    except Exception as e:
        print(type(e).__name__)
    s.rollback()
    print(s.execute(text("select :x + 1"), {"x": 1}).scalar())
```

```text
IntegrityError UniqueViolation
PendingRollbackError
2
```

`e.orig` is the original driver exception.

## Core: connections and upsert

`engine.connect()` does not commit by itself; `engine.begin()` does:

```python
with engine.connect() as c:
    c.execute(insert(Author).values(name="NoCommit"))   # rolled back on exit
with engine.begin() as c:
    c.execute(insert(Author), [{"name": "C1"}, {"name": "C2"}])

from sqlalchemy.dialects.postgresql import insert as pg_insert
with engine.begin() as c:
    c.execute(pg_insert(Author).values(name="Ann").on_conflict_do_nothing(index_elements=["name"]))
```

## Best practices

- Choose the loading strategy explicitly per query; count queries in tests.
- Keep transactions short.
- Do bulk work with `insert`/`update` expressions rather than object by object.
- Size the pool to `max_connections`; defaults are `pool_size=5`, `max_overflow=10`, 30 s wait.

## Common mistakes

- ❌ Handing ORM objects outside the session → ✅ load or convert them.
- ❌ Concatenating SQL into `text()` → ✅ `:name` parameters.

## Related materials

- [Performance](../../modules/09-performance-explain/overview.en.md)
- [Transactions](../../modules/06-transactions/overview.en.md)

## Sources

- [Relationship Loading Techniques](https://docs.sqlalchemy.org/en/21/orm/queryguide/relationships.html)
- [Session Basics](https://docs.sqlalchemy.org/en/21/orm/session_basics.html)
