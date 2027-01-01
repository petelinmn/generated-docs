---
title: "12 · Конкурентность: базовая теория"
lang: ru
track: sqlalchemy
kind: module
doc: basics
slug: 12-concurrency
part: 3
tags: [sqlalchemy, concurrency, locking, isolation-levels, optimistic-locking, transactions]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 12 · Конкурентность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [сессия](../04-session/basics.ru.md), [транзакции PostgreSQL](../../../postgresql/modules/06-transactions/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Пока программа одна, всё верно. Но у лавки два продавца, и оба открыли карточку «Sencha: 10». Каждый продал пачку и записал «9». Продано две, а списана одна. К концу модуля читатель умеет:

- увидеть потерянное обновление;
- выбрать защиту: вычисление в базе, блокировку или версию;
- не держать блокировку дольше нужного.

## Модель: журнал на прилавке

- **Потерянное обновление**: оба переписали число из журнала на листок и потом записали своё.
- **Пессимистичная блокировка**: взял журнал в руки — второй ждёт.
- **Оптимистичная блокировка**: журнал не держат, но на странице есть номер редакции. Записываешь — проверь, что номер прежний.
- **Вычисление в базе**: не «запиши 9», а «вычти одну».

```mermaid
sequenceDiagram
  participant A as seller A
  participant D as count
  participant B as seller B
  A->>D: read 10
  B->>D: read 10
  A->>D: write 9
  B->>D: write 9 (A's sale is lost)
```

## Подготовка

Нужна пустая база PostgreSQL `teas_locks` и `pip install sqlalchemy "psycopg[binary]"`. SQLite не подходит: он пускает одного писателя на всю базу и не знает `FOR UPDATE`.

Файл `db.py`:

```python
import threading

from sqlalchemy import create_engine
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column

engine = create_engine("postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas_locks", pool_size=10)


class Base(DeclarativeBase):
    pass


class Stock(Base):
    __tablename__ = "stock"

    tea: Mapped[str] = mapped_column(primary_key=True)
    count: Mapped[int]


class Page(Base):
    __tablename__ = "page"

    id: Mapped[int] = mapped_column(primary_key=True)
    text: Mapped[str]
    version: Mapped[int] = mapped_column()

    __mapper_args__ = {"version_id_col": version}


def prepare(**counts):
    Base.metadata.drop_all(engine)
    Base.metadata.create_all(engine)
    with Session(engine) as session, session.begin():
        session.add_all([Stock(tea=tea, count=count) for tea, count in counts.items()])
        session.add(Page(id=1, text="Sencha"))


def run_together(function, *arguments):
    """Runs the function in one thread per argument and waits for all."""
    threads = [threading.Thread(target=function, args=(a,)) for a in arguments]
    [t.start() for t in threads]
    [t.join() for t in threads]
```

## Потерянное обновление и две защиты

```python
from threading import Barrier

from sqlalchemy import select, update
from sqlalchemy.orm import Session

from db import Stock, engine, prepare, run_together

both_have_read = Barrier(2)


def careless(_):
    with Session(engine) as session, session.begin():
        stock = session.get(Stock, "Sencha")
        both_have_read.wait()  # both sellers saw the same number
        stock.count -= 1


def locking(_):
    with Session(engine) as session, session.begin():
        stock = session.get(Stock, "Sencha", with_for_update=True)
        stock.count -= 1


def in_database(_):
    with Session(engine) as session, session.begin():
        session.execute(update(Stock).where(Stock.tea == "Sencha").values(count=Stock.count - 1))


for function in (careless, locking, in_database):
    prepare(Sencha=10)
    run_together(function, 1, 2)
    with Session(engine) as session:
        print(f"{function.__name__}: sold 2, left", session.scalar(select(Stock.count)))
```

```bash
python lost.py
```

```text
careless: sold 2, left 9
locking: sold 2, left 8
in_database: sold 2, left 8
```

Разбор:

- `careless`: `Barrier` заставил обоих прочитать до записи. Каждый записал 9.
- `locking`: `SELECT … FOR UPDATE` заблокировал строку. Второй ждал фиксации первого и прочитал уже 9.
- `in_database`: `Stock.count - 1` — выражение SQL, а не число. База сама взяла свежее значение.

## Номер версии

Администратор открыл описание чая и правит его десять минут. Держать блокировку всё это время нельзя. Поможет столбец `version`:

```python
from sqlalchemy.orm import Session
from sqlalchemy.orm.exc import StaleDataError

from db import Page, engine, prepare

prepare()
with Session(engine) as anna, Session(engine) as boris:
    page_a, page_b = anna.get(Page, 1), boris.get(Page, 1)
    page_a.text = "Sencha: a green tea"
    anna.commit()
    page_b.text = "Sencha: from Japan"  # written over an outdated text
    try:
        boris.commit()
    except StaleDataError as error:
        print("StaleDataError:", str(error).split(";")[0])
        boris.rollback()
    page = boris.get(Page, 1)
    print("in the database:", page.text, "| version", page.version)
```

```bash
python version.py
```

```text
StaleDataError: UPDATE statement on table 'page' expected to update 1 row(s)
in the database: Sencha: a green tea | version 2
```

SQLAlchemy добавил в `UPDATE` условие `WHERE version = 1` и увеличил номер. У второго версия устарела, изменена ноль строк — `StaleDataError`. Правка Анны цела, а Борису нужно показать новый текст и предложить повторить.

## Когда использовать

| Критерий | В базе | `FOR UPDATE` | Версия |
|---|---|---|---|
| ожидание | короткое | до конца чужой транзакции | нет |
| конфликт | невозможен | невозможен | ошибка, решает код |
| между запросами HTTP | — | нельзя | можно |
| частые конфликты | хорошо | хорошо | много повторов |

## Попробуйте сами

<details>
<summary>Уберите `barrier.wait()` из `careless`.</summary>


Иногда получится 8, иногда 9: ошибка станет случайной. Такие ошибки и попадают в рабочую среду.


</details>

<details>
<summary>Что запишет `careless`, если остаток был 1?</summary>


Ноль — дважды. Проданы две пачки, а `CHECK (count >= 0)` ничего не заметил.


</details>

## Ошибки новичка

- ❌ «У нас же транзакция» → ✅ `READ COMMITTED` не защищает от потерянного обновления.
- ❌ Блокировка на время запроса к платёжной системе → ✅ короткая транзакция до и после.
- ❌ Перехватить `StaleDataError` и сохранить поверх → ✅ перечитать и решить заново.

## Итоги

- Чтение перед записью нужно защищать.
- Простые изменения — прямо в SQL.
- Короткая работа — `FOR UPDATE`, долгая правка — версия.

**Дальше:** правильный код должен ещё и быстро работать — [модуль 13](../13-performance-and-pooling/overview.ru.md).

## Связанные материалы

- [Сессия](../04-session/overview.ru.md)
- [Тестирование](../10-testing/overview.ru.md)
- [Транзакции PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md)
- [MVCC и VACUUM](../../../postgresql/modules/06a-mvcc-and-vacuum/overview.ru.md)
- [Конкурентность в EF Core](../../../entity-framework-core/modules/09-concurrency/overview.ru.md)

## Источники

- [with_for_update](https://docs.sqlalchemy.org/en/21/core/selectable.html#sqlalchemy.sql.expression.GenerativeSelect.with_for_update)
- [Configuring a version counter](https://docs.sqlalchemy.org/en/21/orm/versioning.html)
