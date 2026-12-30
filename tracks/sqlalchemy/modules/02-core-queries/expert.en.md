---
title: "02 · Core queries: expert"
lang: en
track: sqlalchemy
kind: module
doc: expert
slug: 02-core-queries
part: 1
tags: [sqlalchemy, sql-expression-language, select, join, core]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 02 · Core queries: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Compiling to SQL

A query object is turned into a string by the dialect compiler.

```python
from sqlalchemy import Column, Integer, MetaData, String, Table, select
from sqlalchemy.dialects import mssql, mysql, postgresql, sqlite

t = Table("product", MetaData(), Column("id", Integer), Column("name", String))
query = select(t.c.name).where(t.c.id == 7).limit(3)

for module in (sqlite, postgresql, mysql, mssql):
    print(module.__name__.split(".")[-1], "|", str(query.compile(dialect=module.dialect())).replace("\n", ""))
print(query.compile().params)
print(str(query.compile(compile_kwargs={"literal_binds": True})).replace("\n", ""))
```

```text
sqlite | SELECT product.name FROM product WHERE product.id = ? LIMIT ? OFFSET ?
postgresql | SELECT product.name FROM product WHERE product.id = %(id_1)s::INTEGER  LIMIT %(param_1)s::INTEGER
mysql | SELECT product.name FROM product WHERE product.id = %s  LIMIT %s
mssql | SELECT TOP __[POSTCOMPILE_param_1] product.name FROM product WHERE product.id = :id_1
{'id_1': 7, 'param_1': 3}
SELECT product.name FROM product WHERE product.id = 7 LIMIT 3
```

The parameter style and the limiting syntax differ. `literal_binds` puts values into the text and suits debugging only: such a string must not be executed. The compilation result is cached by the structure of the query, so values do not affect the cache.

## Gotcha: expressions are not booleans

```python
from sqlalchemy import Column, Integer, MetaData, String, Table, select

t = Table("product", MetaData(), Column("id", Integer), Column("name", String), Column("price", Integer))


def show(query):
    print(str(query).split("WHERE")[-1].replace("\n", " ").strip() if "WHERE" in str(query) else "(no WHERE)")


show(select(t).where(t.c.price > 1, t.c.price < 5))
show(select(t).where((t.c.price > 1) & (t.c.price < 5)))
show(select(t).where(t.c.name == None))  # noqa: E711
show(select(t).where(t.c.name.is_not(None)))
show(select(t).where(t.c.id.in_([])))
show(select(t).filter_by(name="x", price=1))
try:
    bool(t.c.price > 1)
except TypeError as error:
    print("TypeError:", error)
try:
    if t.c.price > 1 and t.c.price < 5:
        pass
except TypeError:
    print("TypeError: 'and' cannot combine SQL expressions")
```

```text
product.price > :price_1 AND product.price < :price_2
product.price > :price_1 AND product.price < :price_2
product.name IS NULL
product.name IS NOT NULL
product.id IN (__[POSTCOMPILE_id_1])
product.name = :name_1 AND product.price = :price_1
TypeError: Boolean value of this clause is not defined
TypeError: 'and' cannot combine SQL expressions
```

- Several `where` arguments and `&` give the same thing.
- `== None` becomes `IS NULL`.
- An empty `IN` compiles to a condition that is always false.
- `and` asks the expression for a `bool` and fails.

## Gotcha: no WHERE and no JOIN

```python
from sqlalchemy import Column, Integer, MetaData, String, Table, create_engine, insert, select, update

metadata = MetaData()
t = Table("item", metadata, Column("id", Integer, primary_key=True), Column("name", String))
engine = create_engine("sqlite:///:memory:")
metadata.create_all(engine)

with engine.begin() as conn:
    result = conn.execute(insert(t).values(name="a"))
    print(result.inserted_primary_key)
    conn.execute(insert(t), [{"name": "b"}, {"name": "c"}])
    print("rows touched without WHERE:", conn.execute(update(t).values(name="x")).rowcount)

    a, b = t.alias(), t.alias()
    print(len(conn.execute(select(a.c.id, b.c.id)).all()), "rows from two tables without a join condition")
```

