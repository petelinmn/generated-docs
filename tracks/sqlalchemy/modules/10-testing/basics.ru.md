---
title: "10 · Тестирование: базовая теория"
lang: ru
track: sqlalchemy
kind: module
doc: basics
slug: 10-testing
part: 2
tags: [sqlalchemy, testing, pytest, fixtures, transactions, n-plus-one]
versions: "SQLAlchemy 2.1, pytest 9; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 10 · Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [сессия](../04-session/basics.ru.md), [тестирование в Python](../../../python/modules/12-testing-pytest/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Код, который пишет в базу, трудно проверить дважды: первый тест оставил заказ, второй считает строки и находит лишнюю. Можно пересоздавать таблицы каждый раз, но сотня тестов станет минутами ожидания. К концу модуля читатель умеет:

- подключить тесты к настоящей базе;
- отменять всё, что сделал тест, включая `commit`;
- проверять ограничения базы.

## Модель: черновик в карандаше

Тест пишет карандашом поверх готового бланка, а в конце всё стирают. Бланк (таблицы) печатают один раз. Ластик — откат **внешней транзакции**. Трудность в том, что проверяемый код сам говорит «готово» (`commit`). Поэтому ему дают внутренний черновик — **savepoint**: он фиксирует его, а внешняя транзакция остаётся открытой.

```mermaid
flowchart TB
  subgraph O[outer transaction]
    S1[savepoint 1: test data] --> C[place_order: commit] --> S2[savepoint 2: checks]
  end
  O --> R[rollback: nothing is left]
```

## Подготовка

Нужна отдельная пустая база. В проекте её обычно дают контейнером:

```bash
docker run --rm -d --name teas-test -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=teas_test \
  -p 127.0.0.1:5432:5432 postgres:17-alpine
python -m pip install pytest sqlalchemy "psycopg[binary]"
```

> ⚠️ Проверить: контейнер не запускался; вывод ниже получен на установленном PostgreSQL 17.

Проверяемый код, `shop.py`:

```python
from sqlalchemy import CheckConstraint, ForeignKey, select
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, relationship


class Base(DeclarativeBase):
    pass


class Stock(Base):
    __tablename__ = "stock"
    __table_args__ = (CheckConstraint("count >= 0", name="ck_stock_count"),)

    tea: Mapped[str] = mapped_column(primary_key=True)
    count: Mapped[int]


class Order(Base):
    __tablename__ = "orders"

    id: Mapped[int] = mapped_column(primary_key=True)
    tea: Mapped[str] = mapped_column(ForeignKey("stock.tea"))
    count: Mapped[int]
    stock: Mapped[Stock] = relationship()


class OutOfStock(Exception):
    pass


def place_order(session: Session, tea: str, count: int) -> Order:
    stock = session.get(Stock, tea, with_for_update=True)
    if stock is None or stock.count < count:
        raise OutOfStock(tea)
    stock.count -= count
    order = Order(tea=tea, count=count)
    session.add(order)
    session.commit()  # the code under test commits by itself
    return order


def popular(session: Session) -> list[str]:
    return list(session.scalars(select(Order.tea).distinct().order_by(Order.tea)))
```

## Приспособления

Файл `conftest.py`:

```python
import os

import pytest
from sqlalchemy import create_engine, event
from sqlalchemy.orm import Session

from shop import Base, Stock


@pytest.fixture(scope="session")
def engine():
    engine = create_engine(os.environ["TEST_DATABASE_URL"])
    Base.metadata.drop_all(engine)
    Base.metadata.create_all(engine)  # in a project: the migrations
    yield engine
    engine.dispose()


@pytest.fixture
def session(engine):
    with engine.connect() as connection:
        outer = connection.begin()
        with Session(connection, join_transaction_mode="create_savepoint") as session:
            session.add(Stock(tea="Sencha", count=10))
            session.flush()
            yield session
        outer.rollback()  # everything the test did disappears


@pytest.fixture
def queries(engine):
    seen = []

    def record(conn, cursor, statement, *args):
        if not statement.startswith("SAVEPOINT"):
            seen.append(statement)

    event.listen(engine, "before_cursor_execute", record)
    yield seen
    event.remove(engine, "before_cursor_execute", record)
```

