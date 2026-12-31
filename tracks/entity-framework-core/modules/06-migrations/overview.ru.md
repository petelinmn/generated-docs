---
title: "Миграции"
lang: ru
track: entity-framework-core
kind: module
doc: overview
slug: 06-migrations
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, migrations, schema, dotnet-ef, bundle]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Миграции

🌐 **Русский** · [English](overview.en.md)

## Коротко

Миграция — это версионированное изменение схемы базы, записанное кодом: метод `Up` применяет его, `Down` откатывает. EF Core сравнивает модель с последним снимком (`ModelSnapshot`) и создаёт миграцию для разницы. Применённые миграции хранятся в таблице `__EFMigrationsHistory`.

## Ключевые идеи

- **`dotnet ef migrations add <Имя>`** создаёт три файла: миграцию, её `Designer` и обновлённый снимок модели.
- **`dotnet ef database update [цель]`** применяет ожидающие миграции или переводит базу к указанной (в том числе назад).
- **История** — таблица `__EFMigrationsHistory`: по одной строке на миграцию.
- **Миграции — код:** в `Up` можно вызвать `migrationBuilder.Sql(...)`, то есть сделать миграцию данных.
- **Скрипт и пакет:** `migrations script` создаёт SQL для ревью, `migrations bundle` — самодостаточный исполняемый файл для развёртывания.
- **`EnsureCreated` и `Migrate` несовместимы:** первый не создаёт историю, после него `Migrate` падает.
- **Дрейф модели:** `HasPendingModelChanges()` и `migrations has-pending-model-changes` показывают, что модель изменена без миграции.

## Минимальный пример

```bash
dotnet ef migrations add Initial
dotnet ef database update
```

```csharp
using BlogContext context = db.CreateContext();
context.Database.Migrate();   // applies everything that is pending
```

## Когда использовать и когда нет

- ✅ Любая база, схема которой развивается вместе с кодом.
- ✅ В командной работе: миграции лежат в репозитории рядом с кодом.
- ❌ `Migrate()` при старте приложения в многоинстансном production: гонки и права — см. [модуль 18](../../overview.ru.md#часть-3-темы-для-опытных).
- ❌ Одноразовые прототипы и тесты: достаточно `EnsureCreated`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | создание, применение, откат, история |
| [2. Продвинутая](advanced.ru.md) | скрипты, пакеты, миграции данных, работа в команде |
| [3. Экспертная](expert.ru.md) | снимок модели, устройство `Migrator`, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/) | `code/Examples/` (с готовыми миграциями) и `code/Solutions/` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/` |

## Связанные материалы

- Дальше: [07 · Загрузка связанных данных](../07-loading-related-data/overview.ru.md)
- Предыдущий модуль: [Связи между сущностями](../05-relationships/overview.ru.md)
- [C# · EF Core](../../../csharp/modules/15-ef-core/overview.ru.md) — краткая версия темы
- [SQL](../../../sql/overview.ru.md) — DDL, который генерируют миграции
- [Миграции в production](../18-migrations-in-production/overview.ru.md): expand/contract, бандлы, скрипты
- [Словарь трека](../../glossary.ru.md)
- [08 · Миграции Alembic (SQLAlchemy)](../../../sqlalchemy/modules/08-alembic/overview.ru.md)
