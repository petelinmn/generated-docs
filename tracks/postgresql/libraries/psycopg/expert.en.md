---
title: "psycopg: expert"
lang: en
track: postgresql
kind: library
doc: expert
slug: psycopg
part: 1
tags: [psycopg,python,postgresql,connection-pool,sql-injection]
versions: "psycopg 3.3.9, psycopg-pool 3.3.3, PostgreSQL 17"
status: draft
updated: 2026-11-30
---

# psycopg: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

By default psycopg 3 sends the query and the parameters to the server **separately** (server-side binding): the server sees `$1`, not an interpolated string. Hence differences from psycopg2: commands like `SET` cannot be parameterized, nor can several statements in one parameterized string.

## Reference

| What | API |
|---|---|
| connect | `psycopg.connect(dsn, autocommit=False, row_factory=...)`, `AsyncConnection.connect` |
| execute | `conn.execute`, `cursor.execute`, `executemany` |
| read | `fetchone`, `fetchmany`, `fetchall`, iteration, `stream` |
| row factories | `tuple_row` (default), `dict_row`, `namedtuple_row`, `class_row`, `scalar_row` |
| transactions | `commit`, `rollback`, `transaction()`, `isolation_level`, `autocommit` |
| composition | `sql.SQL`, `sql.Identifier`, `sql.Literal`, `sql.Placeholder` |
| COPY | `cursor.copy`, `write_row`, `write`, `rows` |
| notifications | `LISTEN`/`NOTIFY`, `conn.notifies()` |
| pipeline | `conn.pipeline()`: several queries without waiting for each reply |
| errors | `psycopg.errors.<ErrorName>`, `.sqlstate`, `.diag` |
| pool | `ConnectionPool`, `AsyncConnectionPool`: `min_size`, `max_size`, `timeout`, `max_lifetime`, `max_idle` |

psycopg may prepare a frequently repeated query on the server; this matters with external poolers.

## Async

```python
import asyncio

async def main():
    async with await psycopg.AsyncConnection.connect(os.environ["DATABASE_URL"]) as conn:
        cur = await conn.execute("SELECT %s::int + 1", (41,))
        print(await cur.fetchone())

asyncio.run(main(), loop_factory=asyncio.SelectorEventLoop)   # required on Windows
```

```text
(42,)
```

## Gotchas

### Windows and ProactorEventLoop

A plain `asyncio.run(main())` on Windows raises `InterfaceError: Psycopg cannot use the 'ProactorEventLoop' to run in async mode`.

### A quoted placeholder

`'%s'` substitutes nothing: the server receives the literal `'$1'`.

### with on a connection closes it

Unlike psycopg2, where `with conn` only ended the transaction.

### A SELECT without commit holds a transaction

The connection stays `INTRANS` (`conn.info.transaction_status`) until you commit: that is `idle in transaction` on the server.

## Trade-offs and alternatives

| Library | When |
|---|---|
| psycopg 3 | sync and async code, full SQL control |
| asyncpg | asyncio only, its own API |
| [SQLAlchemy](../sqlalchemy/overview.en.md) | ORM and query builder on top of a driver |
| psycopg2 | existing code; new projects use psycopg 3 |

## Interview questions

**1. Why parameters instead of f-strings?**

<details><summary>Answer</summary>

Values are never interpreted as SQL: no injection or escaping bugs.

</details>

**2. How do you pass a table name?**

<details><summary>Answer</summary>

`sql.Identifier`, preferably with an allow list.

</details>

**3. What happens on leaving `with psycopg.connect(...)`?**

<details><summary>Answer</summary>

Commit or rollback, then close.

</details>

**4. What is `InFailedSqlTransaction`?**

<details><summary>Answer</summary>

A command in an aborted transaction; roll back.

</details>

**5. How do you read 10 million rows?**

<details><summary>Answer</summary>

A server-side cursor or `COPY TO STDOUT`.

</details>

**6. How does a nested `transaction()` differ?**

<details><summary>Answer</summary>

It is a savepoint.

</details>

**7. Trick: why does `execute("SELECT %s", "abc")` fail?**

<details><summary>Answer</summary>

Parameters must be a sequence or a mapping, not a string.

</details>

**8. Why a pool and how big?**

<details><summary>Answer</summary>

Connections are expensive; all pools together must fit in `max_connections`.

</details>

**9. How do you insert a million rows fast?**

<details><summary>Answer</summary>

`COPY`.

</details>

**10. How do you tell database errors apart?**

<details><summary>Answer</summary>

By the class in `psycopg.errors` or `sqlstate`, not by message text.

</details>

## Cheat sheet

- `with psycopg.connect(dsn) as conn`.
- `%s`, `= ANY(%s)`, `sql.Identifier`, `Jsonb`.
- `conn.transaction()`, `cursor.copy`, `ConnectionPool`.

## Related materials

- [SQLAlchemy](../sqlalchemy/overview.en.md)
- [Transactions](../../modules/06-transactions/overview.en.md)

## Sources

- [Differences from psycopg2](https://www.psycopg.org/psycopg3/docs/basic/from_pg2.html)
- [Async support](https://www.psycopg.org/psycopg3/docs/advanced/async.html)
- [SQL composition](https://www.psycopg.org/psycopg3/docs/api/sql.html)
