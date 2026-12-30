---
title: "Преобразования в dbt: экспертная теория"
lang: ru
track: data-engineering
kind: module
doc: expert
slug: 06-transformations-with-dbt
part: 2
tags: [data-engineering, dbt, elt, data-testing, lineage]
versions: "Python 3.13; dbt-core 1.12; dbt-duckdb 1.12"
status: draft
updated: 2026-12-30
---

# Преобразования в dbt: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как это работает

dbt разбирает проект, строит манифест, компилирует Jinja в SQL и выполняет по графу в несколько потоков. Артефакты: `manifest.json`, `run_results.json`; скомпилированный SQL лежит в `target/`.

## Макросы и пакеты

Jinja позволяет писать макросы; пакеты (`dbt_utils`) дают готовые тесты и функции.

## Unit-тесты и контракты

Unit-тесты проверяют логику модели на заданных строках; контракт модели фиксирует имена и типы столбцов.

> ⚠️ Проверить: инкрементальные модели, snapshots, unit-тесты и контракты здесь не запускались.

## Подвохи

- `ref` должен быть виден при разборе: условный `ref` требует подсказки `-- depends_on`.
- Изменение схемы инкрементальной модели управляется `on_schema_change`.
- Тест `unique` не проверяет `NULL`.
- Диалект SQL у баз разный.
- `build` пропускает потомков упавшего теста, отдельный `run` — нет.

## Компромиссы

Ещё один инструмент и Jinja против порядка, тестов и ревью.

## Code review

Плохо:

```sql
select o.*, c.city from raw.orders o left join raw.customers c using (customer_id)
```

Замечания: прямые имена; `*`; нет тестов на уникальность после соединения.

Лучше: `ref`/`source`, явные столбцы, тест `unique` на ключе зерна.

## Чек-лист code review

- Все ли ссылки через `ref`/`source`?
- Объявлено ли зерно и проверен ли ключ?
- Нужен ли инкремент?
- Описаны ли столбцы?

## Вопросы с собеседований

**1. Что делает dbt?**

<details><summary>Ответ</summary>

Преобразования в хранилище средствами SQL.

</details>

**2. Зачем `ref`?**

<details><summary>Ответ</summary>

Зависимости и окружения.

</details>

**3. Что такое тест dbt?**

<details><summary>Ответ</summary>

Запрос плохих строк.

</details>

**4. `run` против `build`?**

<details><summary>Ответ</summary>

`build` ещё тестирует и пропускает потомков.

</details>

**5. Материализации?**

<details><summary>Ответ</summary>

view, table, incremental, ephemeral.

</details>

**6. Что такое `is_incremental()`?**

<details><summary>Ответ</summary>

Ветка для повторного запуска существующей таблицы.

</details>

**7. Зачем snapshot?**

<details><summary>Ответ</summary>

История изменений.

</details>

**8. Что такое lineage?**

<details><summary>Ответ</summary>

Граф происхождения.

</details>

**9. Как проверить свежесть?**

<details><summary>Ответ</summary>

`freshness` у источников.

</details>

**10. Где хранить пароль?**

<details><summary>Ответ</summary>

В переменных окружения, не в git.

</details>

**11. Заменяет ли dbt оркестратор?**

<details><summary>Ответ</summary>

Нет.

</details>

## Шпаргалка

- `ref` → тесты → `dbt build` → CI.

## Связанные материалы

- [Качество данных](../10-data-quality/overview.ru.md)

## Источники

- [dbt: Unit tests](https://docs.getdbt.com/docs/build/unit-tests)
- [dbt: Artifacts](https://docs.getdbt.com/reference/artifacts/dbt-artifacts)
