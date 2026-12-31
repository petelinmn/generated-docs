---
title: "Exercises: 05 · Relationships"
lang: en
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

# Exercises: 05 · Relationships

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. The models are from the [basics](basics.en.md).

## 1. Sold per product

**Task:** print the total quantity of each product and the numbers of orders with `Assam`.

<details>
<summary>Hint</summary>


`join` with `group_by`; `Order.lines.any(...)`.


</details>

<details>
<summary>Solution</summary>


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

## 2. Reviews

**Task:** give a product reviews deleted together with it.

<details>
<summary>Hint</summary>


A `Review` class and `cascade="all, delete-orphan"`.


</details>

<details>
<summary>Solution</summary>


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

## 3. Discontinuing

**Task:** "deleting" a product without breaking the order history.

<details>
<summary>Hint</summary>


A flag instead of `DELETE`.


</details>

<details>
<summary>Solution</summary>


```python
active: Mapped[bool] = mapped_column(default=True)
```

Instead of deleting set `product.active = False`; the storefront selects `Product.active.is_(True)`, and order lines still refer to the product.


</details>
