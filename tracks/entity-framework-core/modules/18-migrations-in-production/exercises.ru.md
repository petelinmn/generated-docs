---
title: "Упражнения: миграции в production"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 18-migrations-in-production
part: 3
tags: [ef-core, migrations, zero-downtime, expand-contract, bundle, idempotent-script, schema-changes, deployment]
status: draft
updated: 2026-12-15
---

# Упражнения: миграции в production

🌐 **Русский** · [English](exercises.en.md)

Решения — в [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), тесты — в `code/Tests`; запуск: `dotnet test` в папке `code/`.

## 1. Столбцы по шагам

Примените три миграции по очереди и после каждой выведите столбцы таблицы `Customers`.

<details><summary>Подсказка</summary>

`MigrateTo(id)` и `Columns()` из `MigratedDb`.

</details>

<details><summary>Решение</summary>

```csharp
foreach (string id in new[] { Ids.Create, Ids.Expand, Ids.Contract })
{
    db.MigrateTo(id);
    steps.Add(db.Columns());
}
```

Результат: `[Id, Name]`, `[Id, Name, FullName]`, `[Id, FullName]`.

</details>

## 2. Проверка миграций

Прогоните `MigrationLinter` по трём миграциям. Какое замечание вы получите и почему только одно?

<details><summary>Подсказка</summary>

`MigrationLinter.CheckAll(new M001_Create(), new M002_AddFullName(), new M003_DropName())`; смотрите, где в миграциях есть `DROP`.

</details>

<details><summary>Решение</summary>

```csharp
MigrationLinter.CheckAll(new M001_Create(), new M002_AddFullName(), new M003_DropName());
```

Результат: одно замечание — `Sql: contains DROP, review by hand: ALTER TABLE Customers DROP COLUMN Name`: удаление записано сырым SQL.

</details>

## 3. Пачки

Сколько пачек нужно, чтобы заполнить `FullName` у 1000 строк с размером пачки 300?

<details><summary>Подсказка</summary>

Диапазоны идентификаторов идут с шагом 300 до наибольшего `Id`.

</details>

<details><summary>Решение</summary>

```csharp
BatchExamples.Backfill(1000, 300).batches
```

Результат: `4`.

</details>

## 4. Что осталось применить

База перенесена только до `Create`. Какие миграции ожидают применения?

<details><summary>Подсказка</summary>

`context.Database.GetPendingMigrations()`.

</details>

<details><summary>Решение</summary>

```csharp
db.MigrateTo(Ids.Create);
context.Database.GetPendingMigrations().ToArray();
```

Результат: `[20260102000000_AddFullName, 20260103000000_DropName]`.

</details>
