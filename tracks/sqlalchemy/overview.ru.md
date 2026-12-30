---
title: "SQLAlchemy"
lang: ru
track: sqlalchemy
kind: track
doc: overview
slug: sqlalchemy
tags: [sqlalchemy, python, orm, alembic, database]
versions: "SQLAlchemy 2.1, Alembic 1.20"
default_level: 4
status: draft
updated: 2026-12-30
---

# SQLAlchemy

🌐 **Русский** · [English](overview.en.md)

## Коротко

SQLAlchemy — библиотека [Python](../python/overview.ru.md) для работы с реляционными базами в двух уровнях: Core строит SQL из выражений, ORM отображает таблицы на классы и отслеживает изменения в сессии. Alembic ведёт миграции схемы. По роли это аналог [Entity Framework Core](../entity-framework-core/overview.ru.md).

**Пререквизиты:** Python: модули 01–09; [SQL](../sql/overview.ru.md): выборки, соединения, транзакции.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — база интернет-магазина «Лавка чая»: товары, клиенты, заказы.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Python | 3.12+, uv |
| Библиотеки | SQLAlchemy 2.1, Alembic |
| База | SQLite; PostgreSQL в Docker |
| Тесты | pytest |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Engine и соединения](modules/01-engine-and-connections/overview.ru.md) — `create_engine`, соединения, транзакции, `text()`
- [02 · Запросы Core](modules/02-core-queries/overview.ru.md) — таблицы, `select`, `insert`, `update`, параметры
- [03 · Отображение ORM](modules/03-orm-mapping/overview.ru.md) — `DeclarativeBase`, `Mapped`, `mapped_column`
- [04 · Сессия](modules/04-session/overview.ru.md) — unit of work, identity map, flush и commit
- [05 · Связи](modules/05-relationships/overview.ru.md) — один ко многим, многие ко многим, каскады

### Часть 2. Продвинутые темы

- [06 · Стратегии загрузки](modules/06-loading-strategies/overview.ru.md) — N+1, `selectinload`, `joinedload`
- [07 · Сложные запросы](modules/07-advanced-queries/overview.ru.md) — подзапросы, CTE, оконные функции, upsert
- [08 · Миграции Alembic](modules/08-alembic/overview.ru.md) — ревизии, автогенерация, откат, ветки
- [09 · Асинхронный доступ](modules/09-asyncio/overview.ru.md) — `AsyncSession`, драйверы, ограничения ленивой загрузки
- [10 · Тестирование](modules/10-testing/overview.ru.md) — транзакция на тест, настоящая база в контейнере

### Часть 3. Темы для опытных

- [11 · Наследование и свои типы](modules/11-inheritance-and-custom-types/overview.ru.md) — стратегии наследования, `TypeDecorator`, hybrid
- [12 · Конкурентность](modules/12-concurrency/overview.ru.md) — уровни изоляции, блокировки, версии строк
- [13 · Производительность и пул](modules/13-performance-and-pooling/overview.ru.md) — массовые операции, кэш компиляции, настройки пула

## Связанные треки

- [Python](../python/overview.ru.md)
- [FastAPI](../fastapi/overview.ru.md)
- [SQL](../sql/overview.ru.md)
- [PostgreSQL](../postgresql/overview.ru.md)
- [Entity Framework Core](../entity-framework-core/overview.ru.md)

## Источники

- [SQLAlchemy 2.1 documentation](https://docs.sqlalchemy.org/en/21/)
- [Alembic documentation](https://alembic.sqlalchemy.org/en/latest/)
