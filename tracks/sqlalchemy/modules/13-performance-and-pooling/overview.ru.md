---
title: "13 · Производительность и пул"
lang: ru
track: sqlalchemy
kind: module
doc: overview
slug: 13-performance-and-pooling
part: 3
levels: [1, 2, 3, 4]
tags: [sqlalchemy, performance, connection-pool, bulk-insert, caching]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 13 · Производительность и пул

🌐 **Русский** · [English](overview.en.md)

> Медленная работа с базой чаще всего — лишние поездки по сети и лишние объекты, а не медленный SQL. Пул соединений ограничивает, сколько поездок идёт одновременно.

## Коротко

Модуль вставляет 20 000 строк четырьмя способами, сравнивает чтение объектами и кортежами, исчерпывает пул и возвращает его в строй после обрыва связи.

## Ключевые идеи

- Много строк — одной командой, а не циклом.
- Объекты ORM дороже кортежей; читайте только нужные столбцы.
- Агрегаты считает база.
- Пул держит соединения открытыми и ставит лишних в очередь.
- Значения передаются параметрами: тогда работает кэш компиляции.

## Минимальный пример

Файл `bulk.py`, см. [базовую теорию](basics.ru.md):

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

## Когда использовать и когда нет

| Задача | Способ |
|---|---|
| несколько объектов с логикой | `session.add_all` |
| тысячи строк | `session.execute(insert(Model), rows)` |
| миллионы строк | `COPY` |
| отчёт | кортежи или агрегат |
| показать и изменить | объекты |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | массовая вставка, объекты и кортежи, размер пула |
| [2. Продвинутая теория](advanced.ru.md) | кэш компиляции, оборванные соединения |
| [3. Экспертная теория](expert.ru.md) | расчёт пула, справочник настроек, порядок поиска, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn sqlalchemy 13-performance-and-pooling level 5` |
| 6. Тесты | пока не создан — `/learn sqlalchemy 13-performance-and-pooling level 6` |

## Связанные материалы

- [Engine и соединения](../01-engine-and-connections/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [Производительность и EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Производительность Django ORM](../../../django/modules/11-orm-performance/overview.ru.md)
- [Производительность EF Core](../../../entity-framework-core/modules/13-performance/overview.ru.md)
- [Производительность баз в Rust](../../../rust-databases/modules/09-performance/overview.ru.md)
