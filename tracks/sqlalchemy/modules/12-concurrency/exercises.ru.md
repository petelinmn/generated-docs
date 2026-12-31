---
title: "Упражнения: 12 · Конкурентность"
lang: ru
track: sqlalchemy
kind: module
doc: exercises
slug: 12-concurrency
part: 3
tags: [sqlalchemy, concurrency, locking, isolation-levels, optimistic-locking, transactions]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 12 · Конкурентность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Продажа одной командой

**Задача:** спишите `n` пачек без блокировки чтением и узнайте, хватило ли чая.

<details>
<summary>Решение</summary>


```python
def take(session, tea, n) -> bool:
    statement = update(Stock).where(Stock.tea == tea, Stock.count >= n).values(count=Stock.count - n)
    return session.execute(statement).rowcount == 1
```

Условие проверяется вместе с изменением; ноль строк означает «не хватило».


</details>

## 2. Перевод между складами

**Задача:** переместите пачки между двумя строками без взаимной блокировки.

<details>
<summary>Подсказка</summary>


Порядок блокировок не должен зависеть от направления перевода.


</details>

<details>
<summary>Решение</summary>


```python
def transfer(session, source, target, n):
    rows = select(Stock).where(Stock.tea.in_([source, target])).order_by(Stock.tea).with_for_update()
    stocks = {stock.tea: stock for stock in session.scalars(rows)}
    if stocks[source].count < n:
        raise ValueError("not enough")
    stocks[source].count -= n
    stocks[target].count += n
```


</details>

## 3. Версия через HTTP

**Задача:** как клиент API участвует в оптимистичной блокировке?

<details>
<summary>Решение</summary>


`GET` возвращает версию в заголовке `ETag: "3"`. Клиент присылает её в `If-Match: "3"` вместе с `PUT`. Сервер сравнивает версию с прочитанной и при расхождении отвечает `412 Precondition Failed`; гонку между сравнением и записью закрывает `version_id_col`, его `StaleDataError` тоже превращают в `412`.


</details>
