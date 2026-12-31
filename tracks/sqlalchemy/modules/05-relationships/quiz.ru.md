---
title: "Квиз: 05 · Связи"
lang: ru
track: sqlalchemy
kind: module
doc: quiz
slug: 05-relationships
part: 1
tags: [sqlalchemy, orm, relationship, many-to-many, cascade]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Квиз: 05 · Связи

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где внешний ключ в связи «заказ — позиции»?

<details>
<summary>Ответ</summary>


В таблице позиций. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что делает `back_populates`?

<details>
<summary>Ответ</summary>


Обновляет вторую сторону в памяти. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Позиция убрана из `order.lines` при `delete-orphan`:

- A) остаётся с `order_id = NULL`
- B) удаляется
- C) удаляется весь заказ
- D) ничего

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Удалятся ли товары вместе с заказом в примере?

<details>
<summary>Ответ</summary>


Нет: каскада от позиции к товару нет. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что задаёт `secondary`?

<details>
<summary>Ответ</summary>


Таблицу-посредника. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Нужна дата начала поставок. Как оформить связь?

<details>
<summary>Ответ</summary>


Отдельным классом. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что даёт `ondelete="CASCADE"` с `passive_deletes`?

<details>
<summary>Ответ</summary>


Дочерние строки удаляет база, коллекция не загружается. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Зачем `remote_side`?

<details>
<summary>Ответ</summary>


Определить направление связи на себя. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Входит ли `delete-orphan` в `all`?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Присвоили `line.order_id`. Изменится ли `line.order` сразу?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>