Разбор:

- `engine` создаётся один раз на весь прогон, вместе с таблицами.
- `session` открывает соединение и транзакцию, затем строит сессию поверх этого соединения.
- `join_transaction_mode="create_savepoint"` превращает `commit` внутри кода в фиксацию savepoint.
- `outer.rollback()` стирает всё.
- `queries` записывает запросы, он понадобится позже.

## Тесты

```python
import pytest
from sqlalchemy import func, select
from sqlalchemy.exc import IntegrityError

from shop import Order, OutOfStock, Stock, place_order, popular


def test_order_reduces_the_stock(session):
    order = place_order(session, "Sencha", 3)

    assert order.id is not None
    assert session.get(Stock, "Sencha").count == 7


def test_previous_test_left_nothing(session):
    assert session.scalar(select(func.count()).select_from(Order)) == 0
    assert session.get(Stock, "Sencha").count == 10


def test_not_enough_tea(session):
    with pytest.raises(OutOfStock):
        place_order(session, "Sencha", 11)
    assert popular(session) == []


def test_database_protects_the_count(session):
    session.get(Stock, "Sencha").count = -1
    with pytest.raises(IntegrityError, match="ck_stock_count"):
        session.commit()
```

```bash
export TEST_DATABASE_URL=postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas_test
python -m pytest -q test_shop.py
```

```text
....                                                                     [100%]
4 passed in 0.78s
```

- Второй тест доказывает изоляцию: заказа первого теста нет, хотя `place_order` вызвал `commit`.
- Последний тест проверяет не код, а базу: отрицательный остаток невозможен, даже если код ошибся.

> ⚠️ `drop_all` удаляет таблицы. Адрес берётся из отдельной переменной `TEST_DATABASE_URL`, чтобы не попасть в рабочую базу.

## Когда использовать

| Способ | Скорость | Похоже на рабочую среду |
|---|---|---|
| откат транзакции | высокая | да, кроме настоящего `commit` |
| `TRUNCATE` после теста | средняя | да |
| пересоздание таблиц | низкая | да |
| SQLite вместо PostgreSQL | высокая | нет |
| заглушка сессии | высокая | нет |

## Попробуйте сами

<details>
<summary>Уберите `join_transaction_mode`.</summary>


По умолчанию действует `conditional_savepoint`: раз savepoint снаружи не открыт, `commit` не зафиксирует внешнюю транзакцию, но `rollback` внутри кода откатит и её — вместе с данными теста.


</details>

<details>
<summary>Запустите только второй тест: `pytest -k previous`.</summary>


Он проходит: порядок тестов не важен.


</details>

## Ошибки новичка

- ❌ Тесты в рабочей базе → ✅ отдельная база и отдельная переменная.
- ❌ Тест полагается на данные предыдущего → ✅ каждый готовит свои.
- ❌ Заглушка `session.query` → ✅ настоящая база: заглушка не проверит запрос.

## Итоги

- Таблицы создаются один раз, данные живут до конца теста.
- Savepoint пропускает `commit` проверяемого кода.
- Ограничения базы тоже проверяются.

**Дальше:** модели сложнее таблиц: наследование, свои типы, вычисляемые поля — [модуль 11](../11-inheritance-and-custom-types/overview.ru.md).

## Связанные материалы

- [Сессия](../04-session/overview.ru.md)
- [Миграции Alembic](../08-alembic/overview.ru.md)
- [Тестирование FastAPI](../../../fastapi/modules/09-testing/overview.ru.md)
- [Тестирование Django](../../../django/modules/08-testing/overview.ru.md)
- [Тестирование с EF Core](../../../entity-framework-core/modules/14-testing/overview.ru.md)

## Источники

- [Joining a session into an external transaction](https://docs.sqlalchemy.org/en/21/orm/session_transaction.html#joining-a-session-into-an-external-transaction-such-as-for-test-suites)
- [pytest: fixtures](https://docs.pytest.org/en/stable/how-to/fixtures.html)
