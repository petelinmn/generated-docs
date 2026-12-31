---
title: "11 · Наследование и свои типы: экспертная теория"
lang: ru
track: sqlalchemy
kind: module
doc: expert
slug: 11-inheritance-and-custom-types
part: 3
tags: [sqlalchemy, orm, inheritance, custom-types, hybrid-property, json]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-31
---

# 11 · Наследование и свои типы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Сравнение стратегий

| | Одна таблица | Таблица на класс | Отдельные таблицы |
|---|---|---|---|
| чтение списка | один запрос | `JOIN` или ещё запросы | `UNION` |
| `NOT NULL` у полей вида | только `CHECK` | да | да |
| новый вид | новые столбцы | новая таблица | новая таблица |
| внешний ключ на базовый класс | да | да | нет |
| настройка | `polymorphic_on` | внешний ключ на базовую | `concrete: True` |

## Перечисления

```python
import enum

from sqlalchemy import Enum, create_engine, text
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column


class Status(enum.Enum):
    NEW = "new"
    PAID = "paid"


class Base(DeclarativeBase):
    pass


class Order(Base):
    __tablename__ = "orders"

    id: Mapped[int] = mapped_column(primary_key=True)
    by_name: Mapped[Status]
    by_value: Mapped[Status] = mapped_column(
        Enum(Status, values_callable=lambda e: [m.value for m in e], native_enum=False, create_constraint=True)
    )


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    session.add(Order(by_name=Status.PAID, by_value=Status.PAID))
with engine.connect() as connection:
    print(connection.execute(text("SELECT by_name, by_value FROM orders")).one())
```

```text
('PAID', 'paid')
```

По умолчанию в базу попадает **имя** элемента (`PAID`), а не значение. Переименование в коде сломает чтение старых строк. `values_callable` хранит значения. `native_enum=False` создаёт строку с `CHECK` вместо типа `ENUM`, который в PostgreSQL трудно менять.

## Справочник `TypeDecorator`

| Метод или поле | Зачем |
|---|---|
| `impl` | тип, который лежит в базе |
| `cache_ok` | разрешает кэшировать запросы с этим типом |
| `process_bind_param` | Python → база |
| `process_result_value` | база → Python |
| `load_dialect_impl` | другой тип для каждой СУБД |
| `coerce_compared_value` | каким типом считать второй операнд |
| `comparator_factory` | свои операторы |

## Подвохи

- Без `cache_ok` SQLAlchemy предупреждает и не кэширует запрос: каждый вызов строит SQL заново.
- `CHECK` и агрегаты видят копейки: `func.sum(Tea.price)` сохранит тип, а `text()` вернёт целое.
- `@validates` не срабатывает при `update()` и массовой вставке.
- Деление в hybrid ведёт себя по-разному: `//` в Python округляет вниз, целочисленное деление в SQL — к нулю.
- `isinstance` после смены `kind` прямым SQL устареет до перечитывания: identity map хранит старый класс.
- Глубокое наследование joined добавляет `JOIN` на каждый уровень.

## Вопросы с собеседований

<details>
<summary>Какие есть стратегии наследования?</summary>


Одна таблица, таблица на класс, отдельные таблицы.


</details>

<details>
<summary>Что такое дискриминатор?</summary>


Столбец, по которому выбирается класс строки.


</details>

<details>
<summary>Главный недостаток одной таблицы?</summary>


Поля видов обязаны допускать `NULL`.


</details>

<details>
<summary>Главный недостаток таблицы на класс?</summary>


Соединения или дополнительные запросы.


</details>

<details>
<summary>Чем hybrid отличается от property?</summary>


Работает и на уровне класса, порождая SQL.


</details>

<details>
<summary>Когда hybrid нужно отдельное выражение?</summary>


Когда код Python не переводится: `if`, вызовы функций, строки.


</details>

<details>
<summary>Зачем `cache_ok`?</summary>


Подтверждает, что тип безопасно использовать в ключе кэша запросов.


</details>

<details>
<summary>Почему изменение в JSON не сохранилось?</summary>


Обычный тип не отслеживает изменения внутри словаря.


</details>

<details>
<summary>Как хранить деньги?</summary>


`NUMERIC` или целое число копеек, никогда не `float`.


</details>

<details>
<summary>Что хранит `Enum` по умолчанию?</summary>


Имена элементов, а не значения.


</details>

## Чек-лист code review

- Наследование оправдано поведением, а не экономией строк.
- Список базового класса не порождает N+1.
- У своих типов задан `cache_ok`, обработан `None`.
- Изменяемый JSON обёрнут в `MutableDict`.
- Правила, важные для данных, есть и в базе.

## Связанные материалы

- [Отображение ORM](../03-orm-mapping/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [Сложное моделирование в EF Core](../../../entity-framework-core/modules/11-advanced-modeling/overview.ru.md)

## Источники

- [Concrete table inheritance](https://docs.sqlalchemy.org/en/21/orm/inheritance.html#concrete-table-inheritance)
- [TypeDecorator](https://docs.sqlalchemy.org/en/21/core/custom_types.html#sqlalchemy.types.TypeDecorator)
- [Enum](https://docs.sqlalchemy.org/en/21/core/type_basics.html#sqlalchemy.types.Enum)
