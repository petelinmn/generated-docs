---
title: "Квиз: 09 · Асинхронный доступ"
lang: ru
track: sqlalchemy
kind: module
doc: quiz
slug: 09-asyncio
part: 2
tags: [sqlalchemy, asyncio, async-await, asyncpg, streaming]
versions: "SQLAlchemy 2.1, asyncpg 0.31, aiosqlite; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 09 · Асинхронный доступ

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что из этого не требует `await`?

- A) `session.commit()`
- B) `session.get(Order, 1)`
- C) `session.add(order)`
- D) `session.refresh(order)`

<details>
<summary>Ответ</summary>


**C.** Добавление меняет только память сессии. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Как избежать `MissingGreenlet` для связи?

<details>
<summary>Ответ</summary>


Загрузить заранее (`selectinload`) или явно через `awaitable_attrs`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Зачем `expire_on_commit=False`?

<details>
<summary>Ответ</summary>


Чтобы после фиксации чтение атрибутов не требовало запроса. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Станет ли один запрос быстрее с async?

<details>
<summary>Ответ</summary>


Нет: освобождается поток, а не база. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Где выбирают драйвер?

<details>
<summary>Ответ</summary>


В адресе: `postgresql+asyncpg://…`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Почему `gather` с одной сессией опасен?

<details>
<summary>Ответ</summary>


Соединение одно: выигрыша нет, а ошибка появляется в зависимости от пула. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Как прочитать большую таблицу, не заняв память?

<details>
<summary>Ответ</summary>


`stream_scalars` и `yield_per`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Как вызвать старую функцию, которая принимает `Session`?

<details>
<summary>Ответ</summary>


`await session.run_sync(old_code)`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Почему `await session.delete(order)` требует `await`, а `add` нет?

<details>
<summary>Ответ</summary>


Удаление может загрузить связи для каскада. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Второй асинхронный тест падает с ошибкой о чужом цикле событий. Причина?

<details>
<summary>Ответ</summary>


Соединения пула привязаны к циклу первого теста; берите `NullPool` или один цикл. → [Экспертная теория](expert.ru.md)


</details>
