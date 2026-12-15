---
title: "Миграции в production: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 18-migrations-in-production
part: 3
tags: [ef-core, migrations, zero-downtime, expand-contract, bundle, idempotent-script, schema-changes, deployment]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Миграции в production: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы миграций](../06-migrations/basics.ru.md). Код: [Schema.cs](code/Examples/Schema.cs), [Ex01_ExpandContract.cs](code/Examples/Ex01_ExpandContract.cs).

## Что отличает production

В разработке схему обновляют `dotnet ef database update` с машины разработчика. В production этого мало: базу меняет не человек с ноутбуком, а конвейер выката; изменение должно быть проверено заранее; одновременно может работать несколько реплик приложения; ошибку нужно уметь исправить.

## Способы применить миграции

По документации EF Core (страница «Applying migrations»):

| Способ | Когда | Команда или вызов |
|---|---|---|
| Бандл миграций (bundle) | автоматический выкат | `dotnet ef migrations bundle --output artifacts/efbundle`, запуск `efbundle --connection "..."` |
| SQL-скрипт | нужен просмотр, правка или передача DBA | `dotnet ef migrations script --idempotent --output artifacts/migrations.sql` |
| `dotnet ef database update` | разработка | не годится для управления production |
| `Migrate()` при старте приложения | прототипы; в production — осторожно | `context.Database.Migrate()` |

Документация прямо советует не запускать миграции из точки входа каждой реплики и применять их отдельным идентификатором с правами на схему, а не учётной записью самого приложения. Скрипт можно построить между двумя миграциями: `dotnet ef migrations script AddNewTables AddAuditTable`; если `from` новее `to`, получится скрипт отката.

## Скрипт между двумя миграциями

То же самое делает сервис `IMigrator`. Скрипт между миграциями `Create` и `DropName` из примеров (транзакции и записи в `__EFMigrationsHistory` — сгенерированные):

```text
BEGIN TRANSACTION;
ALTER TABLE "Customers" ADD "FullName" TEXT NULL;
UPDATE Customers SET FullName = Name
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20260102000000_AddFullName', '11.0.0');
COMMIT;
BEGIN TRANSACTION;
ALTER TABLE Customers DROP COLUMN Name
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20260103000000_DropName', '11.0.0');
COMMIT;
```

Каждая миграция обёрнута в отдельную транзакцию (пустые строки и комментарии отброшены). Такой скрипт читает человек до выката.

## Какие миграции применены

```csharp
context.Database.GetAppliedMigrations();   // Create, AddFullName
context.Database.GetPendingMigrations();   // DropName
```

Проверено на базе, перенесённой до `AddFullName`: применены `20260101000000_Create` и `20260102000000_AddFullName`, ожидает `20260103000000_DropName`.

## Возможности зависят от провайдера

Идемпотентный скрипт (проверяющий по `__EFMigrationsHistory`, что уже применено) SQLite не поддерживает: вызов `GenerateScript(..., MigrationsSqlGenerationOptions.Idempotent)` даёт `NotSupportedException` с сообщением `Generating idempotent scripts for migrations is not currently supported for SQLite`. Возможности других провайдеров свои, их смотрят в документации провайдера. Поэтому проверка миграций только на SQLite не заменяет проверку на целевом сервере (см. [тестирование](../14-testing/basics.ru.md)).

## Связанные материалы

- [Продвинутый уровень](advanced.ru.md): expand/contract и заполнение пачками.
- [Миграции](../06-migrations/basics.ru.md), [транзакции](../10-transactions/basics.ru.md).
- [Стратегии развёртывания](../../../cicd/modules/11-deployment-strategies/overview.ru.md).

## Источники

- [Applying migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
- [Managing migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/managing)
