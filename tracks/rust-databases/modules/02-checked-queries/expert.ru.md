---
title: "02 · Проверка запросов при компиляции: экспертная теория"
lang: ru
track: rust-databases
kind: module
doc: expert
slug: 02-checked-queries
part: 1
tags: [rust, sqlx, postgresql, compile-time-checks, macros]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 02 · Проверка запросов при компиляции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Что проверяется

| Проверяется при сборке | Не проверяется |
|---|---|
| синтаксис запроса | ограничения данных: уникальность, внешние ключи |
| имена таблиц и столбцов | права пользователя, под которым работает приложение |
| типы параметров и столбцов | совпадение схемы на боевом сервере |
| число параметров | планы и скорость |

## Семейство макросов

`query!`, `query_as!`, `query_scalar!`; варианты с `_unchecked` пропускают проверку типов; `query_file!` и `query_file_as!` берут текст из файла; `migrate!` встраивает миграции.

## Подвохи

- Макрос перевычисляется, когда меняется исходный файл; после изменения схемы может понадобиться пересборка.
- `.env` в корне проекта читается макросами; в нём не должно быть боевых паролей в репозитории.
- Анонимный тип строки `query!` нельзя назвать: чтобы вернуть из функции, берут `query_as!`.
- `SELECT *` делает структуру зависимой от порядка миграций и базы сборки.
- Свои перечисления PostgreSQL требуют `#[derive(sqlx::Type)]` и указания типа в псевдониме.

## Вопросы с собеседований

<details>
<summary>Когда проверяется `query!`?</summary>


При компиляции.


</details>

<details>
<summary>Нужна ли база на боевой сборке?</summary>


Нет, если есть `.sqlx`.


</details>

<details>
<summary>Выполняет ли макрос запрос?</summary>


Нет, только описывает.


</details>

<details>
<summary>Что значит `"x!"`?</summary>


Столбец не `NULL`.


</details>

<details>
<summary>Что значит `"x?"`?</summary>


Столбец может быть `NULL`.


</details>

<details>
<summary>Почему `count(*)` — `Option`?</summary>


База не сообщает, что выражение не `NULL`.


</details>

<details>
<summary>Можно ли собрать текст запроса из строк?</summary>


Нет.


</details>

<details>
<summary>Как вернуть строку из функции?</summary>


Через `query_as!` в свою структуру.


</details>

<details>
<summary>Что не ловит проверка?</summary>


Нарушения ограничений и права.


</details>

<details>
<summary>Как заметить устаревшие офлайн-данные?</summary>


`cargo sqlx prepare --check`.


</details>

## Чек-лист code review

- Суффиксы `!` обоснованы.
- `.sqlx` обновлён вместе с запросами.
- Нет `_unchecked` без причины.
- Пароли не в репозитории.
- Схема сборки совпадает с миграциями.

## Связанные материалы

- [sqlx: запросы и пул](../01-sqlx-basics/overview.ru.md)
- [Транзакции](../03-transactions/overview.ru.md)
- [sqlc (Go)](../../../go-databases/modules/05-sqlc/overview.ru.md)
- [Макросы (Rust)](../../../rust/modules/17-macros/overview.ru.md)

## Источники

- [sqlx macros](https://docs.rs/sqlx/0.9/sqlx/index.html#macros)
- [query! and nullability](https://docs.rs/sqlx/0.9/sqlx/macro.query.html#nullability-output-columns)
