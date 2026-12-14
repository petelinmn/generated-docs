---
title: "Exercises: SQLAlchemy"
lang: en
track: postgresql
kind: library
doc: exercises
slug: sqlalchemy
part: 2
tags: [sqlalchemy,orm,python,n-plus-one,unit-of-work]
versions: "SQLAlchemy 2.1.9, psycopg 3.3.9, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# Exercises: SQLAlchemy

🌐 [Русский](exercises.ru.md) · **English**

> Models and data come from [basics](basics.en.md).

## 1. 🟢 Expensive books

**Task:** titles of books priced above 8, alphabetically.

<details><summary>Hint</summary>

`select(Book.title).where(...)`.

</details>

<details><summary>Solution</summary>

```python
with Session(engine) as s:
    print(s.scalars(select(Book.title).where(Book.price > 8).order_by(Book.title)).all())
```

Result: `['A1', 'A2']`.

</details>

## 2. 🟡 Books with authors without N+1

**Task:** print "book, author" with a single query.

<details><summary>Hint</summary>

`joinedload` for many-to-one.

</details>

<details><summary>Solution</summary>

```python
with Session(engine) as s:
    for b in s.scalars(select(Book).options(joinedload(Book.author)).order_by(Book.title)):
        print(b.title, b.author.name)
```

`unique()` is not needed: the relationship is not a collection.

</details>

## 3. 🔴 Authors without books

**Task:** find authors that have no books.

<details><summary>Hint</summary>

Negate `Author.books.any()`.

</details>

<details><summary>Solution</summary>

```python
with Session(engine) as s, s.begin():
    s.add(Author(name="Empty"))
with Session(engine) as s:
    print(s.scalars(select(Author.name).where(~Author.books.any()).order_by(Author.name)).all())
```

`any()` turns into `EXISTS`, and `~` into `NOT EXISTS`. If you ran the examples from the advanced theory, the list also contains the authors `C1` and `C2`.

</details>
