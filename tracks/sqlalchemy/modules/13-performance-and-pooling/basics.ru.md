---
title: "13 · Производительность и пул: базовая теория"
lang: ru
track: sqlalchemy
kind: module
doc: basics
slug: 13-performance-and-pooling
part: 3
tags: [sqlalchemy, performance, connection-pool, bulk-insert, caching]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 13 · Производительность и пул: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Engine и соединения](../01-engine-and-connections/basics.ru.md), [стратегии загрузки](../06-loading-strategies/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Загрузка прайса на 20 000 сортов идёт полминуты, а в час пик сервер отвечает «нет свободного соединения». К концу модуля читатель умеет:

- вставлять много строк быстро;
- читать ровно столько, сколько нужно;
- настроить пул под нагрузку.

## Модель: курьер и гараж

Запрос — поездка курьера на склад. Дорога занимает столько же, сколько сборка пачки. Двадцать тысяч поездок за одной пачкой глупее одной поездки с двадцатью тысячами. **Пул соединений** — гараж с готовыми машинами: завести новую дорого, поэтому после поездки её возвращают. Машин мало — курьеры ждут у ворот; слишком много — пробка на складе.

```mermaid
flowchart LR
  R1[request] --> P{pool: 2 + 1}
  R2[request] --> P
  R3[request] --> P
  R4[request] -.->|waits up to pool_timeout| P
  P --> D[(database)]
```

## Подготовка

Нужны пустая база PostgreSQL `teas_fast` и `pip install sqlalchemy "psycopg[binary]"`.

## Много строк

Файл `bulk.py`:

```python
import time

from sqlalchemy import create_engine, insert
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column

ROWS = 20_000
engine = create_engine("postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas_fast")


class Base(DeclarativeBase):
    pass


class Sale(Base):
    __tablename__ = "sale"

    id: Mapped[int] = mapped_column(primary_key=True)
    tea: Mapped[str]
    total: Mapped[int]


def one_by_one(session, rows):
    for row in rows[:2000]:  # ten times fewer rows!
        session.execute(insert(Sale).values(**row))


def objects(session, rows):
    session.add_all(Sale(**row) for row in rows)


def bulk_insert(session, rows):
    session.execute(insert(Sale), rows)


def copy(session, rows):
    cursor = session.connection().connection.cursor()
    with cursor.copy("COPY sale (tea, total) FROM STDIN") as stream:
        for row in rows:
            stream.write_row((row["tea"], row["total"]))


data = [{"tea": f"tea {n % 50}", "total": n} for n in range(ROWS)]
for function in (one_by_one, objects, bulk_insert, copy):
    Base.metadata.drop_all(engine)
    Base.metadata.create_all(engine)
    with Session(engine) as session, session.begin():
        started = time.perf_counter()
        function(session, data)
        session.flush()
        spent = time.perf_counter() - started
    count = 2000 if function is one_by_one else ROWS
    print(f"{function.__name__:12} {spent / count * 1e6:6.0f} µs per row")
```

```bash
python bulk.py
```

```text
one_by_one     1346 µs per row
objects          89 µs per row
bulk_insert      54 µs per row
copy              3 µs per row
```

Разбор:

- `one_by_one` — поездка на каждую строку; потому и строк для него взято вдесятеро меньше. По сети с задержкой 1 мс разница была бы ещё больше.
- `objects` — объекты ORM: сессия сама собирает их в крупные `INSERT`.
- `bulk_insert` — список словарей без объектов.
- `COPY` — особый поток PostgreSQL, минуя SQL-команды.

Числа зависят от компьютера, порядок — нет.

## Сколько читать

Таблица заполнена предыдущим файлом. `rows.py`:

```python
import time
import tracemalloc

from sqlalchemy import func, select
from sqlalchemy.orm import Session

from bulk import Sale, engine


def objects(session):
    return sum(sale.total for sale in session.scalars(select(Sale)))


def tuples(session):
    return sum(total for (total,) in session.execute(select(Sale.total)))


def portions(session):
    rows = session.scalars(select(Sale).execution_options(yield_per=500))
    return sum(sale.total for sale in rows)


def in_database(session):
    return session.scalar(select(func.sum(Sale.total)))


for function in (objects, tuples, portions, in_database):
    with Session(engine) as session:
        function(session)  # warm up
    with Session(engine) as session:
        started = time.perf_counter()
        function(session)
        spent = time.perf_counter() - started
    tracemalloc.start()
    with Session(engine) as session:
        total = function(session)
    peak = tracemalloc.get_traced_memory()[1]
    tracemalloc.stop()
    print(f"{function.__name__:12} {spent * 1000:5.0f} ms, peak {peak / 1e6:5.1f} MB, {total}")
```

```bash
python rows.py | tail -n 4
```

```text
objects        162 ms, peak  26.6 MB, 199990000
tuples          31 ms, peak   2.7 MB, 199990000
portions       166 ms, peak   1.3 MB, 199990000
in_database      4 ms, peak   0.0 MB, 199990000
```

- Объект хранит состояние, историю изменений и место в identity map; для суммы это не нужно.
- `yield_per` не ускоряет, а экономит память.
- Быстрее всего не перевозить строки вовсе.

## Пул

```python
import time
from concurrent.futures import ThreadPoolExecutor

from sqlalchemy import create_engine, text
from sqlalchemy.exc import TimeoutError as PoolTimeout

engine = create_engine(
    "postgresql+psycopg://postgres:postgres@127.0.0.1:5432/postgres",
    pool_size=2, max_overflow=1, pool_timeout=0.5,
)


def request(seconds):
    started = time.perf_counter()
    try:
        with engine.connect() as connection:
            connection.execute(text("SELECT pg_sleep(:s)"), {"s": seconds})
        return f"done in {time.perf_counter() - started:.1f}"
    except PoolTimeout:
        return "no free connection"


with ThreadPoolExecutor(5) as threads:
    print("short queries:", sorted(threads.map(request, [0.2] * 5)))
    print("long queries:", sorted(threads.map(request, [1] * 5)))
print(engine.pool.status())
```

```text
short queries: ['done in 0.4', 'done in 0.4', 'done in 0.4', 'done in 0.6', 'done in 0.6']
long queries: ['done in 1.0', 'done in 1.0', 'done in 1.1', 'no free connection', 'no free connection']
Pool size: 2  Connections in pool: 2 Current Overflow: 0 Current Checked out connections: 0
```

- Одновременно работают `pool_size + max_overflow` = 3 соединения.
- Короткие запросы дождались очереди. При длинных двое не дождались за `pool_timeout` и получили ошибку.
- Увеличить пул — не лекарство: сначала сократите время, на которое соединение занято.

## Когда использовать

| Критерий | Объекты | Кортежи | Агрегат | `COPY` |
|---|---|---|---|---|
| изменить и сохранить | да | нет | нет | нет |
| память | много | мало | почти ноль | мало |
| события и `@validates` | да | нет | нет | нет |

## Попробуйте сами

<details>
<summary>Поставьте `pool_size=5` в последнем примере.</summary>


Все длинные запросы завершатся за секунду.


</details>

<details>
<summary>Замените `select(Sale)` на `select(Sale).options(load_only(Sale.total))`.</summary>


Станет быстрее, но медленнее кортежей: объекты всё равно создаются.


</details>

## Ошибки новичка

- ❌ `commit` после каждой строки → ✅ один на порцию.
- ❌ `len(session.scalars(...).all())` → ✅ `select(func.count())`.
- ❌ Новый `create_engine` на каждый запрос → ✅ один на процесс.

## Итоги

- Считайте поездки в базу, а не строки кода.
- Объекты — для изменений, кортежи и агрегаты — для отчётов.
- Пул ограничен, занимайте соединение ненадолго.

**Дальше:** трек пройден. Продолжение: [производительность PostgreSQL](../../../postgresql/modules/09-performance-explain/overview.ru.md) и [база данных в FastAPI](../../../fastapi/modules/07-database/overview.ru.md).

## Связанные материалы

- [Engine и соединения](../01-engine-and-connections/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [Производительность и EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Производительность Django ORM](../../../django/modules/11-orm-performance/overview.ru.md)
- [Производительность EF Core](../../../entity-framework-core/modules/13-performance/overview.ru.md)
- [Производительность баз в Rust](../../../rust-databases/modules/09-performance/overview.ru.md)

## Источники

- [ORM bulk INSERT statements](https://docs.sqlalchemy.org/en/21/orm/queryguide/dml.html#orm-bulk-insert-statements)
- [Connection pooling](https://docs.sqlalchemy.org/en/21/core/pooling.html)
- [Performance FAQ](https://docs.sqlalchemy.org/en/21/faq/performance.html)
