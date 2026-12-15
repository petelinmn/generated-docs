---
title: "Миграции: экспертная теория"
lang: ru
track: entity-framework-core
kind: module
doc: expert
slug: 06-migrations
part: 1
tags: [ef-core, migrations, model-snapshot, migrator, interview]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Миграции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

```mermaid
flowchart LR
    A["Текущая модель"] --> D["Сравнение<br/>(differ)"]
    B["ModelSnapshot<br/>(последняя миграция)"] --> D
    D --> E["Операции<br/>AddColumn, CreateTable..."]
    E --> F["Файл миграции<br/>Up / Down"]
    F --> G["Migrator: SQL по операциям<br/>провайдер-зависимый"]
    G --> H["База + __EFMigrationsHistory"]
```

- **Снимок модели.** `BlogContextModelSnapshot` — код, строящий модель на момент последней миграции. Новая миграция — разница между текущей моделью и снимком, а не между моделью и базой. Базу `migrations add` не открывает.
- **Операции.** Миграция состоит из операций (`AddColumnOperation`, `CreateTableOperation`, `SqlOperation`...). Провайдер превращает их в SQL: поэтому один и тот же код миграции даёт разный DDL на SQLite и SQL Server.
- **`IMigrator`.** Читает историю, выбирает миграции между текущей и целевой, для каждой вызывает `Up` или `Down`, выполняет команды и пишет историю. Доступен через `context.GetService<IMigrator>()`.
- **Идентификатор.** `MigrationId` = метка времени + имя; класс миграции помечен `[Migration("...")]` и `[DbContext(typeof(...))]`. Порядок — сортировка идентификаторов по строкам.
- **Имя класса.** Для файла `20261215105724_AddViews` инструмент создал класс `_20261215105724_AddViews` (проверено) — это видно в коде, а `MigrationId` тот же.
- **Транзакции.** Провайдеры, поддерживающие транзакционный DDL, оборачивают миграцию в транзакцию; некоторые операции (например, часть изменений в SQL Server) выполняются вне неё.

## Справочник

| Команда / API | Что делает |
|---|---|
| `migrations add <Имя>` | создаёт миграцию |
| `migrations remove` | удаляет последнюю неприменённую |
| `migrations list` | список с пометкой `(Pending)` |
| `migrations script [from] [to]` | SQL; `--idempotent`, `--no-transactions` |
| `migrations bundle` | самодостаточный исполняемый файл |
| `migrations has-pending-model-changes` | проверка дрейфа модели |
| `database update [цель]` | применить или откатить до цели; `0` — всё |
| `database drop` | удалить базу |
| `Database.Migrate()` | применить ожидающие миграции |
| `Database.GetPendingMigrations()` / `GetAppliedMigrations()` / `GetMigrations()` | списки идентификаторов |
| `Database.HasPendingModelChanges()` | модель отличается от снимка |
| `Database.EnsureCreated()` / `EnsureDeleted()` | создание без истории / удаление |

## Подвохи

### Подвох 1. Идемпотентный скрипт на SQLite

`GenerateScript(Idempotent)` и `migrations script --idempotent` дают `NotSupportedException`. Скрипт для production пишите под тот провайдер, который там работает, и проверяйте на нём.

### Подвох 2. `EnsureCreated`, затем `Migrate`

Результат на SQLite: `SqliteException` (таблицы уже существуют, история пуста). Это частая ошибка при переходе от прототипа к миграциям: удалите базу или заполните историю вручную.

### Подвох 3. Пустой `Down` у миграции данных

Откат структуры пройдёт, а данные не вернутся. Автоматически `Down` строится только для структурных операций.

### Подвох 4. Миграция зависит от состояния модели

Если позже изменить класс сущности, старые миграции не изменятся — они хранят свои операции. Но код, который вызывает типы модели из миграции (например, сидирование через `context`), ломается. Используйте в миграциях только `migrationBuilder`.

### Подвох 5. Конфликты снимка

Две ветки создали миграции — снимок конфликтует. Решение: откатить свою миграцию (`migrations remove`), слить ветки, создать миграцию заново.

### Подвох 6. Переименование как удаление и добавление

