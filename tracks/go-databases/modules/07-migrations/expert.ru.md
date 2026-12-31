---
title: "07 · Миграции: экспертная теория"
lang: ru
track: go-databases
kind: module
doc: expert
slug: 07-migrations
part: 2
tags: [go, postgresql, migrations, zero-downtime, schema]
versions: "Go 1.27, goose 3.30, golang-migrate 4.20, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Миграции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Что опасно в PostgreSQL

| Изменение | Опасность | Замена |
|---|---|---|
| `ADD COLUMN` с постоянным `DEFAULT` | нет, данные не переписываются | — |
| `ADD COLUMN` с `random()` и подобным | переписывает таблицу | столбец, затем порции |
| `ALTER COLUMN TYPE` | обычно переписывает | новый столбец |
| `varchar(50)` → `varchar(100)`, → `text` | нет | — |
| `CREATE INDEX` | запрещает запись | `CONCURRENTLY` |
| `ADD FOREIGN KEY` | проверка под замком двух таблиц | `NOT VALID`, затем `VALIDATE` |
| `ADD UNIQUE` | строит индекс под замком | индекс `CONCURRENTLY`, затем `USING INDEX` |
| `DROP COLUMN` | ломает старую программу | сначала убрать из кода |

## Миграции на Go

Когда SQL мало (например, пересчитать значение библиотекой), goose выполняет функцию: `goose.NewGoMigration(3, &goose.GoFunc{RunTx: up}, nil)`, её передают в `goose.WithGoMigrations`. Не используйте в ней типы программы: они изменятся, а миграция должна работать и через год. То же относится к чтению таблиц через [sqlc](../05-sqlc/basics.ru.md).

## Две ветки

Номера по времени не сталкиваются, но порядок слияния может быть другим: файл с меньшим номером появится после большего. goose откажется его применять; `goose.WithAllowOutofOrder(true)` разрешает. Перед выпуском можно выполнить `goose fix`: номера станут последовательными.

## Права

Две учётные записи: владелец схемы — для миграций, обычная — для программы, только `SELECT, INSERT, UPDATE, DELETE`. Новым таблицам права даёт `ALTER DEFAULT PRIVILEGES`.

## Подвохи

- PgBouncer в режиме транзакций ломает замок сеанса: миграции подключаются к базе напрямую.
- Функции с `$$` и точками с запятой внутри goose окружают `-- +goose StatementBegin` и `-- +goose StatementEnd`.
- pgx кэширует планы: после смены типа столбца старое соединение может получить `cached plan must not change result type`. Библиотека очищает кэш, но запрос в открытой транзакции уже потерян.
- `down`, который никто не запускал, скорее всего не работает: проверяйте цепочку `up → down → up` в CI.
- Откат программы не откатывает схему: поэтому схема должна подходить и предыдущей версии.

## Вопросы с собеседований

<details>
<summary>Почему нельзя менять применённую миграцию?</summary>


Мигратор её не повторит, и базы разойдутся.


</details>

<details>
<summary>Как переименовать столбец без остановки?</summary>


Новый столбец, запись в оба, перенос, переключение чтения, удаление старого.


</details>

<details>
<summary>Почему быстрая `ALTER TABLE` останавливает сервис?</summary>


Ждёт замок за долгой транзакцией, а новые запросы ждут её.


</details>

<details>
<summary>Как добавить `NOT NULL` в большую таблицу?</summary>


`CHECK … NOT VALID`, `VALIDATE`, `SET NOT NULL`.


</details>

<details>
<summary>Где запускать миграции?</summary>


Отдельным шагом выкладки или при старте с замком.


</details>

<details>
<summary>Что значит «dirty»?</summary>


Файл начат и не завершён; состояние проверяет человек.


</details>

<details>
<summary>Нужны ли миграции `down`?</summary>


Для разработки; в работе чаще исправляют вперёд.


</details>

<details>
<summary>Зачем вкладывать файлы в программу?</summary>


Один артефакт: код и схема одной версии.


</details>

<details>
<summary>Чем плох `AutoMigrate`?</summary>


Не удаляет, не переименовывает, не показывает план и не хранит историю.


</details>

<details>
<summary>Как проверить миграцию до выпуска?</summary>


На копии базы похожего размера, с измерением времени и замков.


</details>

## Чек-лист code review

- Старая версия программы переживёт изменение.
- Есть `lock_timeout`, индексы создаются `CONCURRENTLY`.
- Перенос данных идёт порциями.
- Старые файлы не изменены.
- Удаление отделено от кода минимум одним выпуском.

## Связанные материалы

- [Транзакции](../04-transactions/overview.ru.md)
- [sqlc](../05-sqlc/overview.ru.md)
- [Alembic](../../../sqlalchemy/modules/08-alembic/overview.ru.md)
- [Миграции в Rust](../../../rust-databases/modules/04-migrations/overview.ru.md)

## Источники

- [PostgreSQL: explicit locking](https://www.postgresql.org/docs/17/explicit-locking.html)
- [goose: provider](https://pressly.github.io/goose/documentation/provider/)
- [golang-migrate: FAQ](https://github.com/golang-migrate/migrate/blob/master/FAQ.md)
