---
title: "Exercises: 07 · The database"
lang: en
track: fastapi
kind: module
doc: exercises
slug: 07-database
part: 2
tags: [fastapi, sqlalchemy, database-session, transactions, connection-pool]
versions: "FastAPI 0.170, SQLAlchemy 2.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Exercises: 07 · The database

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A partial change

**Task:** add `PATCH /teas/{id}` changing only the passed fields.

<details>
<summary>Hint</summary>


All fields of the schema are optional, and `exclude_unset` tells "not passed" from `null`.


</details>

<details>
<summary>Solution</summary>


```python
class TeaPatch(BaseModel):
    name: str | None = Field(default=None, max_length=50)
    price: int | None = Field(default=None, gt=0)


@app.patch("/teas/{tea_id}")
def patch_tea(tea_id: int, data: TeaPatch, db: Db) -> TeaOut:
    tea = db.get(Tea, tea_id)
    if tea is None:
        raise HTTPException(404, "no such tea")
    for name, value in data.model_dump(exclude_unset=True).items():
        setattr(tea, name, value)
    db.commit()
    return tea
```


</details>

## 2. A tea with reviews

**Task:** return one tea with reviews with at most two queries and forbid hidden loading.

<details>
<summary>Solution</summary>


```python
reviews: Mapped[list["Review"]] = relationship(lazy="raise")


@app.get("/teas/{tea_id}/full")
def full(tea_id: int, db: Db) -> TeaWithReviews:
    tea = db.get(Tea, tea_id, options=[selectinload(Tea.reviews)])
    if tea is None:
        raise HTTPException(404)
    return tea
```


</details>

## 3. A whole order

**Task:** create an order and write goods off so that no half of the work remains.

<details>
<summary>Solution</summary>


```python
@app.post("/orders", status_code=201)
def place(data: OrderIn, db: Db) -> OrderOut:
    changed = db.execute(
        update(Tea).where(Tea.id == data.tea_id, Tea.stock >= data.count)
        .values(stock=Tea.stock - data.count)
    )
    if changed.rowcount == 0:
        raise HTTPException(409, "not enough in stock")
    order = Order(tea_id=data.tea_id, count=data.count)
    db.add(order)
    db.commit()  # both changes together
    return order
```

An exception before `commit` rolls the write-off back too.


</details>
