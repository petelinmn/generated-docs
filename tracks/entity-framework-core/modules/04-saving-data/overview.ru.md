---
title: "Сохранение данных"
lang: ru
track: entity-framework-core
kind: module
doc: overview
slug: 04-saving-data
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, savechanges, change-tracking, executeupdate, executedelete, entity-state]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Сохранение данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

Запись в EF Core идёт через трекер изменений: вы добавляете, меняете и удаляете объекты, а `SaveChanges()` сравнивает их состояние с загруженным, строит `INSERT`, `UPDATE`, `DELETE` и выполняет их в одной транзакции. Для массовых изменений есть `ExecuteUpdate` и `ExecuteDelete`, которые работают одной командой и мимо трекера.

## Ключевые идеи

- **`Add` ничего не отправляет:** он помечает объект `Added`; запись происходит в `SaveChanges()`, который возвращает число затронутых строк и записывает сгенерированные ключи обратно в объекты.
- **Обновляется только изменённое:** при изменении `Price` команда содержит только `SET "Price" = @p0`.
- **Состояния сущности:** `Detached`, `Added`, `Unchanged`, `Modified`, `Deleted`; `Entry(e).State` показывает и меняет его.
- **`Add` на родителе добавляет весь новый граф:** заказ вместе со строками — один `SaveChanges`, три строки.
- **`Update` и `Attach` — для объектов «снаружи»:** `Update` помечает все столбцы, `Attach` + `IsModified` — только выбранные.
- **`SaveChanges` атомарен:** при ошибке откатывается всё, а сущности остаются в состоянии `Added`.
- **`ExecuteUpdate`/`ExecuteDelete`:** одна команда на любое число строк, трекер не обновляется.

## Минимальный пример

```csharp
var product = new Product { Name = "Kite", Price = 15m, Stock = 3, CategoryId = 2 };
context.Products.Add(product);
int rows = context.SaveChanges();   // 1; product.Id is now set by the database
```

До `SaveChanges` `product.Id == 0`, после — сгенерированный базой ключ.

## Когда применять и когда нет

- ✅ `SaveChanges` — обычные бизнес-операции с несколькими связанными объектами.
- ✅ `ExecuteUpdate`/`ExecuteDelete` — массовые изменения по условию.
- ❌ Загрузка тысяч строк ради изменения одного столбца: используйте `ExecuteUpdate`.
- ❌ Миллионы вставок через `SaveChanges`: нужны пакетные средства СУБД (`COPY`, `SqlBulkCopy`).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `Add`/`Update`/`Remove`, `SaveChanges`, ключи, состояния |
| [2. Продвинутая теория](advanced.ru.md) | объекты «снаружи», `Attach`, `ExecuteUpdate`/`ExecuteDelete`, атомарность |
| [3. Экспертная теория](expert.ru.md) | конвейер `SaveChanges`, порядок команд, пакетирование, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/` |

## Связанные материалы

- Дальше: [05 · Связи между сущностями](../05-relationships/overview.ru.md)
- Пререквизиты: [03 · Запросы LINQ](../03-querying-with-linq/overview.ru.md)
- То же в одном модуле: [C# · EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
- Транзакции в базе: [SQL · Транзакции](../../../sql/overview.ru.md), [PostgreSQL](../../../postgresql/overview.ru.md)
