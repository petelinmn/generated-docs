---
title: "Упражнения: SQLAlchemy"
lang: ru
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

# Упражнения: SQLAlchemy

🌐 **Русский** · [English](exercises.en.md)

> Модели и данные — из [базовой теории](basics.ru.md).

## 1. 🟢 Дорогие книги

**Задача:** названия книг дороже 8 по алфавиту.

<details><summary>Подсказка</summary>

`select(Book.title).where(...)`.

</details>

<details><summary>Решение</summary>

```python
with Session(engine) as s:
    print(s.scalars(select(Book.title).where(Book.price > 8).order_by(Book.title)).all())
```

Результат: `['A1', 'A2']`.

</details>

## 2. 🟡 Книги с авторами без N+1

**Задача:** выведите «книга — автор» за один запрос.

<details><summary>Подсказка</summary>

`joinedload` для связи «многие к одному».

</details>

<details><summary>Решение</summary>

```python
with Session(engine) as s:
    for b in s.scalars(select(Book).options(joinedload(Book.author)).order_by(Book.title)):
        print(b.title, b.author.name)
```

`unique()` здесь не нужен: связь не коллекция.

</details>

## 3. 🔴 Авторы без книг

**Задача:** найдите авторов, у которых нет книг.

<details><summary>Подсказка</summary>

`Author.books.any()` с отрицанием.

</details>

<details><summary>Решение</summary>

```python
with Session(engine) as s, s.begin():
    s.add(Author(name="Empty"))
with Session(engine) as s:
    print(s.scalars(select(Author.name).where(~Author.books.any()).order_by(Author.name)).all())
```

`any()` превращается в `EXISTS`, `~` — в `NOT EXISTS`. Если выполняли примеры из продвинутой теории, в списке будут и авторы `C1`, `C2`.

</details>
