---
title: "05 · Связи: экспертная теория"
lang: ru
track: sqlalchemy
kind: module
doc: expert
slug: 05-relationships
part: 1
tags: [sqlalchemy, orm, relationship, many-to-many, cascade]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 05 · Связи: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Каскады ORM

| Значение | Что передаётся дочерним объектам |
|---|---|
| `save-update` | `add` (по умолчанию) |
| `merge` | `merge` (по умолчанию) |
| `delete` | `delete` |
| `delete-orphan` | удаление отсоединённого от родителя |
| `refresh-expire`, `expunge` | `refresh`/`expire`, `expunge` |
| `all` | всё, кроме `delete-orphan` |

## Значения `lazy`

| Значение | Поведение |
|---|---|
| `select` | запрос при первом обращении (по умолчанию) |
| `selectin`, `joined` | загружать сразу |
| `raise` | ошибка при ленивом обращении |
| `write_only` | коллекцию не читают целиком, только добавляют и строят запросы |
| `dynamic` | устаревший вариант; вместо него `write_only` |

## Подвохи

- Несколько внешних ключей на одну таблицу требуют `foreign_keys=` в связи.
- `secondary`-таблицу не стоит одновременно отображать классом и менять обоими способами: получите конфликт записей.
- `delete-orphan` на стороне «много к одному» требует `single_parent=True` и обычно является ошибкой замысла.
- Изменение `line.order_id` не обновляет `line.order`, пока объект не устареет.
- Уже загруженная коллекция не узнаёт о строках, добавленных запросом `insert`.

## Вопросы с собеседований

<details>
<summary>Чем `ForeignKey` отличается от `relationship`?</summary>


Ограничение в базе и атрибут объекта.


</details>

<details>
<summary>Что делает `back_populates`?</summary>


Синхронизирует две стороны связи.


</details>

<details>
<summary>`delete` и `delete-orphan`?</summary>


Удаление с родителем; удаление ещё и при отсоединении.


</details>

<details>
<summary>Как хранится многие ко многим?</summary>


Через таблицу-посредника.


</details>

<details>
<summary>Когда нужен association object?</summary>


Когда у связи есть свои поля.


</details>

<details>
<summary>Каскад ORM и `ondelete`?</summary>


Выполняет сессия; выполняет база.


</details>

<details>
<summary>Что такое `passive_deletes`?</summary>


Не загружать коллекцию ради удаления.


</details>

<details>
<summary>Что значит `remote_side`?</summary>


Направление связи модели с собой.


</details>

<details>
<summary>Почему `any()`, а не `join`?</summary>


`EXISTS` не размножает строки.


</details>

<details>
<summary>Что делать с огромной коллекцией?</summary>


`write_only` или отдельный запрос.


</details>

## Чек-лист code review

- У двусторонней связи есть `back_populates`.
- Каскад удаления только от целого к части.
- Большие коллекции не загружаются целиком.
- `ondelete` и ORM-каскад не противоречат друг другу.
- В SQLite тесты включают проверку внешних ключей.

## Связанные материалы

- [Сессия](../04-session/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [JOIN](../../../sql/modules/03-joins/overview.ru.md)

## Источники

- [Relationship API](https://docs.sqlalchemy.org/en/21/orm/relationship_api.html)
- [Working with large collections](https://docs.sqlalchemy.org/en/21/orm/large_collections.html)
- [Configuring how relationship joins](https://docs.sqlalchemy.org/en/21/orm/join_conditions.html)
