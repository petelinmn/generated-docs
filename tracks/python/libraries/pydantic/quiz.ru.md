---
title: "Квиз: Pydantic"
lang: ru
track: python
kind: library
doc: quiz
slug: pydantic
part: 2
tags: [pydantic,validation,serialization,settings,json-schema]
versions: "Pydantic 2.14, pydantic-settings 2.16, Python 3.15"
status: draft
updated: 2026-12-04
---

# Квиз: Pydantic

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что даст `User(id="42")` при `id: int`?

- A) `TypeError`
- B) `id == 42` (int)
- C) `ValidationError`
- D) `id == "42"`

<details><summary>Ответ</summary>

**B.** Lax-режим приводит строки.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что происходит с лишним полем по умолчанию?

- A) Сохраняется
- B) Предупреждение
- C) Игнорируется
- D) Ошибка

<details><summary>Ответ</summary>

**C.** `extra="ignore"`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как получить JSON-совместимый dict с датами-строками?

- A) `model_dump()`
- B) `dict(model)`
- C) `model.json()`
- D) `model_dump(mode="json")`

<details><summary>Ответ</summary>

**D.** `.json()` — API v1.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Сколько ошибок сообщит Pydantic, если неверны три поля?

- A) Три, все сразу
- B) Одну — первую
- C) Ни одной
- D) Зависит от порядка

<details><summary>Ответ</summary>

**A.** `e.errors()`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как проверить, что пароли совпадают?

- A) `computed_field`
- B) `model_validator(mode="after")`
- C) `field_validator` на одном поле
- D) `Field(eq=...)`

<details><summary>Ответ</summary>

**B.** Правило между полями.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как провалидировать `list[int]` без модели?

- A) `list[int](data)`
- B) Нельзя
- C) `TypeAdapter(list[int])`
- D) `BaseModel(list[int])`

<details><summary>Ответ</summary>

**C.** TypeAdapter для любых типов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что приоритетнее в pydantic-settings: `.env` или переменная окружения?

- A) `.env`
- B) Значение по умолчанию
- C) Ошибка конфликта
- D) Переменная окружения

<details><summary>Ответ</summary>

**D.** Окружение перекрывает `.env`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем `discriminator="kind"`?

- A) Сразу выбрать модель объединения по метке
- B) Переименовать поле
- C) Скрыть поле
- D) Сделать поле обязательным

<details><summary>Ответ</summary>

**A.** Быстрее и ошибки понятнее.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Проверится ли `user.age = "x"` после создания модели по умолчанию?

- A) Будет `AttributeError`
- B) Нет, нужен `validate_assignment=True`
- C) Да, всегда
- D) Да, только для int

<details><summary>Ответ</summary>

**B.** Или `frozen=True`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что делает `model_construct`?

- A) Создаёт копию
- B) Валидирует строже
- C) Создаёт модель без валидации
- D) Строит JSON Schema

<details><summary>Ответ</summary>

**C.** Только для доверенных данных.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Опасно ли `tags: list[str] = []` в модели Pydantic?

- A) Да, список общий
- B) Это ошибка определения
- C) Только для frozen
- D) Нет, значение копируется для каждого экземпляра

<details><summary>Ответ</summary>

**D.** В отличие от аргументов функций.
→ [Экспертная теория](expert.ru.md)

</details>
