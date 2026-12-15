---
title: "Упражнения: перехватчики и аудит"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 16-interceptors-and-auditing
part: 3
tags: [ef-core, interceptors, auditing, soft-delete, multitenancy, query-filters, save-changes, events]
status: draft
updated: 2026-12-15
---

# Упражнения: перехватчики и аудит

🌐 **Русский** · [English](exercises.en.md)

Решения — в [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), тесты — в `code/Tests`; запуск: `dotnet test` в папке `code/`.

## 1. Запрет пустого заголовка

Напишите перехватчик, который при сохранении заметки с пустым заголовком выбрасывает `InvalidOperationException("A note needs a title.")`. Покажите сообщение и число строк в таблице.

<details><summary>Подсказка</summary>

`SavingChanges`, `Entries<Note>()`, состояния `Added` и `Modified`; исключение до записи оставит таблицу пустой.

</details>

<details><summary>Решение</summary>

```csharp
foreach (var entry in eventData.Context!.ChangeTracker.Entries<Note>())
{
    if (entry.State is EntityState.Added or EntityState.Modified && string.IsNullOrWhiteSpace(entry.Entity.Title))
        throw new InvalidOperationException("A note needs a title.");
}
```

Результат: `("A note needs a title.", 0)`.

</details>

## 2. Восстановление

Удалите заметку мягко, затем восстановите: снимите флаг у строки, найденной с `IgnoreQueryFilters(["SoftDelete"])`. Покажите число видимых заметок до и после.

<details><summary>Подсказка</summary>

Найдите строку без фильтра мягкого удаления, присвойте `IsDeleted = false`, `DeletedAt = null` и сохраните.

</details>

<details><summary>Решение</summary>

```csharp
Note deleted = context.Notes.IgnoreQueryFilters(["SoftDelete"]).Single();
deleted.IsDeleted = false;
deleted.DeletedAt = null;
context.SaveChanges();
```

Результат: `(0, 1)`.

</details>

## 3. Сколько записей аудита

С перехватчиком аудита создайте две заметки, очистите журнал, измените обе и сохраните один раз. Сколько записей `Modified` в журнале?

<details><summary>Подсказка</summary>

Одна запись на каждую изменённую сущность.

</details>

<details><summary>Решение</summary>

```csharp
a.Title = "a2";
b.Title = "b2";
context.SaveChanges();
context.AuditEntries.Count(e => e.Action == "Modified");
```

Результат: `2`.

</details>

## 4. Арендаторы

Три заметки: две арендатора `t1`, одна `t2`. Сколько видит читатель каждого арендатора?

<details><summary>Подсказка</summary>

Писатель ставит `TenantId` контекста перехватчиком; читатель задаёт свой `TenantId` до запроса.

</details>

<details><summary>Решение</summary>

```csharp
reader.TenantId = tenant;
reader.Notes.Count();
```

Результат: `t1` — `2`, `t2` — `1`.

</details>
