---
title: "Упражнения: миграции"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 06-migrations
part: 1
tags: [ef-core, migrations]
status: draft
updated: 2026-12-15
---

# Упражнения: миграции

🌐 **Русский** · [English](exercises.en.md)

Решения — в [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), тесты — в `code/Tests`; запуск: `dotnet test` в папке `code/`.

## 1. Применить до миграции

Примените базу до миграции с заданным именем и верните список применённых имён.

<details><summary>Подсказка</summary>

`GetMigrations()` + `IMigrator.Migrate(id)`.

</details>

<details><summary>Решение</summary>

```csharp
string target = context.Database.GetMigrations().Single(m => m.EndsWith("_" + name));
context.GetService<IMigrator>().Migrate(target);
return context.Database.GetAppliedMigrations().Select(m => m[(m.IndexOf('_') + 1)..]).ToArray();
```

Для `AddViews`: `["Initial", "AddViews"]`.

</details>

## 2. Что ещё не применено

Примените только первую миграцию и верните имена оставшихся.

<details><summary>Подсказка</summary>

`GetPendingMigrations()` после `Migrate(first)`.

</details>

<details><summary>Решение</summary>

```csharp
context.GetService<IMigrator>().Migrate(context.Database.GetMigrations().First());
return context.Database.GetPendingMigrations().Select(m => m[(m.IndexOf('_') + 1)..]).ToArray();
```

Результат: `["AddViews", "BackfillViews"]`.

</details>

## 3. Проверка при старте

Напишите проверку, которая бросает `InvalidOperationException`, если у базы есть неприменённые миграции.

<details><summary>Подсказка</summary>

Сравните `GetPendingMigrations()` с пустым списком.

</details>

<details><summary>Решение</summary>

```csharp
string[] pending = context.Database.GetPendingMigrations().ToArray();
if (pending.Length > 0)
{
    throw new InvalidOperationException($"{pending.Length} migration(s) pending");
}
```

На новой базе сообщение: `3 migration(s) pending`.

</details>

## 4. Откат на шаг

Примените все миграции, откатите последнюю и верните число оставшихся применённых.

<details><summary>Подсказка</summary>

Цель отката — предпоследняя применённая миграция.

</details>

<details><summary>Решение</summary>

```csharp
context.Database.Migrate();
string[] applied = context.Database.GetAppliedMigrations().ToArray();
context.GetService<IMigrator>().Migrate(applied[^2]);
return context.Database.GetAppliedMigrations().Count();
```

Результат: `2`.

</details>
