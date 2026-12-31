---
title: "05 · Связи: базовая теория"
lang: ru
track: sqlalchemy
kind: module
doc: basics
slug: 05-relationships
part: 1
tags: [sqlalchemy, orm, relationship, many-to-many, cascade]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 05 · Связи: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-session/basics.ru.md), [JOIN](../../../sql/modules/03-joins/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Заказ «Лавки чая» состоит из позиций, позиция ссылается на товар, у товара есть метки. В базе это внешние ключи. Коду удобнее писать `order.lines` и `product.tags`, а номера заполнять не вручную. К концу модуля читатель умеет:

- описывать связи один ко многим и многие ко многим;
- сохранять граф объектов одним `add`;
- управлять тем, что удаляется вместе с объектом.

## Модель: ключ и ссылка

**Внешний ключ** (foreign key) — столбец со значением первичного ключа другой таблицы. **Связь** (`relationship`) — атрибут модели, дающий по этому ключу сами объекты.

```mermaid
erDiagram
  ORDERS ||--o{ LINE : contains
  PRODUCT ||--o{ LINE : "is ordered in"
  PRODUCT ||--o{ PRODUCT_TAG : has
  TAG ||--o{ PRODUCT_TAG : marks
```

| Связь | Где внешний ключ | Атрибуты |
|---|---|---|
| один ко многим | на стороне «много» | список у одной, объект у другой |
| многие ко многим | в таблице-посреднике | списки с обеих сторон |

## Подготовка

Файл `models.py`:

```python
from sqlalchemy import Column, ForeignKey, Table, create_engine, event
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column, relationship


class Base(DeclarativeBase):
    pass


product_tag = Table(
    "product_tag",
    Base.metadata,
    Column("product_id", ForeignKey("product.id"), primary_key=True),
    Column("tag_id", ForeignKey("tag.id"), primary_key=True),
)


class Order(Base):
    __tablename__ = "orders"

    id: Mapped[int] = mapped_column(primary_key=True)
    lines: Mapped[list["Line"]] = relationship(back_populates="order", cascade="all, delete-orphan")


class Line(Base):
    __tablename__ = "line"

    id: Mapped[int] = mapped_column(primary_key=True)
    order_id: Mapped[int] = mapped_column(ForeignKey("orders.id"))
    product_id: Mapped[int] = mapped_column(ForeignKey("product.id"))
    quantity: Mapped[int]
    order: Mapped[Order] = relationship(back_populates="lines")
    product: Mapped["Product"] = relationship()


class Product(Base):
    __tablename__ = "product"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]
    tags: Mapped[list["Tag"]] = relationship(secondary=product_tag, back_populates="products")


class Tag(Base):
    __tablename__ = "tag"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str] = mapped_column(unique=True)
    products: Mapped[list[Product]] = relationship(secondary=product_tag, back_populates="tags")


def make_engine():
    engine = create_engine("sqlite:///:memory:")

    @event.listens_for(engine, "connect")
    def enforce_foreign_keys(connection, record):
        connection.execute("PRAGMA foreign_keys=ON")

    Base.metadata.create_all(engine)
    return engine
```

SQLite по умолчанию не проверяет внешние ключи, поэтому включена настройка `PRAGMA foreign_keys=ON`.

## Один ко многим

```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from models import Line, Order, Product, make_engine

with Session(make_engine()) as session:
    sencha, assam = Product(name="Sencha"), Product(name="Assam")
    order = Order(lines=[Line(product=sencha, quantity=2)])
    extra = Line(product=assam, quantity=1)
    print("before append:", extra.order)
    order.lines.append(extra)
    print("after append:", extra.order is order)

    session.add(order)  # lines and products are added by cascade
    print("pending:", len(session.new))
    session.commit()
    print("ids:", order.id, [(line.order_id, line.product.name, line.quantity) for line in order.lines])

    order.lines.remove(order.lines[0])
    session.commit()
    print("lines left:", session.scalar(select(func.count()).select_from(Line)))

    session.delete(order)
    session.commit()
    print("after delete:", session.scalar(select(func.count()).select_from(Line)),
          session.scalar(select(func.count()).select_from(Product)))
```

```bash
python orders.py
```

```text
before append: None
after append: True
pending: 5
ids: 1 [(1, 'Sencha', 2), (1, 'Assam', 1)]
lines left: 1
after delete: 0 2
```

Разбор:

- `back_populates` связывает два атрибута: добавление в `order.lines` сразу заполнило `extra.order`, ещё без базы.
- `session.add(order)` добавил позиции и товары: это каскад `save-update`, включённый по умолчанию. Всего пять объектов.
- `order_id` и `product_id` заполнены сессией: она вставила сначала родителей.
- `delete-orphan`: позиция, убранная из списка, удалена из базы.
- `cascade="all, ..."`: вместе с заказом удалены его позиции. Товары остались — от `Line` к `Product` каскада удаления нет.

## Многие ко многим

```python
from sqlalchemy import select
from sqlalchemy.orm import Session

from models import Product, Tag, make_engine, product_tag

with Session(make_engine()) as session:
    green, japan = Tag(name="green"), Tag(name="japan")
    sencha = Product(name="Sencha", tags=[green, japan])
    longjing = Product(name="Longjing", tags=[green])
    session.add_all([sencha, longjing])
    session.commit()
    print([p.name for p in green.products])
    print(session.execute(select(product_tag).order_by(*product_tag.c)).all())

    sencha.tags.remove(japan)
    session.commit()
    print(session.execute(select(product_tag).order_by(*product_tag.c)).all())
    print(session.scalars(select(Tag.name).order_by(Tag.id)).all())

    found = session.scalars(select(Product.name).join(Product.tags).where(Tag.name == "green")).all()
    print(found)
    print(session.scalars(select(Product.name).where(~Product.tags.any())).all())
```

```bash
python tags.py
```

```text
['Sencha', 'Longjing']
[(1, 1), (1, 2), (2, 1)]
[(1, 1), (2, 1)]
['green', 'japan']
['Sencha', 'Longjing']
[]
```

- `secondary` указывает таблицу-посредника. Её строки сессия добавляет и удаляет сама.
- `remove` убрал только связь: метка `japan` осталась.
- Фильтр по связанной таблице пишется через `join(Product.tags)`; `any()` строит `EXISTS`, а `~` отрицает: товары без меток (здесь таких нет).

## Удаление того, на что ссылаются

```python
from sqlalchemy.exc import IntegrityError
from sqlalchemy.orm import Session

from models import Line, Order, Product, make_engine

with Session(make_engine()) as session:
    sencha = Product(name="Sencha")
    session.add(Order(lines=[Line(product=sencha, quantity=1)]))
    session.commit()
    session.delete(sencha)
    try:
        session.commit()
    except IntegrityError as error:
        print(error.orig)
```

```bash
python nocascade.py
```

```text
FOREIGN KEY constraint failed
```

Товар есть в заказе, и база отказала. Это правильное поведение: история заказов не должна терять позиции. Такие товары не удаляют, а помечают снятыми с продажи.

## Когда использовать

**Каскад удаления уместен**, когда дочерний объект не имеет смысла без родителя (позиция без заказа).

**Неуместен** для самостоятельных объектов: товар, клиент, метка.

| Отношение | Настройка |
|---|---|
| часть целого | `cascade="all, delete-orphan"` |
| ссылка на справочник | каскад по умолчанию |
| связь с данными (дата, количество) | отдельный класс, а не `secondary` |

## Попробуйте сами

<details>
<summary>Уберите `delete-orphan` из `Order.lines`. Что будет при `order.lines.remove(...)`?</summary>


Сессия попытается записать `order_id = NULL`; столбец не допускает `NULL`, и `commit` даст `IntegrityError`.


</details>

<details>
<summary>Что напечатает последняя строка `tags.py`, если у `Longjing` убрать все метки?</summary>


`['Longjing']`: `~Product.tags.any()` выбирает товары без меток.


</details>

## Ошибки новичка

- ❌ Есть `relationship`, но нет `ForeignKey` → ✅ ошибка конфигурации; нужны оба.
- ❌ Две связи без `back_populates` → ✅ стороны расходятся в памяти.
- ❌ `cascade="all, delete"` от позиции к товару → ✅ каскад только от целого к части.
- ❌ Заполнять `order_id` и объект разными значениями → ✅ что-то одно.

## Итоги

- Внешний ключ хранит связь, `relationship` даёт объекты.
- Сессия сама заполняет ключи и выбирает порядок записи.
- Многие ко многим — через `secondary` или отдельный класс.
- Каскады задают судьбу частей.

**Дальше:** `order.lines` выглядит как обычный список, но каждое первое обращение — это запрос к базе. Сто заказов — сто запросов: [модуль 06](../06-loading-strategies/overview.ru.md).

## Связанные материалы

- [Сессия](../04-session/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [JOIN](../../../sql/modules/03-joins/overview.ru.md)

## Источники

- [Basic relationship patterns](https://docs.sqlalchemy.org/en/21/orm/basic_relationships.html)
- [Cascades](https://docs.sqlalchemy.org/en/21/orm/cascades.html)
- [SQLite: foreign key support](https://docs.sqlalchemy.org/en/21/dialects/sqlite.html#foreign-key-support)