```text
(1,)
rows touched without WHERE: 3
9 rows from two tables without a join condition
```

Neither an `UPDATE` without a condition nor a cartesian product counts as an error. SQLAlchemy warns about the product (`SAWarning`) but runs the query.

## Reflecting an existing schema

A table description can be read from the database.

```python
from sqlalchemy import MetaData, Table, create_engine, select, text

engine = create_engine("sqlite:///:memory:")
with engine.begin() as conn:
    conn.execute(text("CREATE TABLE legacy (code TEXT PRIMARY KEY, total INTEGER)"))
    conn.execute(text("INSERT INTO legacy VALUES ('A', 10)"))

legacy = Table("legacy", MetaData(), autoload_with=engine)
print([(c.name, str(c.type), c.primary_key) for c in legacy.columns])
with engine.connect() as conn:
    print(conn.execute(select(legacy)).all())
```

```text
[('code', 'TEXT', True), ('total', 'INTEGER', False)]
[('A', 10)]
```

Reflection is handy for scripts over someone else's database. In an application the schema is declared explicitly: then it is checked and versioned.

## Reference

| Function | Purpose |
|---|---|
| `select`, `insert`, `update`, `delete` | statements |
| `and_`, `or_`, `not_` | logic |
| `func.name(...)` | any SQL function |
| `case`, `cast`, `literal`, `literal_column` | expressions |
| `union`, `union_all`, `intersect`, `except_` | set operations |
| `distinct`, `limit`, `offset` | query methods |
| `bindparam` | a named parameter |
| `type_coerce` | a type on the Python side |

`literal_column` and `text` put a string into SQL as is: user data must not go there.

## Interview questions

<details>
<summary>Core and ORM: what is the difference?</summary>


Core works with tables and rows, the ORM with objects, tracking changes. The ORM is built on Core.


</details>

<details>
<summary>Why does `column == value` not return a `bool`?</summary>


The operator is overloaded and creates an SQL expression node.


</details>

<details>
<summary>How to get the query text?</summary>


`str(query)` or `query.compile(dialect=…)`.


</details>

<details>
<summary>Does Core protect against injection?</summary>


Values, yes. Strings in `text` and `literal_column`, no.


</details>

<details>
<summary>What does `create_all` do?</summary>


Creates missing tables without changing existing ones.


</details>

<details>
<summary>`where` and `having`?</summary>


The first filters rows before grouping, the second filters groups.


</details>

<details>
<summary>How to insert a row and get its `id`?</summary>


`result.inserted_primary_key` or `returning`.


</details>

<details>
<summary>What is a bound parameter?</summary>


A value passed separately from the query text.


</details>

<details>
<summary>How to avoid N round trips when inserting N rows?</summary>


Pass a list of dictionaries in one `execute`.


</details>

<details>
<summary>What is a CTE and why?</summary>


A named `WITH` subquery: readability, reuse, recursion.


</details>

## Code review checklist

- `update` and `delete` have a `where` or are explicitly justified.
- No `and`, `or` between expressions.
- User data do not reach `text` or `literal_column`.
- An empty filter and an absent one are distinguished.
- Lists are inserted with one call.

## Related materials

- [01 · Engine and connections](../01-engine-and-connections/overview.en.md)
- [SQL track](../../../sql/overview.en.md)
- [pandas](../../../pandas/overview.en.md)

## Sources

- [SQL Statements and Expressions API](https://docs.sqlalchemy.org/en/21/core/expression_api.html)
- [FAQ: rendering SQL with bound parameters](https://docs.sqlalchemy.org/en/21/faq/sqlexpressions.html)
- [Reflecting Database Objects](https://docs.sqlalchemy.org/en/21/core/reflection.html)
