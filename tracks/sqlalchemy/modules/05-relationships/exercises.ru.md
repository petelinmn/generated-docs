---
title: "Упражнения: 05 · Связи"
lang: ru
track: sqlalchemy
kind: module
doc: exercises
slug: 05-relationships
part: 1
tags: [sqlalchemy, orm, relationship, many-to-many, cascade]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Упражнения: 05 · Связи

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Модели — из [базовой теории](basics.ru.md).

## 1. Продано по товарам

**Задача:** выведите суммарное количество каждого товара и номера заказов с `Assam`.

<details>
<summary>Подсказка</summary>


`join` с `group_by`; `Order.lines.any(...)`.


</details>

<details>
<summary>Решение</summary>


```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from models import Line, Order, Product, make_engine

with Session(make_engine()) as session:
    sencha, assam = Product(name="Sencha"), Product(name="Assam")
    session.add_all([
        Order(lines=[Line(product=sencha, quantity=2), Line(product=assam, quantity=1)]),
        Order(lines=[Line(product=sencha, quantity=5)]),
    ])
    session.commit()
    query = (
        select(Product.name, func.sum(Line.quantity))
        .join(Line, Line.product_id == Product.id)
        .group_by(Product.name)
        .order_by(Product.name)
    )
    print(session.execute(query).all())
    print(session.scalars(select(Order.id).where(Order.lines.any(Line.product == assam))).all())
```

```bash
python ex.py
```

```text
[('Assam', 1), ('Sencha', 7)]
[1]
```


</details>

## 2. Отзывы

**Задача:** добавьте товару отзывы, удаляемые вместе с ним.

<details>
<summary>Подсказка</summary>


Класс `Review` и `cascade="all, delete-orphan"`.


</details>

<details>
<summary>Решение</summary>


```python
class Review(Base):
    __tablename__ = "review"
    id: Mapped[int] = mapped_column(primary_key=True)
    product_id: Mapped[int] = mapped_column(ForeignKey("product.id", ondelete="CASCADE"))
    text: Mapped[str]

# in Product
reviews: Mapped[list[Review]] = relationship(cascade="all, delete-orphan", passive_deletes=True)
```


</details>

## 3. Снятие с продажи

**Задача:** «удаление» товара, не ломающее историю заказов.

<details>
<summary>Подсказка</summary>


Флаг вместо `DELETE`.


</details>

<details>
<summary>Решение</summary>


```python
active: Mapped[bool] = mapped_column(default=True)
```

Вместо удаления — `product.active = False`; витрина выбирает `Product.active.is_(True)`, а позиции заказов по-прежнему ссылаются на товар.


</details>
