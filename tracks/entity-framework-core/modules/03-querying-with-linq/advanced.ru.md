---
title: "Запросы LINQ: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 03-querying-with-linq
part: 1
tags: [ef-core, linq, query-translation, groupby, pagination, client-evaluation]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Запросы LINQ: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md): операторы, проекции, отложенное выполнение.

## Что переводится, а что нет

Метод, существующий только в C#, провайдер перевести не может:

```csharp
static bool IsRound(decimal price) => price % 10 == 0;

context.Products.Where(p => IsRound(p.Price)).Select(p => p.Name).ToList();
```

Результат: `InvalidOperationException` с текстом `The LINQ expression 'DbSet<Product>() .Where(p => IsRound(p.Price))' could not be translated. Either rewrite the query in a form that can be translated, or switch to client evaluation explicitly by inserting a call to 'AsEnumerable', ...`. Выходов два:

1. **Переписать на переводимые операции** (`p.Price % 10 == 0` перевелось бы само).
2. **Сначала сузить в базе, затем `AsEnumerable()`** и досчитать в памяти:

```csharp
context.Products
    .Where(p => p.Stock > 0)       // runs in the database
    .AsEnumerable()
    .Where(p => IsRound(p.Price))  // runs in memory, on the rows that remain
    .Select(p => p.Name)
    .ToList();
```

Результат: `["Chess"]`. Запомните: после `AsEnumerable()` весь остаток выполняется в памяти, поэтому вызывайте его как можно позже.

В `Select` на верхнем уровне непереводимый код допустим: EF Core переведёт всё, что можно, а проекцию выполнит на клиенте. Ошибка бывает только в `Where`, `OrderBy`, `GroupBy` и подобных. Код: [Ex04_Translation.cs](code/Examples/Ex04_Translation.cs).

## `Contains`, `Like` и сравнение строк

| Запись | SQL на SQLite |
|---|---|
| `ids.Contains(p.Id)` для `int[] ids = [1, 3, 5]` | `"p"."Id" IN (@ids1, @ids2, @ids3)` |
| `p.Name.Contains("s")` | `instr("p"."Name", @namePart) > 0` |
| `EF.Functions.Like(p.Name, "C%")` | `"p"."Name" LIKE 'C%'`: результат `["C# in Depth", "Cards", "Chess"]` |

Перевод зависит от провайдера и СУБД: `Contains` на строке — `instr` в SQLite (регистр учитывается), а в SQL Server — `LIKE`/`CHARINDEX` и регистр зависит от сортировки (collation) столбца. Для шаблонов нужен `EF.Functions.Like`.

## Составные запросы

Фильтры, которые зависят от входных данных, собирают по шагам: каждый `Where` добавляет условие, SQL остаётся одним.

```csharp
IQueryable<Product> query = context.Products;
if (!string.IsNullOrEmpty(namePart)) query = query.Where(p => p.Name.Contains(namePart));
if (maxPrice is not null) query = query.Where(p => p.Price <= maxPrice);
if (categoryId is not null) query = query.Where(p => p.CategoryId == categoryId);
return query.OrderBy(p => p.Id);
```

Для `("s", 30, null)` EF Core сформирует:

```text
WHERE instr("p"."Name", @namePart) > 0 AND ef_compare("p"."Price", @maxPrice) <= 0
ORDER BY "p"."Id"
```

и вернёт `["Chess", "Cards"]` (в «Puzzle» нет строчной `s`). Не пишите `if/else` с несколькими полными запросами — условия объединяются без дублирования.

## Постраничность

```csharp
context.Products.OrderBy(p => p.Price).ThenBy(p => p.Id).Skip((page - 1) * size).Take(size)
```

Первая страница по два товара: `["Cards", "Puzzle"]`, вторая — `["Robot", "Chess"]`. `ThenBy(p => p.Id)` делает порядок **стабильным**: при равных ценах строки иначе могли бы поменяться местами между запросами, и страницы пересеклись бы. `Skip` на больших смещениях медленный (база пропускает строки): для длинных списков используйте постраничность по ключу (keyset), см. [рецепт](../../../csharp/recipes/pagination-filtering/overview.ru.md).

## Группировка и агрегаты

```csharp
context.Products
    .GroupBy(p => p.Category!.Name)
    .OrderBy(g => g.Key)
    .Select(g => new CategoryStat(g.Key, g.Count(), g.Max(p => p.Price)))
```

```text
SELECT "c"."Name", COUNT(*), ef_max("p"."Price")
FROM "Products" AS "p"
INNER JOIN "Categories" AS "c" ON "p"."CategoryId" = "c"."Id"
GROUP BY "c"."Name"
ORDER BY "c"."Name"
```

Результат: `Books 2 / 50`, `Games 2 / 30`, `Toys 2 / 25`. Условие по агрегату — `Where` после `GroupBy` — станет `HAVING`: города с более чем одним заказом — `["Helsinki", "London"]`. Агрегат по связанным строкам (`o.Lines.Sum(l => l.Quantity * l.UnitPrice)`) EF Core переводит в подзапрос; суммы заказов `69, 25, 50, 50, 90`. Код: [Ex05_Grouping.cs](code/Examples/Ex05_Grouping.cs).

## Лучшие практики

- Фильтруйте и проецируйте до материализации; `ToList()` — в конце.
- Для чтения проецируйте в DTO вместо загрузки сущностей.
- Любой `Skip/Take` — с полным упорядочением.
- Условия собирайте по шагам через `IQueryable`, а не копируйте запросы.
- Смотрите SQL (`ToQueryString`, `LogTo`) на нетривиальных запросах.

## Частые ошибки

- ❌ Свой метод в `Where` → ✅ переведите в выражения EF или сузьте выборку и `AsEnumerable()`.
- ❌ `AsEnumerable()` в начале → ✅ в конце, после всех серверных условий.
- ❌ `Count() > 0` вместо `Any()` → ✅ `Any()` останавливается на первой строке.
- ❌ Расчёты на `DateTime.Now` внутри запроса → ✅ вычислите значение заранее в переменную; будет параметр и воспроизводимый запрос.

## Сравнение с другими треками

- В SQLAlchemy запрос строится объектами `select(...)`, а не деревом выражений: [Python · Работа с БД](../../../python/modules/20-databases/overview.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [базовая](basics.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, продвинутая теория](../../../csharp/modules/15-ef-core/advanced.ru.md)
- [Рецепт: пагинация и фильтрация](../../../csharp/recipes/pagination-filtering/overview.ru.md)

## Источники

- [Client vs. Server Evaluation](https://learn.microsoft.com/en-us/ef/core/querying/client-eval)
- [Complex Query Operators](https://learn.microsoft.com/en-us/ef/core/querying/complex-query-operators)
- [Pagination](https://learn.microsoft.com/en-us/ef/core/querying/pagination)
- [Single and Split Queries](https://learn.microsoft.com/en-us/ef/core/querying/single-split-queries)
