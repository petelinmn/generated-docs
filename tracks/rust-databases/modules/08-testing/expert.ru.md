---
title: "08 · Тестирование кода с базой: экспертная теория"
lang: ru
track: rust-databases
kind: module
doc: expert
slug: 08-testing
part: 2
tags: [rust, sqlx, testing, integration-tests, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Тестирование кода с базой: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Как работает `#[sqlx::test]`

Макрос хранит список тестовых баз в служебной таблице схемы `_sqlx_test` основной базы. Имя базы выводится из пути теста. Общий пул ограничивает число соединений всех тестов программы, чтобы не исчерпать `max_connections`.

| Параметр | Значение |
|---|---|
| `migrations = "db/migrations"` | другая папка |
| `migrator = "crate::MIGRATOR"` | готовый набор миграций |
| `migrations = false` | без миграций |
| `fixtures("users", "posts")` | несколько наборов по порядку |
| аргумент `PgPoolOptions, PgConnectOptions` | свой пул |

## Скорость

- Создание базы копирует шаблон. На машине для тестов отключают надёжность: `fsync=off`, `synchronous_commit=off`, данные в `tmpfs`. **Только для одноразовой базы.**
- Много миграций накатываются на каждую базу. Их сворачивают в одну или готовят базу-шаблон: `CREATE DATABASE t TEMPLATE prepared`.
- `cargo nextest` запускает процессы отдельно, и общий предел соединений перестаёт быть общим: увеличьте `max_connections`.

## CI

```yaml
services:
  postgres:
    image: postgres:17-alpine
    env: { POSTGRES_PASSWORD: postgres }
    ports: ["5432:5432"]
    options: --health-cmd "pg_isready" --health-interval 2s
env:
  DATABASE_URL: postgres://postgres:postgres@127.0.0.1:5432/postgres
```

Другой путь — `testcontainers`: программа сама запускает контейнер, разработчику ничего не нужно настраивать.

## Подвохи

- Вставка строк с явными `id` не двигает последовательность: следующий `INSERT` без `id` столкнётся с занятым номером. Нужен `setval`.
- Одинаковое время: `now()` в одной транзакции не меняется, порядок по нему в тесте с откатом не определён.
- Порядок строк без `ORDER BY` на трёх строках кажется постоянным и меняется на большой таблице.
- На десяти строках планировщик не использует индекс: скорость такими тестами не проверяют.
- Другая сортировка (locale) в образе Alpine меняет порядок строк с кириллицей.

## Вопросы с собеседований

<details>
<summary>Почему не SQLite в тестах?</summary>


Другие типы, блокировки, синтаксис и ограничения: тест проверит не то.


</details>

<details>
<summary>Как изолировать тесты с базой?</summary>


Своя база или схема, откат транзакции, уникальные данные.


</details>

<details>
<summary>Когда откат не подходит?</summary>


Код сам фиксирует транзакции или использует несколько соединений.


</details>

<details>
<summary>Как проверить гонку?</summary>


Много одновременных вызовов и проверка итога; ограничение в базе как страховка.


</details>

<details>
<summary>Зачем проверять ограничения базы?</summary>


Они защищают данные от любого кода, и их легко потерять в миграции.


</details>

<details>
<summary>Фикстура или построитель?</summary>


Справочники — фикстурой, данные теста — построителем.


</details>

<details>
<summary>Что проверить в миграции?</summary>


Применение к пустой базе и к базе с данными предыдущей версии.


</details>

<details>
<summary>Как ускорить тысячу тестов?</summary>


База-шаблон, откаты, отключённый `fsync`, меньше миграций.


</details>

<details>
<summary>Остаётся ли база после упавшего теста `#[sqlx::test]`?</summary>


Да, её можно изучить; удаляется при следующем запуске.


</details>

<details>
<summary>Какая доля тестов должна ходить в базу?</summary>


Все запросы и транзакции; правила — нет.


</details>

## Чек-лист code review

- Новый запрос проверен на настоящей базе.
- Тесты не зависят от порядка и друг от друга.
- В тесте видны важные данные.
- Одновременность проверена там, где она возможна.
- Версия СУБД в CI та же, что в работе.

## Связанные материалы

- [Репозитории и слои](../07-repositories/overview.ru.md)
- [Миграции](../04-migrations/overview.ru.md)
- [Тестирование (Rust)](../../../rust/modules/07-testing/overview.ru.md)
- [Тестирование сервиса](../../../rust-web/modules/09-testing/overview.ru.md)

## Источники

- [sqlx::testing](https://docs.rs/sqlx/0.9.1/sqlx/testing/index.html)
- [PostgreSQL: template databases](https://www.postgresql.org/docs/17/manage-ag-templatedbs.html)
- [testcontainers-rs](https://rust.testcontainers.org/)
