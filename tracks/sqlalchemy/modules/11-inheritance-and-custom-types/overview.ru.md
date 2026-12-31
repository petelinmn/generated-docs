---
title: "11 · Наследование и свои типы"
lang: ru
track: sqlalchemy
kind: module
doc: overview
slug: 11-inheritance-and-custom-types
part: 3
levels: [1, 2, 3, 4]
tags: [sqlalchemy, orm, inheritance, custom-types, hybrid-property, json]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-31
---

# 11 · Наследование и свои типы

🌐 **Русский** · [English](overview.en.md)

> Модель может быть богаче таблицы: разные виды товара — разными классами, деньги — своим типом, а вычисляемая цена работает и в Python, и в SQL.

## Коротко

Модуль описывает товары лавки наследованием, хранит цены в копейках незаметно для кода и фильтрует по вычисляемой цене.

## Ключевые идеи

- Наследование: одна таблица на всех, таблица на класс или полностью раздельные таблицы.
- `TypeDecorator` переводит значение на входе и выходе.
- `hybrid_property` — одно выражение для объекта и для запроса.
- Изменение внутри JSON нужно отслеживать явно.
- Часто вместо наследования хватает связи или столбца `kind`.

## Минимальный пример

```python
from decimal import Decimal

from sqlalchemy import BigInteger, create_engine, select, text
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column
from sqlalchemy.types import TypeDecorator


class Cents(TypeDecorator):
    """Decimal in Python, a whole number of cents in the database."""

    impl = BigInteger
    cache_ok = True  # the type has no parameters that change the SQL

    def process_bind_param(self, value, dialect):
        if value is None:
            return None
        if value != round(value, 2):
            raise ValueError(f"a fraction of a cent: {value}")
        return int(value * 100)

    def process_result_value(self, value, dialect):
        return None if value is None else Decimal(value) / 100


class Base(DeclarativeBase):
    type_annotation_map = {Decimal: Cents}  # every Mapped[Decimal] uses it


class Tea(Base):
    __tablename__ = "tea"

    name: Mapped[str] = mapped_column(primary_key=True)
    price: Mapped[Decimal]


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    session.add_all([Tea(name="Sencha", price=Decimal("12.30")), Tea(name="Assam", price=Decimal("7"))])

with Session(engine) as session:
    print("in the database:", session.execute(text("SELECT price FROM tea ORDER BY name")).scalars().all())
    print("in Python:", session.scalars(select(Tea.price).order_by(Tea.name)).all())
    print("filter:", session.scalars(select(Tea.name).where(Tea.price > Decimal("10"))).all())
```

```text
in the database: [700, 1230]
in Python: [Decimal('7'), Decimal('12.3')]
filter: ['Sencha']
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| виды отличаются двумя-тремя полями | одна таблица |
| у видов много обязательных полей | таблица на класс |
| виды не связаны между собой | разные модели |
| особый формат хранения | `TypeDecorator` |
| вычисляемое поле в фильтре | `hybrid_property` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | одна таблица, `TypeDecorator`, `hybrid_property` |
| [2. Продвинутая теория](advanced.ru.md) | таблица на класс, полиморфная загрузка, JSON, составные значения |
| [3. Экспертная теория](expert.ru.md) | сравнение стратегий, перечисления, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn sqlalchemy 11-inheritance-and-custom-types level 5` |
| 6. Тесты | пока не создан — `/learn sqlalchemy 11-inheritance-and-custom-types level 6` |

## Связанные материалы

- [Отображение ORM](../03-orm-mapping/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [Сложное моделирование в EF Core](../../../entity-framework-core/modules/11-advanced-modeling/overview.ru.md)
