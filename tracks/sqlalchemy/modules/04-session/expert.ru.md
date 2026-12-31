---
title: "04 · Сессия: экспертная теория"
lang: ru
track: sqlalchemy
kind: module
doc: expert
slug: 04-session
part: 1
tags: [sqlalchemy, session, unit-of-work, identity-map, transactions]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 04 · Сессия: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Что делает `flush`

Сессия строит граф зависимостей: родительские строки вставляются раньше дочерних, удаляются позже. Неизменившиеся объекты пропускаются; в `UPDATE` попадают только изменённые столбцы. Одинаковые вставки объединяются в пакеты.

## Конкурентные изменения

Две сессии прочитали одну строку и обе записали — последняя перетирает первую. Счётчик версии это обнаруживает:

```python
from sqlalchemy import create_engine
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column
from sqlalchemy.orm.exc import StaleDataError


class Base(DeclarativeBase):
    pass


class Item(Base):
    __tablename__ = "item"

    id: Mapped[int] = mapped_column(primary_key=True)
    stock: Mapped[int]
    version: Mapped[int] = mapped_column()
    __mapper_args__ = {"version_id_col": version}


engine = create_engine("sqlite:///version.db")
Base.metadata.drop_all(engine)
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    session.add(Item(stock=5))

with Session(engine) as anna, Session(engine) as boris:
    first = anna.get(Item, 1)
    second = boris.get(Item, 1)
    first.stock = 4
    anna.commit()
    second.stock = 3
    try:
        boris.commit()
    except StaleDataError:
        print("StaleDataError: the row was changed by someone else")

with Session(engine) as session:
    item = session.get(Item, 1)
    print(item.stock, item.version)
```

```bash
python version.py
```

```text
StaleDataError: the row was changed by someone else
4 2
```

`UPDATE` содержит условие на прежнюю версию; если строк изменено 0 — `StaleDataError`. Другие способы: изменение выражением в SQL (`stock = stock - 1`) и блокировка `with_for_update()` в СУБД, которые её поддерживают.

## Подвохи

- `session.query(...)` — прежний стиль; в новом коде `select` и `session.scalars`.
- Autoflush может бросить `IntegrityError` на строке с запросом, а не на `add`; отключают на участке через `session.no_autoflush`.
- Изменение внутри значения (`obj.tags.append` для JSON-столбца) не замечается без `MutableList` или `flag_modified`.
- `session.delete` и каскады работают через объекты; `delete()` с условием ORM-каскады не выполняет.
- `AsyncSession` не допускает неявной ленивой загрузки: обращение к устаревшему атрибуту требует `await`, поэтому обычно ставят `expire_on_commit=False`.

## Вопросы с собеседований

<details>
<summary>Что такое unit of work?</summary>


Накопление изменений и запись их согласованно.


</details>

<details>
<summary>`flush` и `commit`?</summary>


SQL без фиксации; фиксация с предварительным `flush`.


</details>

<details>
<summary>Что такое identity map?</summary>


Один объект на первичный ключ в сессии.


</details>

<details>
<summary>Зачем нужен `rollback` после ошибки?</summary>


Транзакция недействительна.


</details>

<details>
<summary>Что такое autoflush?</summary>


`flush` перед запросом.


</details>

<details>
<summary>Откуда `DetachedInstanceError`?</summary>


Загрузка атрибута у объекта без сессии.


</details>

<details>
<summary>`add` и `merge`?</summary>


Присоединить этот объект; скопировать его состояние в объект сессии.


</details>

<details>
<summary>Можно ли делить сессию между потоками?</summary>


Нет.


</details>

<details>
<summary>Как обнаружить потерянное обновление?</summary>


Счётчик версии.


</details>

<details>
<summary>Что делает `begin_nested`?</summary>


Savepoint.


</details>

## Чек-лист code review

- Сессия закрывается (`with`).
- Граница транзакции одна и видна.
- После ошибки нет продолжения без `rollback`.
- Конкурентные изменения защищены.
- Отсоединённые объекты не вызывают загрузок.

## Связанные материалы

- [Отображение ORM](../03-orm-mapping/overview.ru.md)
- [Связи](../05-relationships/overview.ru.md)
- [Отслеживание изменений в EF Core](../../../entity-framework-core/modules/08-change-tracking/overview.ru.md)

## Источники

- [Configuring a version counter](https://docs.sqlalchemy.org/en/21/orm/versioning.html)
- [Flushing](https://docs.sqlalchemy.org/en/21/orm/session_basics.html#flushing)
- [Asyncio ORM](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html)
