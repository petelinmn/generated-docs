---
title: "08 · Миграции Alembic: экспертная теория"
lang: ru
track: sqlalchemy
kind: module
doc: expert
slug: 08-alembic
part: 2
tags: [sqlalchemy, alembic, migrations, schema-evolution, zero-downtime]
versions: "Alembic 1.20, SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Миграции Alembic: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Ветки

Двое создали ревизии от одной и той же `0004`. После слияния в Git у истории две вершины:

```bash
export DATABASE_URL=postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas
alembic revision --rev-id 0005a -m "add origin" > two.log
alembic revision --rev-id 0005b -m "add discount" --head 0004 --splice >> two.log  # a colleague's branch
alembic heads
alembic upgrade head 2>&1 | grep FAILED | cut -c 1-79
alembic merge heads --rev-id 0006 -m "merge branches" >> two.log
alembic upgrade head 2>&1 | grep Running
alembic history -r 0004:
```

```text
0005a (head)
0005b (head)
FAILED: Multiple head revisions are present for given argument 'head'; please s
INFO  [alembic.runtime.migration] Running upgrade 0004 -> 0005b, add discount
INFO  [alembic.runtime.migration] Running upgrade 0004 -> 0005a, add origin
INFO  [alembic.runtime.migration] Running upgrade 0005a, 0005b -> 0006, merge branches
0005a, 0005b -> 0006 (head) (mergepoint), merge branches
0004 -> 0005a, add origin
0004 -> 0005b, add discount
0003 -> 0004 (branchpoint), add slug and fill it in portions
```

Ревизия слияния пустая и только соединяет ветки. Если ветки меняли одно и то же место, правьте их руками. Проверяйте в CI, что вершина одна.

## Тесты миграций

Столбец `slug` добавлен в модель, после чего:

```python
import os

import pytest
from alembic import command
from alembic.autogenerate import compare_metadata
from alembic.config import Config
from alembic.migration import MigrationContext
from alembic.script import ScriptDirectory
from sqlalchemy import create_engine, inspect

from models import Base

config = Config("alembic.ini")


@pytest.fixture(scope="module")
def engine():
    return create_engine(os.environ["DATABASE_URL"])


def test_single_head():
    assert len(ScriptDirectory.from_config(config).get_heads()) == 1


def test_there_and_back(engine):
    command.downgrade(config, "base")
    assert inspect(engine).get_table_names() == ["alembic_version"]
    command.upgrade(config, "head")


def test_models_match_the_schema(engine):
    with engine.connect() as connection:
        assert compare_metadata(MigrationContext.configure(connection), Base.metadata) == []
```

```bash
export DATABASE_URL=postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas
python -m pytest -q test_migrations.py
```

```text
...                                                                      [100%]
3 passed in 2.33s
```

Второй тест находит неверный `downgrade`, третий — забытую миграцию. Запускайте их на той же СУБД, что и в рабочей среде.

> ⚠️ Тест удаляет все таблицы: база должна быть отдельной.

## Метка без выполнения

```bash
export DATABASE_URL=postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas
alembic stamp 0004 2>&1 | grep Running
alembic current 2>/dev/null
alembic stamp head 2>/dev/null
```

```text
INFO  [alembic.runtime.migration] Running stamp_revision 0006 -> 0004
0004 (branchpoint)
```

`stamp` меняет только номер. Он нужен, когда Alembic вводят для существующей базы: создают ревизию текущего состояния и отмечают её выполненной.

## Выпуск без простоя

Во время обновления старый и новый код работают одновременно, поэтому переименование из продвинутой теории сломает старый код. Безопасный порядок:

| Выпуск | Схема | Код |
|---|---|---|
| 1 | добавить `title`, необязательный | пишет оба, читает `name` |
| между | заполнить `title` порциями | — |
| 2 | `title` обязателен | пишет оба, читает `title` |
| 3 | — | только `title` |
| 4 | удалить `name` | — |

## Что находит автогенерация

| Изменение | Находит |
|---|---|
| таблицы, столбцы, `NOT NULL` | да |
| индексы, `UNIQUE`, внешние ключи | да |
| тип столбца | да, `compare_type` включён |
| значение по умолчанию базы | только с `compare_server_default=True` |
| переименование | нет |
| `CHECK`, значения `ENUM` | нет или частично |
| представления, функции, триггеры | нет |

## Подвохи

- SQLite меняет таблицу копированием (`batch_alter_table`). DDL там не в транзакции: после ошибки остаётся `_alembic_tmp_<таблица>`, и повторный запуск падает, пока её не удалить.
- Чужие таблицы в базе автогенерация предложит удалить: фильтруйте через `include_object`.
- Тип `ENUM` в PostgreSQL при `downgrade` не удаляется сам.
- `ALTER TYPE … ADD VALUE` нельзя использовать в той же транзакции, где значение добавлено.
- Несколько копий приложения, запустившие `upgrade` при старте, помешают друг другу: миграции — отдельный шаг.
- `NOT NULL` на большой таблице читает её целиком под блокировкой: сначала `CHECK … NOT VALID`, затем `VALIDATE`.

## Вопросы с собеседований

<details>
<summary>Зачем миграции, если есть `create_all`?</summary>


`create_all` не меняет существующие таблицы и не хранит историю.


</details>

<details>
<summary>Где хранится версия схемы?</summary>


В таблице `alembic_version` самой базы.


</details>

<details>
<summary>Почему черновик нужно читать?</summary>


Он не видит переименований, данных и блокировок.


</details>

<details>
<summary>Как добавить обязательный столбец?</summary>


Значение по умолчанию или три шага: необязательный, заполнение, `NOT NULL`.


</details>

<details>
<summary>Что делать с двумя вершинами?</summary>


`alembic merge heads` или переставить `down_revision` невыпущенной ревизии.


</details>

<details>
<summary>Почему в миграции не импортируют модели?</summary>


Модели меняются, миграция должна работать как в день выпуска.


</details>

<details>
<summary>Как создать индекс без остановки записи?</summary>


`CONCURRENTLY` вне транзакции.


</details>

<details>
<summary>Когда откат опасен?</summary>


Когда он удаляет данные; надёжнее новая миграция вперёд.


</details>

<details>
<summary>Что делает `stamp`?</summary>


Записывает номер, не выполняя ревизий.


</details>

<details>
<summary>Кто должен запускать миграции?</summary>


Один шаг выпуска до старта новой версии.


</details>

## Чек-лист code review

- Черновик прочитан, переименования исправлены.
- Старый код работает с новой схемой.
- Есть `lock_timeout`, большие индексы — `CONCURRENTLY`.
- Данные меняются порциями.
- Модели приложения не импортированы в ревизию.
- Вершина одна, `downgrade` проверен.

## Связанные материалы

- [Отображение ORM](../03-orm-mapping/overview.ru.md)
- [Модели и миграции Django](../../../django/modules/03-models-and-migrations/overview.ru.md)
- [Миграции EF Core](../../../entity-framework-core/modules/06-migrations/overview.ru.md)
- [Миграции в рабочей среде](../../../entity-framework-core/modules/18-migrations-in-production/overview.ru.md)
- [Миграции в Rust](../../../rust-databases/modules/04-migrations/overview.ru.md)

## Источники

- [Alembic: branches](https://alembic.sqlalchemy.org/en/latest/branches.html)
- [Alembic: batch migrations](https://alembic.sqlalchemy.org/en/latest/batch.html)
- [Alembic: what autogenerate detects](https://alembic.sqlalchemy.org/en/latest/autogenerate.html#what-does-autogenerate-detect-and-what-does-it-not-detect)
