---
title: "Сохранение данных: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 04-saving-data
part: 1
tags: [ef-core, savechanges, entity-state]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Сохранение данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Запросы LINQ](../03-querying-with-linq/overview.ru.md) · **Время:** ~1 ч

## Создание

```csharp
var product = new Product { Name = "Kite", Price = 15m, Stock = 3, CategoryId = 2 };
int before = product.Id;                 // 0
context.Products.Add(product);
int rows = context.SaveChanges();        // 1
```

Результат `(0, 1, True)`: до сохранения ключ `0`, `SaveChanges` вернул `1` затронутую строку, а ключ, сгенерированный базой, уже записан в `product.Id`. Код: [Ex02_Crud.cs](code/Examples/Ex02_Crud.cs).

## Изменение

Достаточно изменить свойство загруженного объекта:

```csharp
Product product = context.Products.Single(p => p.Name == "Chess");
product.Price = 35m;
int rows = context.SaveChanges();        // 1
```

В базу уходит только изменённый столбец:

```text
UPDATE "Products" SET "Price" = @p0 WHERE "Id" = @p1 RETURNING 1;
```

Если ничего не изменилось, `SaveChanges()` возвращает `0` и не отправляет ни одной команды (проверено: `(0, 0)`).

## Удаление

```csharp
context.Products.Remove(product);
int rows = context.SaveChanges();        // 1; five products remain
```

Загружать строку для удаления необязательно: объекта-заглушки с ключом достаточно. `Remove(new Product { Id = 6, Name = "stub" })` + `SaveChanges` — одна команда `DELETE` без `SELECT`.

## Состояния сущности

Трекер хранит для каждого объекта состояние:

| Состояние | Что значит | Что сделает `SaveChanges` |
|---|---|---|
| `Detached` | контекст объект не знает | ничего |
| `Added` | новый | `INSERT` |
| `Unchanged` | совпадает с базой | ничего |
| `Modified` | есть изменения | `UPDATE` |
| `Deleted` | помечен к удалению | `DELETE` |

Жизненный цикл `Drone` в примере: `Detached → Added → Unchanged → Unchanged → Modified → Deleted → Detached`. Первый `Unchanged` — сразу после `SaveChanges`. Второй — после изменения цены при отключённой авто-проверке: состояние поменяется только после `DetectChanges()`. Код: [Ex03_States.cs](code/Examples/Ex03_States.cs).

## Граф объектов

`Add` для родителя добавляет и новых детей:

```csharp
var order = new Order { CustomerId = 3, PlacedAt = ..., Lines = [new OrderLine { ... }, new OrderLine { ... }] };
context.Orders.Add(order);
int rows = context.SaveChanges();    // 3: the order and two lines
```

Внешний ключ `OrderId` строк EF Core проставит сам, когда будет известен `Order.Id`.

## Ошибки новичка

- ❌ Ожидать, что `Add` сразу пишет в базу → ✅ запись только в `SaveChanges()`.
- ❌ Читать `Id` до `SaveChanges()` → ✅ сгенерированный базой ключ появляется после сохранения.
- ❌ Вызывать `SaveChanges()` в цикле на каждый объект → ✅ накопите изменения и сохраните один раз: это одна транзакция.
- ❌ Загружать объект только ради удаления → ✅ заглушка с ключом.

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)

## Источники

- [Saving Data](https://learn.microsoft.com/en-us/ef/core/saving/)
- [Basic Save](https://learn.microsoft.com/en-us/ef/core/saving/basic)
- [Change Tracking](https://learn.microsoft.com/en-us/ef/core/change-tracking/)
