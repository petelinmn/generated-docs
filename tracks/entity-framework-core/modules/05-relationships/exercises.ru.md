---
title: "Упражнения: связи между сущностями"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 05-relationships
part: 1
tags: [ef-core, relationships, many-to-many]
status: draft
updated: 2026-12-15
---

# Упражнения: связи между сущностями

🌐 **Русский** · [English](exercises.en.md)

Решения — в [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), тесты — в `code/Tests`; запуск: `dotnet test` в папке `code/`. Модели: [Shop.cs](code/Examples/Shop.cs), [Library.cs](code/Examples/Library.cs).

## 1. Один профиль на автора

Добавьте автору Julie профиль и убедитесь, что второй профиль для неё отвергается базой.

<details><summary>Подсказка</summary>

Вторую вставку выполните из нового контекста: в том же контексте fix-up заменит старый профиль, и ошибки не будет.

</details>

<details><summary>Решение</summary>

```csharp
context.Profiles.Add(new AuthorProfile { AuthorId = julie.Id, Bio = "first" });
int first = context.SaveChanges();

using LibraryContext other = db.CreateContext();
other.Profiles.Add(new AuthorProfile { AuthorId = julie.Id, Bio = "second" });
try { other.SaveChanges(); rejected = false; }
catch (DbUpdateException) { rejected = true; }
```

Результат: `(1, true)`.

</details>

## 2. Книги со всеми тегами

Верните названия книг, у которых есть **все** указанные теги.

<details><summary>Подсказка</summary>

Для каждого тега проверьте `b.Tags.Any(...)` внутри `All`.

</details>

<details><summary>Решение</summary>

```csharp
context.Books
    .Where(b => tags.All(tag => b.Tags.Any(t => t.Name == tag)))
    .OrderBy(b => b.Title)
    .Select(b => b.Title)
    .ToArray();
```

Для `dotnet` и `data` — `EF Core in Action`.

</details>

## 3. Иерархия

Верните имена прямых подчинённых менеджера и число сотрудников без менеджера.

<details><summary>Подсказка</summary>

Для корней фильтруйте по `ManagerId == null`.

</details>

<details><summary>Решение</summary>

```csharp
string[] reports = context.Employees
    .Where(e => e.Manager!.Name == manager)
    .OrderBy(e => e.Name).Select(e => e.Name).ToArray();
int roots = context.Employees.Count(e => e.ManagerId == null);
```

Для `Boss`: `["Ann", "Bob"]` и `1`.

</details>

## 4. Удаление клиента с заказами

Удалите клиента магазина и верните число оставшихся клиентов и заказов.

<details><summary>Подсказка</summary>

Связь обязательная, значит каскад сделает всё сам.

</details>

<details><summary>Решение</summary>

```csharp
context.Customers.Remove(context.Customers.Single(c => c.Name == name));
context.SaveChanges();
return (context.Customers.Count(), context.Orders.Count());
```

Для Ada: `(2, 3)`.

</details>
