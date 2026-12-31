---
title: "Квиз: 04 · Сессия"
lang: ru
track: sqlalchemy
kind: module
doc: quiz
slug: 04-session
part: 1
tags: [sqlalchemy, session, unit-of-work, identity-map, transactions]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Квиз: 04 · Сессия

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Объект после `add`, но до `flush`:

- A) transient
- B) pending
- C) persistent
- D) detached

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Виден ли `flush` другим соединениям?

<details>
<summary>Ответ</summary>


Нет, пока нет `commit`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `get` дважды с одним ключом в одной сессии:

<details>
<summary>Ответ</summary>


Один объект, второй раз без запроса. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что нужно после `IntegrityError` при `flush`?

<details>
<summary>Ответ</summary>


`rollback`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему после `commit` чтение атрибута вызвало `SELECT`?

<details>
<summary>Ответ</summary>


Атрибуты помечены устаревшими. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что вернёт `merge`?

<details>
<summary>Ответ</summary>


Объект этой сессии, не переданный. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Зачем `begin_nested`?

<details>
<summary>Ответ</summary>


Откатить часть транзакции. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Откуда `DetachedInstanceError` после закрытия сессии?

<details>
<summary>Ответ</summary>


Атрибут устарел, а загрузить его негде. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Что делает `version_id_col`?

<details>
<summary>Ответ</summary>


Добавляет проверку версии в `UPDATE` и `DELETE`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Выполнит ли `delete()` с условием ORM-каскады?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>
