---
title: "Запросы LINQ: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 03-querying-with-linq
part: 1
tags: [ef-core, linq, iqueryable, deferred-execution, projection]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Запросы LINQ: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Основы моделирования](../02-modeling-basics/overview.ru.md), [C# · LINQ](../../../csharp/modules/07-linq/overview.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Через запросы вы читаете данные. Важно понимать три вещи: что выполнится в базе, когда запрос уйдёт и сколько данных вернётся. Все примеры модуля идут на небольшой модели магазина: категории, товары, клиенты, заказы ([Shop.cs](code/Examples/Shop.cs)).

## Операторы запроса

```csharp
public static List<string> CheapInStock(ShopContext context, decimal maxPrice) =>
    context.Products
        .Where(p => p.Price <= maxPrice && p.Stock > 0)
        .OrderBy(p => p.Price)
        .Select(p => p.Name)
        .ToList();
```

- `Where` — условие (`WHERE`), `OrderBy`/`ThenBy` — сортировка (`ORDER BY`), `Select` — выбор столбцов.
- Условие C# превращается в SQL; значение `maxPrice` уходит параметром `@maxPrice`.
- Результат для `25`: `["Cards", "Puzzle", "Robot"]`.

SQL можно посмотреть методом `ToQueryString()`:

```text
.param set @maxPrice '25.0'

SELECT "p"."Name"
FROM "Products" AS "p"
WHERE ef_compare("p"."Price", @maxPrice) <= 0 AND "p"."Stock" > 0
ORDER BY "p"."Price" COLLATE "EF_DECIMAL"
```

(`ef_compare` и `EF_DECIMAL` — особенность провайдера SQLite для `decimal`; в SQL Server и PostgreSQL сравнение выглядит обычно.) Код: [Ex02_Queries.cs](code/Examples/Ex02_Queries.cs).

## Проекции

`Select` с новым объектом выбирает только нужные столбцы, а `JOIN` по навигации EF Core добавляет сам:

```csharp
context.Products
    .OrderBy(p => p.Name)
    .Select(p => new ProductCard(p.Name, p.Price, p.Category!.Name))
    .ToList();
```

```text
SELECT "p"."Name", "p"."Price", "c"."Name"
FROM "Products" AS "p"
INNER JOIN "Categories" AS "c" ON "p"."CategoryId" = "c"."Id"
ORDER BY "p"."Name"
```

Проекция не загружает целые сущности, не создаёт отслеживаемых объектов и читает меньше данных — это основной способ ускорить чтение. Первая карточка: `ProductCard { Name = "C# in Depth", Price = 45, Category = "Books" }`.

## Операторы, которые выполняют запрос

| Оператор | Результат | Если строк нет / их несколько |
|---|---|---|
| `ToList()` | список | пустой список |
| `First()` / `FirstOrDefault()` | первая строка | исключение / `null` |
| `Single()` / `SingleOrDefault()` | единственная строка | исключение / `null`; больше одной — исключение |
| `Any()` | `true`/`false` | |
| `Count()` | число | |

Для `Terminals` на тестовых данных: `First` по цене — `Cards`, `Single` по имени — `Chess`, `Any(Stock == 0)` — `True`, `Count(Price > 20)` — `4`. `SingleOrDefault(p => p.Price > 0)` при шести строках бросает `InvalidOperationException`, а для отсутствующего имени возвращает `null`.

## Отложенное выполнение

Запрос — это описание, а не результат. Он выполняется при перечислении:

```csharp
IQueryable<Product> q = c.Products.Where(p => p.Price > 10);   // 0 commands
_ = q.ToList();                                                 // 1 command
_ = q.Count();                                                  // one more command
```

Результат проверки (число SQL-команд для «построить», «перечислить один раз», «перечислить дважды»): `(0, 1, 2)`.

Переменная в запросе читается в момент выполнения:

```csharp
decimal limit = 10m;
IQueryable<Product> query = context.Products.Where(p => p.Price > limit);
int first = query.Count();   // 5
limit = 40m;
int second = query.Count();  // 2
```

Результат `(5, 2)`: изменение `limit` между перечислениями изменило и запрос. Код: [Ex03_Deferred.cs](code/Examples/Ex03_Deferred.cs).

## Ошибки новичка

- ❌ Вызвать `ToList()` и только потом `Where` → ✅ фильтруйте до `ToList()`: иначе в память грузится вся таблица (в примере 6 строк загружено, чтобы оставить 4).
- ❌ Перечислять один `IQueryable` несколько раз, думая, что результат кэшируется → ✅ каждый раз новая команда; сохраните результат в список.
- ❌ `First()` без `OrderBy` → ✅ без сортировки «первая» строка не определена.
- ❌ `Single()` там, где допустимо несколько строк → ✅ используйте `First`.

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [C# · LINQ](../../../csharp/modules/07-linq/overview.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [SQL: SELECT](../../../sql/overview.ru.md)

## Источники

- [Querying Data](https://learn.microsoft.com/en-us/ef/core/querying/)
- [How Queries Work](https://learn.microsoft.com/en-us/ef/core/querying/how-query-works)
- [Client vs. Server Evaluation](https://learn.microsoft.com/en-us/ef/core/querying/client-eval)
