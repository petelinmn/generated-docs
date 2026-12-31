---
title: "Квиз: 11 · Наследование и свои типы"
lang: ru
track: sqlalchemy
kind: module
doc: quiz
slug: 11-inheritance-and-custom-types
part: 3
tags: [sqlalchemy, orm, inheritance, custom-types, hybrid-property, json]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-31
---

# Квиз: 11 · Наследование и свои типы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Почему `grams` в одной таблице объявлен как `int | None`?

- A) вес может быть неизвестен
- B) у чайников этого поля нет, а таблица общая
- C) так требует `polymorphic_on`
- D) SQLite не поддерживает `NOT NULL`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что вернёт `select(Product)`?

<details>
<summary>Ответ</summary>


Объекты разных классов: `Tea`, `Teapot`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Какой метод типа работает при чтении из базы?

<details>
<summary>Ответ</summary>


`process_result_value`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Зачем `hybrid_property` вместо `property`?

<details>
<summary>Ответ</summary>


Его можно использовать в `select` и `where`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему не `float` для цены?

<details>
<summary>Ответ</summary>


Двоичные дроби не хранят 0.1 точно. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Список платежей дал по запросу на каждый. Как исправить?

<details>
<summary>Ответ</summary>


`selectin_polymorphic` или `with_polymorphic`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 `shop.settings["open"] = 9` не сохранилось. Причина?

<details>
<summary>Ответ</summary>


Обычный `JSON` не следит за содержимым; нужен `MutableDict`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Как изменить часть составного значения?

<details>
<summary>Ответ</summary>


Присвоить новый объект целиком. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Элемент `PAID` переименовали в `SETTLED`, и чтение сломалось. Почему?

<details>
<summary>Ответ</summary>


В базе хранилось имя, а не значение. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Что будет, если не задать `cache_ok`?

<details>
<summary>Ответ</summary>


Предупреждение и построение SQL при каждом вызове. → [Экспертная теория](expert.ru.md)


</details>
