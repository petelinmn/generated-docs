---
title: "06 · SeaORM: экспертная теория"
lang: ru
track: rust-databases
kind: module
doc: expert
slug: 06-sea-orm
part: 2
tags: [rust, sea-orm, orm, active-record, postgresql]
versions: "Rust 1.101, SeaORM 2.0, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 06 · SeaORM: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Состояния поля

| `ActiveValue` | В `INSERT` | В `UPDATE` |
|---|---|---|
| `Set(v)` | записывается | записывается |
| `Unchanged(v)` | записывается | не записывается; ключ идёт в условие |
| `NotSet` | значение по умолчанию базы | не трогается |

## Инструменты

- `sea-orm-cli generate entity` создаёт сущности по базе. Сгенерированные файлы не правят: своё поведение пишут рядом.
- `sea-orm-migration` описывает миграции кодом Rust. Можно оставить и [миграции sqlx](../04-migrations/overview.ru.md): ORM безразлично, кто создал таблицы.

> ⚠️ Проверить: `sea-orm-cli` и `sea-orm-migration` описаны по документации и в этом модуле не запускались.

## Хуки

`ActiveModelBehavior` содержит `before_save`, `after_save`, `before_delete`, `after_delete`. Они срабатывают только при операциях над `ActiveModel`. Массовые `update_many`, `delete_many` и `insert_many` их обходят, поэтому правило, важное для данных, надёжнее выразить ограничением базы.

## Проверка без базы

Функция `mock` даёт `MockDatabase`: он возвращает заготовленные строки и записывает SQL. Такой тест проверяет логику вокруг запросов, но не сами запросы; для них нужна настоящая база.

## Подвохи

- `save` вставляет, если первичный ключ `NotSet`, и обновляет, если он задан. Для ключей, которые создаёт приложение (UUID), это неверно: вызывайте `insert` явно.
- `find()` выбирает все колонки, включая тяжёлые `text` и `jsonb`.
- `count` и страницы через `paginate` выполняют отдельный `COUNT(*)`.
- Версия sqlx внутри SeaORM может отличаться от версии в вашем `Cargo.toml`: тогда типы пулов несовместимы.
- Обновление перезаписывает поля `Set` без проверки, что строка не изменилась. Нужна колонка версии или блокировка.

## Вопросы с собеседований

<details>
<summary>Чем `Model` отличается от `ActiveModel`?</summary>


Первая — прочитанная строка, вторая — набор изменений с состоянием каждого поля.


</details>

<details>
<summary>Что означает `NotSet`?</summary>


Поле не участвует в запросе.


</details>

<details>
<summary>Что произойдёт, если забыть обязательное поле?</summary>


Код соберётся, а вставку отвергнет база.


</details>

<details>
<summary>Как загрузить связи без N+1?</summary>


`load_many` или `find_with_related`.


</details>

<details>
<summary>Отслеживает ли SeaORM изменения объектов?</summary>


Нет, сессии нет: изменения отправляют явно.


</details>

<details>
<summary>Когда не срабатывают хуки?</summary>


При массовых операциях.


</details>

<details>
<summary>Что делает `save` с заданным ключом?</summary>


`UPDATE`.


</details>

<details>
<summary>Что проверяет `MockDatabase`?</summary>


Логику вокруг запросов, но не правильность SQL.


</details>

<details>
<summary>На чём построена SeaORM?</summary>


На sqlx (драйверы и пул) и SeaQuery (построитель SQL).


</details>

<details>
<summary>Как выполнить сложный запрос?</summary>


`Statement` с `FromQueryResult` или sqlx напрямую.


</details>

## Чек-лист code review

- Нет `find_related` в цикле.
- Вставка проверена тестом.
- Правила данных закреплены в базе, а не только в хуках.
- Для UUID-ключей вызывается `insert`.
- Списки выбирают только нужные колонки.

## Связанные материалы

- [Diesel](../05-diesel/overview.ru.md)
- [sqlx: запросы и пул](../01-sqlx-basics/overview.ru.md)
- [GORM (Go)](../../../go-databases/modules/06-gorm/overview.ru.md)
- [Сессия (SQLAlchemy)](../../../sqlalchemy/modules/04-session/overview.ru.md)

## Источники

- [ActiveModelBehavior](https://docs.rs/sea-orm/2/sea_orm/entity/trait.ActiveModelBehavior.html)
- [sea-orm-cli](https://www.sea-ql.org/SeaORM/docs/generate-entity/sea-orm-cli/)
- [Mock interface](https://www.sea-ql.org/SeaORM/docs/write-test/mock/)
