---
title: "Упражнения: производительность"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 13-performance
part: 3
tags: [ef-core, performance, compiled-queries, query-cache, context-pooling, keyset-paging, no-tracking, query-plan]
status: draft
updated: 2026-12-15
---

# Упражнения: производительность

🌐 **Русский** · [English](exercises.en.md)

Решения — в [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), тесты — в `code/Tests`; запуск: `dotnet test` в папке `code/`.

## 1. Столбцы прайс-листа

Прочитайте названия и цены товаров так, чтобы в SQL были только эти два столбца, и покажите список столбцов.

<details><summary>Подсказка</summary>

Проекция в анонимный тип и `ToQueryString`.

</details>

<details><summary>Решение</summary>

```csharp
context.Products.Select(p => new { p.Name, p.Price }).ToQueryString();
```

В `SELECT` только `Name, Price`.

</details>

## 2. Скомпилированный запрос

Сделайте скомпилированный запрос: названия товаров с остатком больше заданного, по алфавиту.

<details><summary>Подсказка</summary>

`EF.CompileQuery` в `static readonly` поле.

</details>

<details><summary>Решение</summary>

```csharp
static readonly Func<ShopContext, int, IEnumerable<string>> StockQuery =
    EF.CompileQuery((ShopContext c, int stock) =>
        c.Products.Where(p => p.Stock > stock).OrderBy(p => p.Name).Select(p => p.Name));
```

Для `5`: `["C# in Depth", "Cards", "Puzzle", "Robot"]`.

</details>

## 3. Пагинация по ключу

Верните следующую страницу из двух товаров после заданного `Id`.

<details><summary>Подсказка</summary>

`Where(p => p.Id > afterId)`, `OrderBy`, `Take(2)`.

</details>

<details><summary>Решение</summary>

```csharp
context.Products.Where(p => p.Id > afterId).OrderBy(p => p.Id).Take(2).Select(p => p.Name).ToArray();
```

Для `4`: `["Chess", "Cards"]`.

</details>

## 4. Считаем компиляции

Посчитайте компиляции для цикла с переменной и для трёх константных запросов.

<details><summary>Подсказка</summary>

Событие `CoreEventId.QueryCompilationStarting` и свежий сервис-провайдер (`EnableServiceProviderCaching(false)`), чтобы кэш был пустым.

</details>

<details><summary>Решение</summary>

```csharp
options.LogTo(_ => compiled++, [CoreEventId.QueryCompilationStarting])
       .EnableServiceProviderCaching(false);
```

Результат: `(1, 3)`.

</details>
