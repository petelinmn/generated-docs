---
title: "Миграции в production: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 18-migrations-in-production
part: 3
tags: [ef-core, migrations, zero-downtime, expand-contract, bundle, idempotent-script, schema-changes, deployment]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Миграции в production: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Код: [Ex01_ExpandContract.cs](code/Examples/Ex01_ExpandContract.cs), [Ex02_BatchesAndLinter.cs](code/Examples/Ex02_BatchesAndLinter.cs).

## Почему нельзя просто переименовать

При выкате некоторое время работают две версии приложения: старая и новая. Если миграция переименовала столбец, одна из них сломается. Кроме того, переименование свойства даёт в EF Core пару `DropColumn` + `AddColumn`, и при применении «как есть» данные столбца пропадут (так сказано на странице «Managing migrations»; исправление — `RenameColumn` или схема ниже).

## Expand/contract на трёх релизах

Переименование `Name` в `FullName` делится на шаги, каждый совместим с предыдущей версией кода:

1. **Expand (миграция).** Добавить `FullName` как `NULL` и скопировать данные: `AddColumn(nullable: true)` + `Sql("UPDATE Customers SET FullName = Name")`. Старый релиз ничего не замечает.
2. **Мост (релиз приложения).** Новый код пишет в оба столбца (`Name` и `FullName`).
3. **Дозаполнение.** Строки, которые старый релиз записал уже после миграции, дополняются: `ExecuteUpdate(s => s.SetProperty(c => c.FullName, c => c.Name))` для `FullName IS NULL`.
4. **Переключение (релиз приложения).** Код читает и пишет только `FullName`.
5. **Contract (миграция).** Удалить `Name`, когда старой версии уже нет ни в одной реплике.

Проверено на трёх контекстах одной базы:

```text
после expand:         Id | Name | FullName
старый релиз видит:   Ada | Linus | Grace   (Name)
новый релиз видит:    Ada | Linus | Grace   (FullName, после дозаполнения)
после contract:       Id | FullName
```

Если выполнить contract слишком рано, старый релиз падает: `SQLite Error 1: 'no such column: c.Name'.`

## Заполнение больших таблиц пачками

Один `UPDATE` на миллионы строк держит блокировки и раздувает журнал. Заполнение делят на диапазоны идентификаторов и выполняют отдельным шагом:

```csharp
for (int from = 0; from < maxId; from += batchSize)
{
    int low = from, high = from + batchSize;
    context.Customers.Where(c => c.Id > low && c.Id <= high && c.FullName == null)
        .ExecuteUpdate(s => s.SetProperty(c => c.FullName, c => c.Name));
}
```

Проверено: `1000` строк с пачкой `300` — `4` пачки, `0` строк с пустым `FullName`. Условие `FullName == null` делает шаг идемпотентным: прерванное заполнение можно запустить заново. Пачками заполняют вне миграции (отдельным заданием): долгая миграция держит блокировку миграций и транзакцию.

## Автоматическая проверка миграций

Миграция — это список операций (`migration.UpOperations`), его можно проверить в CI до выката:

```csharp
foreach (MigrationOperation operation in migration.UpOperations)
{
    switch (operation)
    {
        case DropTableOperation drop: warnings.Add($"DropTable {drop.Name}: data is lost"); break;
        case DropColumnOperation drop: warnings.Add($"DropColumn {drop.Table}.{drop.Name}: ..."); break;
        case SqlOperation sql when sql.Sql.Contains("DROP ", StringComparison.OrdinalIgnoreCase): ... break;
    }
}
```

Проверено: `Create` и `AddFullName` замечаний не дают, `DropName` — одно: `Sql: contains DROP, review by hand: ALTER TABLE Customers DROP COLUMN Name`. Сырой SQL надо сканировать отдельно: проверка только по типам операций его не увидит. Для проверки «модель не разошлась с миграциями» документация предлагает `dotnet ef migrations has-pending-model-changes`.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [Сырой SQL](../12-raw-sql/advanced.ru.md), [производительность](../13-performance/advanced.ru.md).
- [Стратегии развёртывания](../../../cicd/modules/11-deployment-strategies/overview.ru.md).

## Источники

- [Managing migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/managing)
- [Applying migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
- [ExecuteUpdate and ExecuteDelete](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)
