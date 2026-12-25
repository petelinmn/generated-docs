---
title: "psycopg: экспертная теория"
lang: ru
track: postgresql
kind: library
doc: expert
slug: psycopg
part: 1
tags: [psycopg,python,postgresql,connection-pool,sql-injection]
versions: "psycopg 3.3.9, psycopg-pool 3.3.3, PostgreSQL 17"
status: draft
updated: 2026-12-25
---

# psycopg: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

psycopg 3 по умолчанию передаёт запрос и параметры серверу **раздельно** (server-side binding): сервер видит `$1`, а не вставленную строку. Отсюда отличия от psycopg2: нельзя параметризовать команды вроде `SET` и несколько операторов в одной строке с параметрами.

## Справочник

| Что | API |
|---|---|
| соединение | `psycopg.connect(dsn, autocommit=False, row_factory=...)`, `AsyncConnection.connect` |
| выполнение | `conn.execute`, `cursor.execute`, `executemany` |
| чтение | `fetchone`, `fetchmany`, `fetchall`, итерация, `stream` |
| фабрики строк | `tuple_row` (по умолчанию), `dict_row`, `namedtuple_row`, `class_row`, `scalar_row` |
| транзакции | `commit`, `rollback`, `transaction()`, `isolation_level`, `autocommit` |
| композиция | `sql.SQL`, `sql.Identifier`, `sql.Literal`, `sql.Placeholder` |
| COPY | `cursor.copy`, `write_row`, `write`, `rows` |
| уведомления | `LISTEN`/`NOTIFY`, `conn.notifies()` |
| pipeline | `conn.pipeline()` — несколько запросов без ожидания каждого ответа |
| ошибки | `psycopg.errors.<ИмяОшибки>`, `.sqlstate`, `.diag` |
| пул | `ConnectionPool`, `AsyncConnectionPool`: `min_size`, `max_size`, `timeout`, `max_lifetime`, `max_idle` |

Часто повторяющийся запрос psycopg может подготовить на сервере (prepared statements); это важно при использовании внешних пулеров.

## Асинхронность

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

## Уведомления, pipeline и подготовленные запросы

```python
from psycopg.rows import class_row, scalar_row
from dataclasses import dataclass

@dataclass
class Item:
    id: int
    name: str

with psycopg.connect(os.environ["DATABASE_URL"], autocommit=True) as c:
    c.execute("CREATE TEMP TABLE it (id int, name text)")
    with c.pipeline():                       # statements are sent without waiting for each reply
        for i in range(3):
            c.execute("INSERT INTO it VALUES (%s, %s)", (i, f"n{i}"))
    with c.cursor(row_factory=class_row(Item)) as cur:
        print(cur.execute("SELECT * FROM it ORDER BY id LIMIT 1").fetchone())
    with c.cursor(row_factory=scalar_row) as cur:
        print(cur.execute("SELECT count(*) FROM it").fetchone())

    c.execute("LISTEN jobs")
    c.execute("SELECT pg_notify(%s, %s)", ("jobs", "hello"))   # NOTIFY itself takes no parameters
    print([n.payload for n in c.notifies(timeout=1)])
    print(c.prepare_threshold)
```

```text
Item(id=0, name='n0')
3
['hello']
5
```

- `SET` и `NOTIFY` не принимают серверные параметры: используйте `set_config()` и `pg_notify()`.
- Уведомление, отправленное до `LISTEN`, не доставляется.
- Запрос, выполненный более `prepare_threshold` раз (по умолчанию 5), подготавливается на сервере. С PgBouncer это требует PgBouncer 1.22+ с `max_prepared_statements > 0` и libpq 17+; иначе задайте `prepare_threshold=None`.
- Режим pipeline в документации помечен как экспериментальный.

## Подвохи

### Windows и ProactorEventLoop

Обычный `asyncio.run(main())` на Windows даёт `InterfaceError: Psycopg cannot use the 'ProactorEventLoop' to run in async mode`.

### Плейсхолдер в кавычках

`'%s'` не подставляет значение: сервер получает литерал `'$1'`.

### with у соединения закрывает его

В отличие от psycopg2, где `with conn` только завершал транзакцию.

### SELECT без commit держит транзакцию

Соединение остаётся `INTRANS` (`conn.info.transaction_status`), пока вы не зафиксируете, — это `idle in transaction` на сервере.

## Компромиссы и альтернативы

| Библиотека | Когда |
|---|---|
| psycopg 3 | синхронный и асинхронный код, полный контроль SQL |
| asyncpg | только asyncio, свой API |
| [SQLAlchemy](../sqlalchemy/overview.ru.md) | ORM и построитель запросов поверх драйвера |
| psycopg2 | существующий код; новые проекты — psycopg 3 |

## Вопросы с собеседований

**1. Почему параметры, а не f-строки?**

<details><summary>Ответ</summary>

Значения не интерпретируются как SQL: нет инъекций и ошибок экранирования.

</details>

**2. Как передать имя таблицы?**

<details><summary>Ответ</summary>

`sql.Identifier`, желательно с белым списком.

</details>

**3. Что делает выход из `with psycopg.connect(...)`?**

<details><summary>Ответ</summary>

Коммит или откат, затем закрытие.

</details>

**4. Что такое `InFailedSqlTransaction`?**

<details><summary>Ответ</summary>

Команда в прерванной транзакции; нужен откат.

</details>

**5. Как прочитать 10 млн строк?**

<details><summary>Ответ</summary>

Серверный курсор или `COPY TO STDOUT`.

</details>

**6. Чем вложенный `transaction()` отличается от внешнего?**

<details><summary>Ответ</summary>

Это savepoint.

</details>

**7. Подвох: почему `execute("SELECT %s", "abc")` падает?**

<details><summary>Ответ</summary>

Параметры должны быть последовательностью или словарём, а не строкой.

</details>

**8. Зачем пул и как выбрать размер?**

<details><summary>Ответ</summary>

Соединение дорого; суммарный размер всех пулов должен укладываться в `max_connections`.

</details>

**9. Как быстро вставить миллион строк?**

<details><summary>Ответ</summary>

`COPY`.

</details>

**10. Как различать ошибки базы?**

<details><summary>Ответ</summary>

По классу из `psycopg.errors` или `sqlstate`, а не по тексту.

</details>

## Чек-лист code review

- Значения передаются параметрами, имена — через `psycopg.sql`.
- Транзакции имеют явные границы, соединение не остаётся `idle in transaction`.
- Соединения берутся из пула и возвращаются, второе не берётся, пока держится первое.
- Большие выборки читаются серверным курсором, массовая запись идёт через `COPY`.
- Ошибки различаются по классу или `sqlstate`, а не по тексту сообщения.

## Шпаргалка

- `with psycopg.connect(dsn) as conn`.
- `%s`, `= ANY(%s)`, `sql.Identifier`, `Jsonb`.
- `conn.transaction()`, `cursor.copy`, `ConnectionPool`.

## Связанные материалы

- [SQLAlchemy](../sqlalchemy/overview.ru.md)
- [Транзакции](../../modules/06-transactions/overview.ru.md)

## Источники

- [Differences from psycopg2](https://www.psycopg.org/psycopg3/docs/basic/from_pg2.html)
- [Async support](https://www.psycopg.org/psycopg3/docs/advanced/async.html)
- [SQL composition](https://www.psycopg.org/psycopg3/docs/api/sql.html)