Если переименовать свойство без подсказки, инструмент может создать `DropColumn` + `AddColumn`, и данные потеряются. Проверяйте `Up` перед применением и используйте `RenameColumn`.

> ⚠️ Проверить: подвохи 4–6 описаны по документации, запуском не воспроизводились.

## Чек-лист code review

- [ ] Миграция создана отдельно от изменений кода и содержит только нужные операции (проверен `Up` и `Down`).
- [ ] Применённые миграции не редактируются; исправление — новой миграцией.
- [ ] Переименование выражено `RenameColumn`/`RenameTable`, а не удалением и созданием (потеря данных).
- [ ] Миграции данных идемпотентны и учитывают размер таблицы.
- [ ] В CI есть проверка `has-pending-model-changes`; скрипт для production просмотрен и проверен на нужном провайдере.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| Миграции EF Core | версии рядом с кодом | сложность на больших схемах |
| Скрипты SQL вручную (DbUp, Flyway) | полный контроль | нет связи с моделью |
| `EnsureCreated` | просто | нет истории и эволюции схемы |
| Схема в базе первична (scaffold) | база — источник правды | модель генерируется, а не пишется |

## Вопросы с собеседований

**1. Из чего состоит миграция?**

<details><summary>Ответ</summary>

Из файла с `Up`/`Down`, `Designer` с метаданными и обновлённого снимка модели.

</details>

**2. С чем сравнивается модель при `migrations add`?**

<details><summary>Ответ</summary>

Со снимком модели (`ModelSnapshot`), а не с базой.

</details>

**3. Где хранится информация о применённых миграциях?**

<details><summary>Ответ</summary>

В таблице `__EFMigrationsHistory`: `MigrationId` и `ProductVersion`.

</details>

**4. Как откатить базу к конкретной миграции? К пустой?**

<details><summary>Ответ</summary>

`dotnet ef database update <Миграция>`; `0` — до пустой базы (проверено: таблицы исчезают). Из кода — `IMigrator.Migrate(target)`.

</details>

**5. (Подвох) Что будет, если вызвать `Migrate()` после `EnsureCreated()`?**

<details><summary>Ответ</summary>

Исключение: таблицы уже есть, а история пуста (на SQLite — `SqliteException`).

</details>

**6. Чем скрипт отличается от пакета?**

<details><summary>Ответ</summary>

Скрипт — SQL для ревью и ручного запуска; пакет — исполняемый файл, сам применяющий миграции.

</details>

**7. Зачем идемпотентный скрипт?**

<details><summary>Ответ</summary>

Его можно безопасно запускать повторно: каждый шаг защищён проверкой истории. SQLite его не поддерживает.

</details>

**8. Как выполнить миграцию данных?**

<details><summary>Ответ</summary>

`migrationBuilder.Sql(...)` в `Up` (проверено: существующие строки получили значения).

</details>

**9. (Подвох) Можно ли править уже применённую миграцию?**

<details><summary>Ответ</summary>

Нельзя: у других она уже в истории, изменения не применятся. Создайте новую.

</details>

**10. Как поймать забытую миграцию в CI?**

<details><summary>Ответ</summary>

`dotnet ef migrations has-pending-model-changes` или `Database.HasPendingModelChanges()` в тесте.

</details>

**11. Что делать, если у двух веток конфликт снимка?**

<details><summary>Ответ</summary>

Удалить свою миграцию (`migrations remove`), слить, создать заново.

</details>

## Шпаргалка

```text
add / remove / list        управление миграциями
update [цель]              применить или откатить; 0 — всё
script [--idempotent]      SQL для ревью (SQLite без idempotent)
bundle                     исполняемый файл для развёртывания
Migrate / EnsureCreated    не смешивать
has-pending-model-changes  проверка в CI
```

## Связанные материалы

- [Обзор](overview.ru.md), [базовая](basics.ru.md), [продвинутая](advanced.ru.md)
- [C# · EF Core, экспертная теория](../../../csharp/modules/15-ef-core/expert.ru.md)

## Источники

- [Migrations overview](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [Applying Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
- [Migrations in Team Environments](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/teams)
