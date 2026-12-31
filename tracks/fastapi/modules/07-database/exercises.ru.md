---
title: "Упражнения: 07 · База данных"
lang: ru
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

# Упражнения: 07 · База данных

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Частичное изменение

**Задача:** добавьте `PATCH /teas/{id}`, меняющий только переданные поля.

<details>
<summary>Подсказка</summary>


Все поля схемы необязательны, а `exclude_unset` отличает «не передано» от `null`.


</details>

<details>
<summary>Решение</summary>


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

## 2. Чай с отзывами

**Задача:** верните один чай с отзывами не более чем двумя запросами и запретите скрытую загрузку.

<details>
<summary>Решение</summary>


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

## 3. Заказ целиком

**Задача:** создайте заказ и спишите товар так, чтобы не осталось половины работы.

<details>
<summary>Решение</summary>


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

Исключение до `commit` откатит и списание.


</details>
