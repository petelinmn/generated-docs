---
title: "Миграции в production"
lang: ru
track: entity-framework-core
kind: module
doc: overview
slug: 18-migrations-in-production
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, migrations, zero-downtime, expand-contract, bundle, idempotent-script, schema-changes, deployment]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Миграции в production

🌐 **Русский** · [English](overview.en.md)

## Коротко

В разработке миграцию применяют командой `dotnet ef database update`. В production важнее другое: как применять изменения схемы, не останавливая приложение, как проверить их до выката и что делать, если что-то пошло не так. Модуль разбирает способы применения (скрипт, бандл, `Migrate` при старте), схему **expand/contract** для переименований без простоя, заполнение больших таблиц пачками и автоматическую проверку миграций на разрушающие операции.

## Ключевые идеи

- **Не запускайте `Migrate()` из каждой реплики приложения:** для автоматизации — бандл миграций, когда нужна проверка DBA — SQL-скрипт.
- **Схема меняется раньше кода и позже него:** при выкате одновременно работают старая и новая версии, схема должна подходить обеим.
- **Expand/contract:** добавили новое (expand), перевели данные и приложение, убрали старое (contract) только когда старой версии уже нет.
- **`Down` не возвращает данные,** только форму: откатывать вперёд (корректирующей миграцией) надёжнее.
- **Большие таблицы заполняют пачками:** короткие блокировки, возобновляемость, измеримость.
- **Проверяйте миграции автоматически:** CI находит `DropColumn`, `DropTable`, `RenameColumn` и сырой SQL с `DROP`.
- **Возможности провайдера различаются:** SQLite не умеет идемпотентные скрипты и переделку таблицы без модели.

## Минимальный пример

```csharp
// Expand: nullable column + copy; the old release keeps working.
migrationBuilder.AddColumn<string>(name: "FullName", table: "Customers", nullable: true);
migrationBuilder.Sql("UPDATE Customers SET FullName = Name");
// Contract (a later release): migrationBuilder.DropColumn("Name", "Customers");
```

## Когда использовать и когда нет

- ✅ Любой выкат с несколькими репликами или без окна простоя: expand/contract.
- ✅ Крупные таблицы: заполнение пачками отдельным шагом.
- ✅ Любое разрушающее изменение: ревью скрипта и проверка в CI.
- ❌ `Migrate()` при старте каждой реплики в production.
- ❌ Переименование свойства без правки миграции: EF Core создаст `DropColumn` и `AddColumn`, данные пропадут.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | способы применения: скрипт, бандл, `Migrate`; статус и скрипт между миграциями |
| [2. Продвинутая](advanced.ru.md) | expand/contract на трёх релизах, заполнение пачками, проверка миграций |
| [3. Экспертная](expert.ru.md) | `Down` и потеря данных, ограничения провайдера, блокировки и транзакции, подвохи, вопросы с собеседований, чек-лист |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/` |

## Связанные материалы

- Предыдущий модуль: [Паттерны и архитектура](../17-patterns-and-architecture/overview.ru.md)
- Основы миграций: [Миграции](../06-migrations/overview.ru.md)
- [Транзакции](../10-transactions/overview.ru.md), [Конкурентность](../09-concurrency/overview.ru.md)
- [Стратегии развёртывания](../../../cicd/modules/11-deployment-strategies/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
