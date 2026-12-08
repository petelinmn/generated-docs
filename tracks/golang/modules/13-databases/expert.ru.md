---
title: "13 · Базы данных: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 13-databases
part: 2
tags: [golang, database, sql, transaction, connection-pool, sql-injection]
versions: "Go 1.27; database/sql; modernc.org/sqlite 1.64.0"
status: draft
updated: 2026-12-08
---

# 13 · Базы данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Настройки пула

| Метод | Значение по умолчанию | Смысл |
|---|---|---|
| `SetMaxOpenConns` | 0 — без ограничения | всего соединений |
| `SetMaxIdleConns` | 2 | сколько держать простаивающими |
| `SetConnMaxLifetime` | 0 — не ограничено | пересоздавать по возрасту |
| `SetConnMaxIdleTime` | 0 — не ограничено | закрывать долго простаивающие |

Без ограничения сервис под нагрузкой может исчерпать лимит соединений базы; ограничение, делённое на число экземпляров, должно укладываться в него. Следите за `db.Stats()`: `WaitCount` и `WaitDuration` показывают нехватку соединений.

## Устройство и подвохи

- Драйвер реализует интерфейсы `database/sql/driver`; пакет `sql` управляет пулом и преобразованием типов (в Go 1.27 есть `sql.ConvertAssign` для драйверов).
- `QueryRow` откладывает ошибку до `Scan`.
- `Query` для команды без результата оставляет `rows`, которые надо закрыть: используйте `Exec`.
- Повторное использование транзакции после `Commit` даёт `sql.ErrTxDone`.
- `LastInsertId` поддерживают не все базы: в PostgreSQL используют `INSERT … RETURNING`.
- Уровень изоляции задаётся в `sql.TxOptions`; поддержка зависит от драйвера.
- Запросы в цикле по строкам другого запроса — проблема N+1 и лишние соединения.

> ⚠️ Проверить: 

## Миграции и тесты

Схему меняют версионированными миграциями (`golang-migrate`, `goose`, `atlas`), а не `CREATE TABLE` при старте. Тесты репозитория лучше гонять на той же СУБД, что в production: диалект SQLite отличается. Для юнит-тестов бизнес-кода объявите маленький интерфейс репозитория на стороне потребителя.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что такое `*sql.DB`?</summary>

Пул соединений, безопасный для горутин.

→ [основы](basics.ru.md#подключение-и-запросы)

</details>

<details><summary>2. Как узнать, что строки нет?</summary>

`errors.Is(err, sql.ErrNoRows)`.

→ [основы](basics.ru.md#подключение-и-запросы)

</details>

<details><summary>3. Чем читать `NULL`?</summary>

`sql.Null[T]`, указателем или `COALESCE`.

→ [основы](basics.ru.md#null)

</details>

<details><summary>4. Как избежать инъекции?</summary>

Параметры вместо склейки.

→ [основы](basics.ru.md#sql-инъекции)

</details>

<details><summary>5. Зачем `defer tx.Rollback()`?</summary>

Откат на любом пути выхода.

→ [продвинутая](advanced.ru.md#транзакции)

</details>

<details><summary>6. Что держит соединение?</summary>

Незакрытые `rows`, транзакция, `Conn`.

→ [продвинутая](advanced.ru.md#исчерпание-пула)

</details>

<details><summary>7. Почему `db` внутри транзакции опасен?</summary>

Нужно второе соединение, возможен тупик.

→ [продвинутая](advanced.ru.md#исчерпание-пула)

</details>

<details><summary>8. Где гарантировать одно соединение?</summary>

`db.Conn` или `tx`.

→ [продвинутая](advanced.ru.md#своя-база-на-каждое-соединение)

</details>

<details><summary>9. Сколько простаивающих соединений по умолчанию?</summary>

Два.

→ [эксперт](expert.ru.md#настройки-пула)

</details>

<details><summary>10. Где ошибка `QueryRow`?</summary>

В `Scan`.

→ [эксперт](expert.ru.md#устройство-и-подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [10 · Синхронизация и context](../../modules/10-synchronization-and-context/overview.ru.md)
- [12 · HTTP-сервисы](../../modules/12-http-services/overview.ru.md)
- [Транзакции в PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md)
- [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)
- [Шаблоны доступа к данным](../../../software-design/modules/09-data-access-patterns/overview.ru.md)

## Источники

- [database/sql](https://pkg.go.dev/database/sql)
- [Accessing a relational database](https://go.dev/doc/tutorial/database-access)
- [Managing connections](https://go.dev/doc/database/manage-connections)
- [Executing transactions](https://go.dev/doc/database/execute-transactions)
- [Avoiding SQL injection](https://go.dev/doc/database/sql-injection)
- [modernc.org/sqlite](https://pkg.go.dev/modernc.org/sqlite)
