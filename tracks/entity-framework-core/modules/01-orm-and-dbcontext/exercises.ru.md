---
title: "Упражнения: ORM и DbContext"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 01-orm-and-dbcontext
part: 1
tags: [ef-core, orm, dbcontext]
status: draft
updated: 2026-12-15
---

# Упражнения: ORM и DbContext

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами; они же запускаются из [code/Solutions/](code/Solutions/), а тесты к ним лежат в [code/Tests/](code/Tests/).

## 1. 🟢 Каталог товаров

**Задача:** опишите сущность `Product` (`Id`, `Name`, `Price`) и контекст `CatalogContext`. Сохраните три товара и верните имена тех, что дешевле заданного предела, от дешёвых к дорогим.

**Ожидаемый результат:** для товаров `Pen 2`, `Notebook 5`, `Backpack 40` и предела `10` — `["Pen", "Notebook"]`.

<details><summary>Подсказка</summary>

Откройте один `SqliteConnection` для `:memory:`, передайте его в `UseSqlite`, вызовите `EnsureCreated`. Фильтр и сортировку делайте в запросе, а не после `ToList`.

</details>

<details><summary>Решение</summary>

```csharp
public static List<string> CheapProducts(decimal limit)
{
    using var connection = new SqliteConnection("DataSource=:memory:");
    connection.Open();
    using CatalogContext context = CreateCatalog(connection);
    context.Database.EnsureCreated();
    context.Products.AddRange(
        new Product { Name = "Pen", Price = 2m },
        new Product { Name = "Notebook", Price = 5m },
        new Product { Name = "Backpack", Price = 40m });
    context.SaveChanges();

    // Filtering and ordering run in the database; the limit travels as a parameter.
    return context.Products.Where(p => p.Price < limit).OrderBy(p => p.Price).Select(p => p.Name).ToList();
}
```

Файл: [Solutions.cs](code/Solutions/Solutions.cs).

</details>

## 2. 🟡 Счётчик SQL-команд

**Задача:** напишите метод `CountCommands(Action<CatalogContext> work)`, который выполняет `work` и возвращает число SQL-команд, отправленных в базу.

**Ожидаемый результат:** для работы «добавить товар, `SaveChanges`, прочитать список» — `2`.

<details><summary>Подсказка</summary>

`LogTo(действие, [RelationalEventId.CommandExecuted])` вызывает ваше действие на каждую выполненную команду. Сбросьте счётчик после `EnsureCreated`, чтобы не считать создание схемы.

</details>

<details><summary>Решение</summary>

```csharp
public static int CountCommands(Action<CatalogContext> work)
{
    using var connection = new SqliteConnection("DataSource=:memory:");
    connection.Open();
    int count = 0;
    using CatalogContext context = CreateCatalog(connection, _ => count++);
    context.Database.EnsureCreated();
    count = 0;
    work(context);
    return count;
}
```

`CreateCatalog` подключает `LogTo` только если передан приёмник. Файл: [Solutions.cs](code/Solutions/Solutions.cs).

</details>

## 3. 🔴 Два контекста — две версии объекта

**Задача:** сохраните товар одним контекстом. Затем прочитайте его двумя разными контекстами, поменяйте имя в первом (без `SaveChanges`) и покажите, что это один и тот же объект в базе, но разные объекты в памяти: верните `(ReferenceEquals(p1, p2), p2.Name)`.

**Ожидаемый результат:** `(False, "Pen")`.

<details><summary>Подсказка</summary>

Каждый контекст имеет свой `ChangeTracker` и своё identity map, поэтому два контекста всегда возвращают разные экземпляры, даже для одной строки.

</details>

<details><summary>Решение</summary>

```csharp
public static (bool sameInstance, string nameInSecond) TwoContexts()
{
    using var connection = new SqliteConnection("DataSource=:memory:");
    connection.Open();
    using CatalogContext first = CreateCatalog(connection);
    first.Database.EnsureCreated();
    first.Products.Add(new Product { Name = "Pen", Price = 2m });
    first.SaveChanges();

    using CatalogContext second = CreateCatalog(connection);
    Product p1 = first.Products.Single();
    Product p2 = second.Products.Single();
    p1.Name = "Changed in memory only";
    return (ReferenceEquals(p1, p2), p2.Name);
}
```

Изменение `p1.Name` не попало в базу и не видно во втором контексте. Файл: [Solutions.cs](code/Solutions/Solutions.cs).

</details>
