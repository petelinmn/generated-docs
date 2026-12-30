---
title: "Entity Framework Core"
lang: ru
track: entity-framework-core
kind: track
doc: overview
slug: entity-framework-core
tags: [entity-framework-core, orm, dotnet, linq]
versions: "EF Core, .NET 11"
default_level: 6
status: draft
updated: 2026-12-28
---

# Entity Framework Core

🌐 **Русский** · [English](overview.en.md)

## Коротко

Entity Framework Core (EF Core) — ORM для .NET: он отображает классы C# на таблицы реляционной базы, переводит запросы LINQ в SQL, отслеживает изменения объектов и сохраняет их транзакционно. Трек идёт от первого `DbContext` до миграций в production, внутреннего устройства и тестирования кода с базой данных.

**Пререквизиты:** [C#](../csharp/overview.ru.md), основы SQL ([PostgreSQL](../postgresql/overview.ru.md) или [SQL Server](../mssql/overview.ru.md)); для веб-примеров — [ASP.NET Core](../aspnet-core/overview.ru.md).

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| SDK | SDK .NET 11 |
| Провайдеры БД | SQLite (in-memory) для примеров и тестов; PostgreSQL и SQL Server в контейнерах |
| Инструмент миграций | `dotnet ef` (пакет `dotnet-ef`) |
| Код модуля | `code/`: решение `Code.slnx` как в треке C# |
| Запустить все тесты модуля | `dotnet test` в папке `code/` |

## Дорожная карта

Уровень детализации модулей по умолчанию — **6** (теория, самопроверка, запускаемые примеры и тесты), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · ORM и DbContext](modules/01-orm-and-dbcontext/overview.ru.md) — что такое ORM, `DbContext` и `DbSet`, провайдер, первый запрос
- [02 · Основы моделирования](modules/02-modeling-basics/overview.ru.md) — сущности, ключи, свойства, соглашения, Fluent API и атрибуты
- [03 · Запросы LINQ](modules/03-querying-with-linq/overview.ru.md) — фильтры, проекции, сортировка, как LINQ превращается в SQL
- [04 · Сохранение данных](modules/04-saving-data/overview.ru.md) — `Add`, `Update`, `Remove`, `SaveChanges`, `ExecuteUpdate` и `ExecuteDelete`
- [05 · Связи](modules/05-relationships/overview.ru.md) — один-к-одному, один-ко-многим, многие-ко-многим, внешние ключи, каскады
- [06 · Миграции](modules/06-migrations/overview.ru.md) — создание и применение, откат, bundle, работа в команде

### Часть 2. Продвинутые темы

- [07 · Загрузка связанных данных](modules/07-loading-related-data/overview.ru.md) — `Include`, явная и ленивая загрузка, split queries, проблема N+1
- [08 · Отслеживание изменений](modules/08-change-tracking/overview.ru.md) — состояния сущностей, снимки, `AsNoTracking`, отключённые сущности
- [09 · Конкурентность](modules/09-concurrency/overview.ru.md) — оптимистичная блокировка, токены конкурентности, разрешение конфликтов
- [10 · Транзакции](modules/10-transactions/overview.ru.md) — явные транзакции, стратегии повторов, уровни изоляции
- [11 · Продвинутое моделирование](modules/11-advanced-modeling/overview.ru.md) — owned-типы, TPH/TPT/TPC, преобразования значений, JSON-колонки, глобальные фильтры
- [12 · Сырой SQL](modules/12-raw-sql/overview.ru.md) — `FromSql`, `SqlQuery`, хранимые процедуры, представления, функции БД
- [13 · Производительность](modules/13-performance/overview.ru.md) — compiled queries, пакетирование, пулинг контекстов, анализ сгенерированного SQL

### Часть 3. Темы для опытных

- [14 · Тестирование кода с EF Core](modules/14-testing/overview.ru.md) — SQLite in-memory, Testcontainers, почему не InMemory-провайдер
- [15 · Внутреннее устройство](modules/15-internals/overview.ru.md) — конвейер запроса, деревья выражений, кэш запросов, `ChangeTracker`
- [16 · Перехватчики и аудит](modules/16-interceptors-and-auditing/overview.ru.md) — interceptors, события, аудит, мягкое удаление, мультиарендность
- [17 · Паттерны и архитектура](modules/17-patterns-and-architecture/overview.ru.md) — нужны ли репозиторий и Unit of Work, агрегаты DDD, CQRS, Dapper рядом
- [18 · Миграции в production](modules/18-migrations-in-production/overview.ru.md) — нулевой простой, expand/contract, большие таблицы

## Код-ревью

[Задачи на код-ревью](code-review/overview.ru.md) — изменения из PR с заложенными проблемами, темы перемешаны.

## Связанные треки

- [SQLAlchemy](../sqlalchemy/overview.ru.md) — то же в Python
- [C#](../csharp/overview.ru.md) — язык и LINQ
- [ASP.NET Core](../aspnet-core/overview.ru.md) — веб-слой, внедрение `DbContext`
- [PostgreSQL](../postgresql/overview.ru.md) — сервер, индексы, планы запросов
- [Microsoft SQL Server](../mssql/overview.ru.md) — сервер и T-SQL
- [SQL](../sql/overview.ru.md) — язык запросов, на который переводится LINQ
- [Тестирование](../testing/overview.ru.md) — общие подходы к тестам
- [03 · Отображение ORM (SQLAlchemy)](../sqlalchemy/modules/03-orm-mapping/overview.ru.md)

## Источники

- [EF Core documentation](https://learn.microsoft.com/en-us/ef/core/)
- [Entity Framework Core source code](https://github.com/dotnet/efcore)
