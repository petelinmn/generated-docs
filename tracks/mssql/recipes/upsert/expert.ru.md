---
title: "Upsert: масштаб и альтернативы"
lang: ru
track: mssql
kind: recipe
doc: expert
slug: upsert
part: 2
tags: [mssql,upsert,merge,race-condition,updlock]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Upsert: масштаб и альтернативы

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Варианты

| Подход | Плюсы | Минусы |
|---|---|---|
| `UPDATE` + `INSERT` с блокировками | понятно и предсказуемо | две инструкции |
| `MERGE WITH (HOLDLOCK)` | одна инструкция, пакеты | сложнее, много особенностей |
| вставить и поймать 2627 | просто при редких конфликтах | исключения как поток управления |
| добавлять строки-события и суммировать | нет конкуренции за строку | нужна агрегация |

## Горячая строка

Все вызовы по одному ключу выстраиваются в очередь. Помогают пакетирование, разбиение счётчика на несколько строк или хранение событий.

## Подвохи

- `HOLDLOCK` без индекса по ключу блокирует гораздо больше.
- Триггеры при `MERGE` срабатывают для каждого выполненного действия.
- `WHEN NOT MATCHED BY SOURCE` без фильтра затронет всю целевую таблицу.

## Вопросы с собеседований

**1. Почему `IF EXISTS` + `INSERT` ошибочен?**

<details><summary>Ответ</summary>

Между проверкой и вставкой вклинивается другой.

</details>

**2. Зачем `SERIALIZABLE` при отсутствии строки?**

<details><summary>Ответ</summary>

Чтобы заблокировать диапазон.

</details>

**3. Атомарен ли `MERGE` против гонок?**

<details><summary>Ответ</summary>

Без `HOLDLOCK` — нет.

</details>

**4. Что даёт `$action`?**

<details><summary>Ответ</summary>

Выполненное действие.

</details>

**5. Что с дублями в источнике?**

<details><summary>Ответ</summary>

Ошибка; агрегировать заранее.

</details>

**6. Что такое горячая строка?**

<details><summary>Ответ</summary>

Ключ, за который все конкурируют.

</details>

**7. Нужен ли уникальный индекс?**

<details><summary>Ответ</summary>

Да.

</details>

**8. Как обработать deadlock?**

<details><summary>Ответ</summary>

Повторить.

</details>

**9. Подвох: `NOT MATCHED BY SOURCE`?**

<details><summary>Ответ</summary>

Касается всех строк цели без соответствия.

</details>

**10. Есть ли `ON CONFLICT`?**

<details><summary>Ответ</summary>

Нет, это синтаксис PostgreSQL.

</details>

## Шпаргалка

- `UPDLOCK, SERIALIZABLE`.
- `MERGE` только с `HOLDLOCK`.
- Уникальный ключ.

## Источники

- [MERGE](https://learn.microsoft.com/sql/t-sql/statements/merge-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [Индексы](../../modules/05-indexes/overview.ru.md)
