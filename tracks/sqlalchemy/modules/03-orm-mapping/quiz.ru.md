---
title: "Квиз: 03 · Отображение ORM"
lang: ru
track: sqlalchemy
kind: module
doc: quiz
slug: 03-orm-mapping
part: 1
tags: [sqlalchemy, orm, declarative, mapped-column, session]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Квиз: 03 · Отображение ORM

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что задаёт `Mapped[str | None]`?

- A) необязательный аргумент функции
- B) строковый столбец, допускающий `NULL`
- C) связь
- D) индекс

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что объявляет связь в самой базе?

- A) `relationship`
- B) `ForeignKey`
- C) `back_populates`
- D) `Mapped`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Когда у нового объекта появится `id`?

- A) в конструкторе
- B) после записи в базу (flush или commit)
- C) при `add`
- D) никогда

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как сохранить изменение объекта из сессии?

- A) `product.save()`
- B) `session.commit()`
- C) `session.update(product)`
- D) `engine.commit()`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 `mapped_column(default=0)`, сразу после `Customer()` атрибут равен:

- A) `0`
- B) `None`
- C) ошибка
- D) не определён

<details>
<summary>Ответ</summary>


**B.** Значение подставляется при flush. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Какое значение по умолчанию действует при вставке прямым SQL?

- A) `default`
- B) `server_default`
- C) `onupdate`
- D) любое

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что делает миксин со столбцом?

- A) создаёт отдельную таблицу
- B) добавляет столбец в каждую модель-наследника
- C) связывает таблицы
- D) индексирует

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 `Tea.title == "x"` на классе вернёт:

<details>
<summary>Ответ</summary>


Выражение SQL (`tea.name = :name_1`), а не `bool`. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Вызывается ли `__init__` при загрузке объекта из базы?

<details>
<summary>Ответ</summary>


Нет; для этого есть `@reconstructor`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 `Mapped[str | None] = mapped_column(nullable=False)` даст:

- A) `NULL`
- B) `NOT NULL`
- C) ошибку
- D) зависит от СУБД

<details>
<summary>Ответ</summary>


**B.** Явный параметр сильнее аннотации. → [Экспертная теория](expert.ru.md)


</details>
