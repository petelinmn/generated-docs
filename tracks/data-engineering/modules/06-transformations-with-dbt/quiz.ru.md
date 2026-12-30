---
title: "Квиз: Преобразования в dbt"
lang: ru
track: data-engineering
kind: module
doc: quiz
slug: 06-transformations-with-dbt
part: 2
tags: [data-engineering, dbt, elt, data-testing, lineage]
versions: "Python 3.13; dbt-core 1.12; dbt-duckdb 1.12"
status: draft
updated: 2026-12-30
---

# Квиз: Преобразования в dbt

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое модель dbt?

- A) таблица, созданная вручную
- B) файл с одним `SELECT`
- C) скрипт на Python для загрузки
- D) схема базы

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Откуда dbt знает порядок?

<details><summary>Ответ</summary>

Из `ref`.

</details>

## 3. 🟢 Когда тест падает?

<details><summary>Ответ</summary>

Когда запрос вернул строки.

</details>

## 4. 🟢 Загружает ли dbt данные из API?

<details><summary>Ответ</summary>

Нет.

</details>

## 5. 🟡 Почему витрина получила `SKIP`?

<details><summary>Ответ</summary>

Упал тест на модели, от которой она зависит.

</details>

## 6. 🟡 Что сделает прямое имя таблицы вместо `ref`?

<details><summary>Ответ</summary>

Зависимость потеряется.

</details>

## 7. 🟡 Когда нужна инкрементальная материализация?

<details><summary>Ответ</summary>

Когда полное пересоздание слишком долгое.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: инкремент без `unique_key`, строки обновляются

<details><summary>Ответ</summary>

Появятся дубли.

</details>

## 9. 🔴 Что даёт `state:modified+`?

<details><summary>Ответ</summary>

Запуск изменённых моделей и их потомков.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Как внедрить dbt при сорока скриптах?

<details><summary>Ключевые пункты ответа</summary>

- объявить источники;
- переносить по слоям с сверкой результатов;
- тесты на ключи;
- CI и расписание.

</details>
