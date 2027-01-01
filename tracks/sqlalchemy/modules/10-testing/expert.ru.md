---
title: "10 · Тестирование: экспертная теория"
lang: ru
track: sqlalchemy
kind: module
doc: expert
slug: 10-testing
part: 2
tags: [sqlalchemy, testing, pytest, fixtures, transactions, n-plus-one]
versions: "SQLAlchemy 2.1, pytest 9; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 10 · Тестирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Гонка

Откат не годится для проверки блокировок: у всех одна транзакция, соперничать не с кем. Нужны отдельные соединения:

```python
import os
from concurrent.futures import ThreadPoolExecutor

from sqlalchemy import create_engine
from sqlalchemy.orm import Session

from shop import Base, OutOfStock, Stock, place_order

engine = create_engine(os.environ["TEST_DATABASE_URL"])
Base.metadata.drop_all(engine)
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    session.add(Stock(tea="Sencha", count=5))


def buy(_):
    with Session(engine) as session:  # a real connection of its own: no shared transaction
        try:
            return bool(place_order(session, "Sencha", 1).id)
        except OutOfStock:
            return False


with ThreadPoolExecutor(8) as pool:
    results = list(pool.map(buy, range(8)))
with Session(engine) as session:
    print("sold:", results.count(True), "refused:", results.count(False), "left:", session.get(Stock, "Sencha").count)
Base.metadata.drop_all(engine)
```

```bash
export TEST_DATABASE_URL=postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas_test
python race.py
```

```text
sold: 5 refused: 3 left: 0
```

Восемь покупателей, пять пачек: продано ровно пять. Уберите `with_for_update=True`, и двое прочитают одинаковый остаток, запишут одно и то же число, а пачек продадут больше пяти. Ограничение `CHECK` этого не заметит: остаток не станет отрицательным. О блокировках — [модуль 12](../12-concurrency/overview.ru.md).

## Параллельный запуск

`pytest-xdist` запускает тесты в нескольких процессах. Каждому процессу нужна своя база: имя процесса лежит в переменной `PYTEST_XDIST_WORKER`. В PostgreSQL базу быстро копируют из шаблона: `CREATE DATABASE teas_gw1 TEMPLATE teas_test`.

## Справочник `join_transaction_mode`

| Значение | `commit` в коде | `rollback` в коде |
|---|---|---|
| `conditional_savepoint` (по умолчанию) | внешнюю не трогает | откатывает внешнюю |
| `create_savepoint` | фиксирует savepoint | откатывает savepoint |
| `control_fully` | фиксирует внешнюю | откатывает внешнюю |
| `rollback_only` | внешнюю не трогает | откатывает внешнюю |

Если внешний savepoint уже открыт, первый режим ведёт себя как `create_savepoint`.

## Подвохи

- Последовательности не откатываются: номера заказов растут от теста к тесту. Не проверяйте `id == 1`.
- `now()` в PostgreSQL — время начала транзакции: внутри теста оно одно для всех строк.
- Отложенные ограничения и триггеры `ON COMMIT` не сработают без настоящей фиксации.
- Объект из identity map скроет ошибку: перед проверкой вызовите `session.expire_all()`.
- Ошибка базы вне savepoint прерывает всю транзакцию: `current transaction is aborted`.
- Фабрики данных (`factory_boy`) должны использовать сессию теста, а не свою.

## Вопросы с собеседований

<details>
<summary>Как изолировать тесты с базой?</summary>


Внешняя транзакция с откатом; для гонок — очистка таблиц.


</details>

<details>
<summary>Что делать, если код вызывает `commit`?</summary>


Дать ему savepoint: `join_transaction_mode="create_savepoint"`.


</details>

<details>
<summary>Почему не SQLite в памяти?</summary>


Другие типы, блокировки, функции и строгость.


</details>

<details>
<summary>Как поймать N+1 тестом?</summary>


Считать запросы событием `before_cursor_execute`.


</details>

<details>
<summary>Почему нельзя проверять `id == 1`?</summary>


Последовательности не участвуют в откате.


</details>

<details>
<summary>Как проверить блокировку?</summary>


Несколько настоящих соединений и потоков, без общей транзакции.


</details>

<details>
<summary>Как ускорить прогон?</summary>


Создавать схему один раз, запускать процессы параллельно с отдельными базами.


</details>

<details>
<summary>Стоит ли подменять сессию заглушкой?</summary>


Для запросов — нет: проверяется заглушка, а не SQL.


</details>

<details>
<summary>`create_all` или миграции?</summary>


Миграции: заодно проверяется, что они дают нужную схему.


</details>

<details>
<summary>Что такое `testcontainers`?</summary>


Библиотека, которая запускает базу в Docker на время прогона.


</details>

## Чек-лист code review

- СУБД и её версия совпадают с рабочей.
- Тест не зависит от порядка и чужих данных.
- Адрес тестовой базы — отдельная переменная.
- Есть проверка числа запросов у списков.
- Конкурентный код проверен настоящими соединениями.

## Связанные материалы

- [Сессия](../04-session/overview.ru.md)
- [Миграции Alembic](../08-alembic/overview.ru.md)
- [Тестирование FastAPI](../../../fastapi/modules/09-testing/overview.ru.md)
- [Тестирование Django](../../../django/modules/08-testing/overview.ru.md)
- [Тестирование с EF Core](../../../entity-framework-core/modules/14-testing/overview.ru.md)

## Источники

- [Session API: join_transaction_mode](https://docs.sqlalchemy.org/en/21/orm/session_api.html#sqlalchemy.orm.Session.params.join_transaction_mode)
- [PostgreSQL: template databases](https://www.postgresql.org/docs/17/manage-ag-templatedbs.html)
