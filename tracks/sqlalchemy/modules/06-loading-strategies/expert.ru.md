---
title: "06 · Стратегии загрузки: экспертная теория"
lang: ru
track: sqlalchemy
kind: module
doc: expert
slug: 06-loading-strategies
part: 2
tags: [sqlalchemy, orm, n-plus-one, selectinload, joinedload]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 06 · Стратегии загрузки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Все стратегии

| Опция | `lazy=` в модели | SQL |
|---|---|---|
| `lazyload` | `select` | запрос при обращении |
| `selectinload` | `selectin` | второй запрос с `IN` |
| `joinedload` | `joined` | `JOIN` в том же запросе |
| `subqueryload` | `subquery` | второй запрос с подзапросом; обычно вытеснен `selectin` |
| `raiseload` | `raise`, `raise_on_sql` | ошибка |
| `noload` | `noload` | пустое значение; не рекомендуется |

`immediateload` загружает связь отдельным запросом на объект сразу после основного.

Столбцы тоже можно откладывать: `deferred=True` или опция `defer` — большой текст читается только при обращении.

## Подвохи

- Опция `joinedload` не участвует в `where` и `order_by`: соединение анонимно. Для фильтра нужен явный `join`.
- `joinedload` по умолчанию делает `LEFT OUTER JOIN`; `innerjoin=True` меняет на `INNER`.
- Уже загруженная связь не перечитывается повторным запросом; нужен `populate_existing`.
- В `AsyncSession` ленивая загрузка невозможна без `awaitable_attrs` — жадную задают заранее.
- `raiseload` не мешает flush выполнять служебные загрузки.

## Вопросы с собеседований

<details>
<summary>Что такое N+1?</summary>


Запрос за списком и по запросу на элемент.


</details>

<details>
<summary>`selectinload` и `joinedload`?</summary>


Отдельный запрос с `IN` и один с `JOIN`.


</details>

<details>
<summary>Почему не `joinedload` для двух коллекций?</summary>


Строки перемножаются.


</details>

<details>
<summary>Зачем `unique()`?</summary>


Убрать повторы родителя от соединения.


</details>

<details>
<summary>Как найти N+1?</summary>


Считать запросы, `echo=True`, `raiseload`.


</details>

<details>
<summary>Что делает `contains_eager`?</summary>


Заполняет связь из явного `JOIN`.


</details>

<details>
<summary>Что будет с ленивой связью после закрытия сессии?</summary>


`DetachedInstanceError`.


</details>

<details>
<summary>Где задавать стратегию?</summary>


В запросе.


</details>

<details>
<summary>Как не читать большой столбец?</summary>


`defer` или `load_only`.


</details>

<details>
<summary>Как совмещаются `limit` и `joinedload`?</summary>


Запрос оборачивается в подзапрос.


</details>

## Чек-лист code review

- В циклах нет ленивых обращений.
- Коллекции грузятся `selectinload`.
- Для API задана нужная форма данных, а не весь граф.
- Есть тест на число запросов.
- Ради количества не загружаются объекты.

## Связанные материалы

- [Связи](../05-relationships/overview.ru.md)
- [QuerySet и N+1 в Django](../../../django/modules/04-querysets/overview.ru.md)
- [Загрузка связанных данных в EF Core](../../../entity-framework-core/modules/07-loading-related-data/overview.ru.md)

## Источники

- [Loading API](https://docs.sqlalchemy.org/en/21/orm/queryguide/relationships.html#relationship-loader-api)
- [Populate existing](https://docs.sqlalchemy.org/en/21/orm/queryguide/api.html#populate-existing)
- [Preventing implicit IO when using AsyncSession](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html#preventing-implicit-io-when-using-asyncsession)
