---
title: "11 · Наследование и свои типы: базовая теория"
lang: ru
track: sqlalchemy
kind: module
doc: basics
slug: 11-inheritance-and-custom-types
part: 3
tags: [sqlalchemy, orm, inheritance, custom-types, hybrid-property, json]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-31
---

# 11 · Наследование и свои типы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [отображение ORM](../03-orm-mapping/basics.ru.md), [ООП в Python](../../../python/modules/05-oop/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В лавке продают чай и чайники. У чая есть вес, у чайника — объём, а цена и название есть у обоих. Реляционная таблица наследования не знает. К концу модуля читатель умеет:

- хранить родственные классы в базе;
- завести свой тип столбца;
- использовать вычисляемое поле в запросе.

## Модель: анкета с общей частью

Есть три способа собрать анкеты разных посетителей. Один бланк на всех, где лишние графы пусты, — **одна таблица** (single table). Общая страница и приложенный лист — **таблица на класс** (joined table). Разные бланки без общего — **отдельные таблицы** (concrete table). В первом случае на бланке нужна отметка, чья это анкета: столбец-**дискриминатор**.

```mermaid
flowchart LR
  subgraph single[single table]
    P1[product: id, kind, name, grams, volume_ml]
  end
  subgraph joined[joined table]
    P2[payment: id, kind, amount] --- C[payment_card: id, last4]
    P2 --- D[payment_cash: id, given]
  end
```

## Подготовка

```bash
python -m pip install sqlalchemy
```

## Одна таблица

```python
from sqlalchemy import create_engine, select
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column


class Base(DeclarativeBase):
    pass


class Product(Base):
    __tablename__ = "product"

    id: Mapped[int] = mapped_column(primary_key=True)
    kind: Mapped[str]
    name: Mapped[str]

    __mapper_args__ = {"polymorphic_on": "kind", "polymorphic_identity": "product"}

    def label(self) -> str:
        return self.name


class Tea(Product):
    grams: Mapped[int | None]  # stored in the same table, so it may be NULL

    __mapper_args__ = {"polymorphic_identity": "tea"}

    def label(self) -> str:
        return f"{self.name}, {self.grams} g"


class Teapot(Product):
    volume_ml: Mapped[int | None]

    __mapper_args__ = {"polymorphic_identity": "teapot"}

    def label(self) -> str:
        return f"{self.name}, {self.volume_ml} ml"


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
print("tables:", list(Base.metadata.tables), "columns:", Product.__table__.columns.keys())
with Session(engine) as session, session.begin():
    session.add_all([Tea(name="Sencha", grams=100), Teapot(name="Kyusu", volume_ml=300)])

with Session(engine) as session:
    for product in session.scalars(select(Product).order_by(Product.id)):
        print(type(product).__name__, "|", product.kind, "|", product.label())
    print(select(Tea.name).compile(engine, compile_kwargs={"literal_binds": True}))
```

```text
tables: ['product'] columns: ['id', 'kind', 'name', 'grams', 'volume_ml']
Tea | tea | Sencha, 100 g
Teapot | teapot | Kyusu, 300 ml
SELECT product.name 
FROM product 
WHERE product.kind IN ('tea')
```

Разбор:

- `polymorphic_on` называет дискриминатор, `polymorphic_identity` — его значение для класса.
- Запрос `select(Product)` вернул объекты разных классов, и `label()` у каждого свой.
- `select(Tea)` сам добавил условие по `kind`.
- `grams` и `volume_ml` лежат в общей таблице, поэтому обязаны допускать `NULL`.

## Свой тип

Деньги нельзя хранить в `float`: `0.1 + 0.2` не равно `0.3`. В базе удобно целое число копеек, в коде — `Decimal`:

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

- `process_bind_param` работает на пути в базу, `process_result_value` — обратно.
- Условие `Tea.price > Decimal("10")` тоже прошло через тип и сравнило копейки.
- `type_annotation_map` применяет тип ко всем `Mapped[Decimal]`.

## Вычисляемое поле

```python
from sqlalchemy import case, create_engine, select
from sqlalchemy.ext.hybrid import hybrid_property
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, validates


class Base(DeclarativeBase):
    pass


class Tea(Base):
    __tablename__ = "tea"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]
    price: Mapped[int]
    discount: Mapped[int] = mapped_column(default=0)

    @validates("discount")
    def check_discount(self, key, value):
        if not 0 <= value <= 90:
            raise ValueError(f"a discount of {value}%")
        return value

    @hybrid_property
    def final_price(self) -> int:
        return self.price * (100 - self.discount) // 100

    @hybrid_property
    def level(self) -> str:
        return "expensive" if self.final_price > 1000 else "ordinary"

    @level.inplace.expression
    @classmethod
    def _level_sql(cls):
        return case((cls.final_price > 1000, "expensive"), else_="ordinary")


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    session.add_all([Tea(name="Gyokuro", price=2000, discount=20), Tea(name="Sencha", price=500)])

tea = Tea(name="Matcha", price=1500, discount=50)
print("without a database:", tea.final_price, tea.level)
with Session(engine) as session:
    print("in a query:", session.execute(select(Tea.name, Tea.final_price).where(Tea.level == "expensive")).all())
print(select(Tea.final_price))
try:
    Tea(name="Free", price=1, discount=100)
except ValueError as error:
    print("ValueError:", error)
```

```text
without a database: 750 ordinary
in a query: [('Gyokuro', 1600)]
SELECT (tea.price * (:discount_1 - tea.discount)) / :param_1 AS final_price 
FROM tea
ValueError: a discount of 100%
```

- Одно и то же `final_price` посчиталось в Python без базы и превратилось в SQL в запросе.
- Для `level` нужна вторая версия: `if` в SQL не переводится, поэтому дано выражение `case`.
- `@validates` проверяет значение при присваивании.

## Когда использовать

| Критерий | Наследование | Столбец `kind` | Отдельные модели |
|---|---|---|---|
| разное поведение | методы классов | `if` в коде | свои методы |
| общий список | один запрос | один запрос | `UNION` |
| обязательные поля вида | в joined | нет | да |

## Попробуйте сами

<details>
<summary>Добавьте строку с `kind = 'cup'` прямым SQL и прочитайте `select(Product)`.</summary>


Ошибка: `No such polymorphic_identity 'cup' is defined`. SQLAlchemy не знает, какой класс создать.


</details>

<details>
<summary>Уберите `@level.inplace.expression`.</summary>


`Tea.level == "expensive"` не сработает как нужно: `if` получит выражение SQL вместо значения и выдаст `TypeError`.


</details>

## Ошибки новичка

- ❌ `float` для денег → ✅ целые копейки или `NUMERIC`.
- ❌ Наследование ради одного поля → ✅ столбец.
- ❌ Обычное `@property` в `where` → ✅ `hybrid_property`.

## Итоги

- Дискриминатор говорит, какой класс создать.
- Свой тип прячет формат хранения.
- Hybrid описывает вычисление один раз.

**Дальше:** двое меняют одну строку одновременно — [модуль 12](../12-concurrency/overview.ru.md).

## Связанные материалы

- [Отображение ORM](../03-orm-mapping/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [Сложное моделирование в EF Core](../../../entity-framework-core/modules/11-advanced-modeling/overview.ru.md)

## Источники

- [Mapping class inheritance hierarchies](https://docs.sqlalchemy.org/en/21/orm/inheritance.html)
- [Custom types](https://docs.sqlalchemy.org/en/21/core/custom_types.html)
- [Hybrid attributes](https://docs.sqlalchemy.org/en/21/orm/extensions/hybrid.html)
