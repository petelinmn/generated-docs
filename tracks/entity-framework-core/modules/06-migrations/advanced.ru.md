---
title: "Миграции: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 06-migrations
part: 1
tags: [ef-core, migrations, script, bundle, data-migration]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Миграции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Код: [Ex03_Scripts.cs](code/Examples/Ex03_Scripts.cs), [Ex02_Migrate.cs](code/Examples/Ex02_Migrate.cs).

## SQL-скрипты

```bash
dotnet ef migrations script
```

Скрипт для SQLite (фрагмент):

```sql
CREATE TABLE "Posts" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Posts" PRIMARY KEY AUTOINCREMENT,
    "Title" TEXT NOT NULL
);
...
ALTER TABLE "Posts" ADD "Views" INTEGER NOT NULL DEFAULT 0;
```

Каждая миграция обёрнута в транзакцию и добавляет строку в `__EFMigrationsHistory`. Из кода — `IMigrator.GenerateScript()`. Скрипт отдают администратору базы на ревью. Диапазон: `migrations script <from> <to>`.

**Идемпотентный** скрипт (`--idempotent`) проверяет историю перед каждым шагом и безопасен для повторного запуска, но **SQLite его не поддерживает**: `NotSupportedException` (проверено, и командой, и через `GenerateScript(Idempotent)`). На SQL Server и PostgreSQL он доступен.

## Пакеты (bundles)

```bash
dotnet ef migrations bundle --force
# Building bundle... Done. Migrations Bundle: ...\efbundle.exe
```

Пакет — самодостаточный исполняемый файл: применяет миграции, не требуя SDK и исходников. Строка подключения передаётся аргументом `--connection`. Удобен для конвейеров доставки.

## Миграции данных

Миграция — это код, поэтому в `Up` можно выполнить SQL:

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.Sql("UPDATE \"Posts\" SET \"Views\" = length(\"Title\")");
}
```

В примере строки `hello` и `hi`, добавленные до миграции, получили `Views` 5 и 2 (проверено). `Down` оставлен пустым: данные не восстановить — явно напишите это в комментарии.

## Работа в команде

- Миграции лежат в репозитории, снимок модели — тоже; конфликты слияния снимка решаются пересозданием миграции: `migrations remove`, слияние, `migrations add`.
- Не меняйте применённые миграции: у коллег и в production они уже в истории.
- Проверка в CI: `dotnet ef migrations has-pending-model-changes` падает, если модель изменена без миграции. Из кода — `Database.HasPendingModelChanges()`.
- Одна последовательность миграций на один контекст; несколько контекстов — `--context`.

## EnsureCreated против Migrate

`EnsureCreated()` создаёт схему из модели и **не пишет историю**: `(historyExists: false, postsExists: true)`. Дальнейший `Migrate()` падает с `SqliteException`, потому что таблицы уже есть. Выбирайте один способ на всю жизнь базы.

## Частые ошибки

- ❌ `Migrate()` в тестах и `EnsureCreated()` в production → ✅ наоборот или одинаково.
- ❌ Применять `migrations bundle` без проверки скрипта на копии → ✅ сначала прогон на стенде.
- ❌ Большие миграции данных в одной транзакции на огромной таблице → ✅ [модуль 18](../../overview.ru.md#часть-3-темы-для-опытных).

## Связанные материалы

- [Обзор](overview.ru.md), [базовая](basics.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, продвинутая теория](../../../csharp/modules/15-ef-core/advanced.ru.md)

## Источники

- [Applying Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
- [Managing Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/managing)
- [Custom Migrations Operations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/operations)
