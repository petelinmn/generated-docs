---
title: "Загрузка связанных данных: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 07-loading-related-data
part: 2
tags: [ef-core, include, lazy-loading, explicit-loading, split-query, n-plus-one]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Загрузка связанных данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Код: [Ex04_Split.cs](code/Examples/Ex04_Split.cs), [Ex05_LazyAndAuto.cs](code/Examples/Ex05_LazyAndAuto.cs).

## Проблема N+1

```csharp
var customers = context.Customers.OrderBy(c => c.Id).ToList();                    // 1 query
var counts = customers.Select(c => context.Orders.Count(o => o.CustomerId == c.Id)); // +3 queries
```

Результат: 4 команды для трёх клиентов (`1 + N`). Решение — пусть считает база:

```csharp
context.Customers.OrderBy(c => c.Id).Select(c => c.Orders.Count).ToArray();   // 1 command: [2, 2, 1]
```

Если нужны сущности, а не числа, используйте `Include`. Если нужны поля — проекцию: она не тянет лишних столбцов.

## Декартов взрыв и AsSplitQuery

Один запрос с двумя уровнями коллекций (`Customers → Orders → Lines`) возвращает одну широкую выборку: строки родителей повторяются для каждого потомка. Чем больше коллекций, тем больше дублей.

```csharp
context.Customers.AsSplitQuery().Include(c => c.Orders).ThenInclude(o => o.Lines).ToList();
```

`AsSplitQuery` отправляет по команде на коллекцию: для этого примера 3 команды вместо одной; результат тот же (5 заказов). Компромисс: меньше дублей и памяти, но нет единого снимка данных (между командами данные могут измениться) и больше обращений к базе. Режим по умолчанию — `AsSingleQuery`; общий режим можно задать при настройке провайдера (`UseSqlite(..., o => o.UseQuerySplittingBehavior(...))`). Если EF Core видит несколько коллекций в одном запросе без явного режима, он пишет предупреждение.

## Ленивая загрузка

Нужны пакет `Microsoft.EntityFrameworkCore.Proxies`, `UseLazyLoadingProxies()` и `virtual`-навигации:

```csharp
public virtual List<Emp> Emps { get; set; } = [];
```

Каждое первое обращение к навигации — отдельный запрос: цикл по двум отделам дал 3 команды (список + по одной на отдел), размеры `[2, 1]`. Без прокси тот же код видит пустые коллекции и посылает одну команду: `[0]`. Ленивая загрузка удобна в прототипах и опасна в веб-запросах: N+1 неочевиден и работает только пока контекст жив.

## AutoInclude

```csharp
modelBuilder.Entity<Product>().Navigation(p => p.Category).AutoInclude();
```

Теперь `context.Products.Single().Category` заполнена без `Include`: `"Toys"`. `IgnoreAutoIncludes()` в запросе отключает это: `null`. Применяйте для навигаций, которые нужны всегда (например, справочник валюты).

## Лучшие практики

- Для чтения под API — проекции в DTO.
- Для изменения — `Include` только нужного.
- Проверяйте число команд в тестах (журнал `RelationalEventId.CommandExecuted`, как в [коде](code/Examples/Ex02_Include.cs)).
- Решайте `AsSplitQuery` измерением, а не по привычке.

## Частые ошибки

- ❌ Ленивая загрузка в сериализаторе JSON → ✅ лавина запросов; используйте DTO.
- ❌ Несколько вложенных коллекций в одном запросе без разделения → ✅ `AsSplitQuery` либо отдельные запросы.
- ❌ `AutoInclude` на «тяжёлых» навигациях → ✅ только на лёгких и всегда нужных.

## Связанные материалы

- [Обзор](overview.ru.md), [базовая](basics.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, продвинутая теория](../../../csharp/modules/15-ef-core/advanced.ru.md)
- [SQL — соединения JOIN](../../../sql/overview.ru.md)

## Источники

- [Single vs. Split Queries](https://learn.microsoft.com/en-us/ef/core/querying/single-split-queries)
- [Lazy loading](https://learn.microsoft.com/en-us/ef/core/querying/related-data/lazy)
- [Loading Related Data](https://learn.microsoft.com/en-us/ef/core/querying/related-data/)
