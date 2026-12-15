---
title: "Миграции: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 06-migrations
part: 1
tags: [ef-core, migrations, dotnet-ef, history]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Миграции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [моделирование](../02-modeling-basics/basics.ru.md). Код: [Blog.cs](code/Examples/Blog.cs), [Migrations/](code/Examples/Migrations/), [Ex02_Migrate.cs](code/Examples/Ex02_Migrate.cs).

## Инструмент dotnet ef

`dotnet ef` — отдельное глобальное или локальное средство (`dotnet tool install dotnet-ef`). Проекту, из которого оно запускается, нужен пакет `Microsoft.EntityFrameworkCore.Design`, а сам проект должен быть исполняемым (или указан `--startup-project`). Контекст для времени разработки можно описать фабрикой `IDesignTimeDbContextFactory<T>` — как в [Blog.cs](code/Examples/Blog.cs).

## Создание миграции

Модель сначала содержала `Post { Id, Title }`, затем получила `Views`:

```bash
dotnet ef migrations add Initial
dotnet ef migrations add AddViews
```

Миграция `AddViews`, созданная инструментом:

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.AddColumn<int>(name: "Views", table: "Posts", type: "INTEGER", nullable: false, defaultValue: 0);
}

protected override void Down(MigrationBuilder migrationBuilder)
{
    migrationBuilder.DropColumn(name: "Views", table: "Posts");
}
```

Имя файла начинается с метки времени (`20261215105724_AddViews`): по ней миграции упорядочиваются. Рядом лежат `*.Designer.cs` и `BlogContextModelSnapshot.cs` — снимок модели после последней миграции.

## Применение и список

```bash
dotnet ef migrations list
# 20261215105722_Initial (Pending)
# 20261215105724_AddViews (Pending)
# 20261215105727_BackfillViews (Pending)

dotnet ef database update
# Applying migration '20261215105724_AddViews'. ...
```

То же из кода:

```csharp
context.Database.GetPendingMigrations();   // 3 before Migrate, 0 after
context.Database.Migrate();                // applies everything pending
context.Database.GetAppliedMigrations();   // 3
```

Результат запуска: `(3, 0, 3)`.

## История

Таблица `__EFMigrationsHistory` содержит по строке на миграцию (`MigrationId`, `ProductVersion`): `Initial`, `AddViews`, `BackfillViews`. По ней EF Core решает, что уже применено.

## Откат

```bash
dotnet ef database update 20261215105722_Initial
# Reverting migration '20261215105727_BackfillViews'.
# Reverting migration '20261215105724_AddViews'.
```

В коде: `IMigrator.Migrate(target)`; цель `"0"` откатывает всё и удаляет таблицы. После отката к `Initial` в `Posts` остаются столбцы `Id`, `Title`; после повторного `Migrate()` — снова `Id`, `Title`, `Views`.

## Частые ошибки

- ❌ Править применённую миграцию → ✅ создайте новую.
- ❌ Удалять файл миграции руками → ✅ `dotnet ef migrations remove` (для неприменённой).
- ❌ Забывать, что `Down` нужно писать и проверять → ✅ автоматически создаётся только для структурных операций.

> Команды `dotnet ef` выполнены в отдельном исполняемом проекте-заготовке; миграции скопированы в `code/Examples/Migrations`.

## Связанные материалы

- [Обзор](overview.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core](../../../csharp/modules/15-ef-core/basics.ru.md)

## Источники

- [Migrations overview](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [EF Core tools reference (.NET CLI)](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)
