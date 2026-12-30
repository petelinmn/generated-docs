---
title: "Go: базы данных"
lang: ru
track: go-databases
kind: track
doc: overview
slug: go-databases
tags: [golang, database-sql, pgx, sqlc, gorm, migrations]
versions: "Go 1.27, pgx 5.14, sqlc 1.32, GORM 1.31"
default_level: 4
status: draft
updated: 2026-12-30
---

# Go: базы данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

В [Go](../golang/overview.ru.md) доступ к реляционной базе строят тремя способами: писать SQL и читать строки (`database/sql`, pgx), генерировать типизированный код из SQL (sqlc) или пользоваться ORM (GORM). Трек сравнивает их на одной задаче и разбирает пул, транзакции и миграции. Первое знакомство — в [модуле 13 трека Go](../golang/modules/13-databases/overview.ru.md).

**Пререквизиты:** Go: модули 01–07 и 10; [SQL](../sql/overview.ru.md).

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — база интернет-магазина «Лавка чая».

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| SDK | Go 1.27 |
| Библиотеки | pgx 5.14, sqlc 1.32, GORM 1.31, goose |
| База | PostgreSQL в Docker |
| Тесты | `testing`, testcontainers-go |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · database/sql](modules/01-database-sql/overview.ru.md) — драйверы, запросы, `Scan`, `NULL`, закрытие строк
- [02 · pgx](modules/02-pgx/overview.ru.md) — нативный интерфейс PostgreSQL, типы, `CollectRows`
- [03 · Пул и context](modules/03-pool-and-context/overview.ru.md) — размер пула, время жизни соединений, таймауты
- [04 · Транзакции](modules/04-transactions/overview.ru.md) — границы, изоляция, повтор при конфликте

### Часть 2. Продвинутые темы

- [05 · sqlc](modules/05-sqlc/overview.ru.md) — код из SQL-запросов и схемы
- [06 · GORM](modules/06-gorm/overview.ru.md) — модели, связи, хуки, скрытые запросы
- [07 · Миграции](modules/07-migrations/overview.ru.md) — goose и golang-migrate, изменения без простоя
- [08 · Тестирование](modules/08-testing/overview.ru.md) — настоящая база в контейнере, изоляция тестов

### Часть 3. Темы для опытных

- [09 · Массовые операции и производительность](modules/09-bulk-and-performance/overview.ru.md) — `COPY`, batch, планы запросов, N+1
- [10 · Слой доступа к данным](modules/10-design/overview.ru.md) — репозиторий, интерфейсы, транзакции через слои
- [11 · Redis и кэширование](modules/11-redis-and-caching/overview.ru.md) — клиент go-redis, cache-aside, давка

## Связанные треки

- [Go](../golang/overview.ru.md)
- [Go: веб-сервисы](../go-web/overview.ru.md)
- [SQL](../sql/overview.ru.md)
- [PostgreSQL](../postgresql/overview.ru.md)
- [Redis](../redis/overview.ru.md)

## Источники

- [database/sql](https://pkg.go.dev/database/sql)
- [pgx](https://pkg.go.dev/github.com/jackc/pgx/v5)
- [sqlc documentation](https://docs.sqlc.dev/en/latest/)
- [GORM guides](https://gorm.io/docs/)
