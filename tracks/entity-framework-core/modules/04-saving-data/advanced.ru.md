---
title: "Сохранение данных: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 04-saving-data
part: 1
tags: [ef-core, savechanges, attach, executeupdate, executedelete, atomicity]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Сохранение данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md): `SaveChanges` и состояния сущностей.

## Объекты «снаружи»: Update и Attach

Из веб-запроса приходит объект, которого нет в трекере (отключённая сущность, disconnected entity). Есть два способа сохранить изменения.

**`Update`** помечает объект `Modified` целиком — в `UPDATE` попадают все столбцы:

```csharp
context.Products.Update(new Product { Id = 3, Name = "Robot", Price = 26m, Stock = 7, CategoryId = 2 });
```

```text
UPDATE "Products" SET "CategoryId" = @p0, "Name" = @p1, "Price" = @p2, "Stock" = @p3 WHERE "Id" = @p4 RETURNING 1;
```

**`Attach` + `IsModified`** трогает только выбранный столбец:

```csharp
var stub = new Product { Id = 3, Name = "Robot", CategoryId = 2 };
context.Products.Attach(stub);
stub.Price = 26m;
context.Entry(stub).Property(p => p.Price).IsModified = true;
```

```text
UPDATE "Products" SET "Price" = @p0 WHERE "Id" = @p1 RETURNING 1;
```

`Update` решает по ключу: если он задан, состояние `Modified`, если нет (`0`) — `Added`; результат `(Modified, Added)`. Для графов есть `ChangeTracker.TrackGraph`: правило применяется к каждому узлу, например «с ключом — `Unchanged`, без — `Added`»; для графа из заказа и двух строк получилось `Unchanged | Unchanged | Added`. Код: [Ex04_Disconnected.cs](code/Examples/Ex04_Disconnected.cs).

Практика: чтобы не затирать чужие изменения, принимайте от клиента DTO, загружайте сущность и копируйте нужные поля — или защищайте обновление токеном конкурентности ([модуль 09](../../overview.ru.md#часть-2-продвинутые-темы)).

## ExecuteUpdate и ExecuteDelete

Массовые изменения без загрузки объектов:

```csharp
int affected = context.Products
    .Where(p => p.CategoryId == 2)
    .ExecuteUpdate(s => s.SetProperty(p => p.Price, p => p.Price + 1m));   // 1 command, 2 rows

int deleted = context.Products.Where(p => p.Stock == 0).ExecuteDelete();   // 1
```

Свойства:

- выполняются **сразу**, без `SaveChanges`, и возвращают число строк;
- **не вызывают трекер**: загруженный ранее объект сохраняет старое значение (в примере `25` в памяти и `100` в базе, пока не вызван `Reload`);
- не участвуют в транзакции `SaveChanges`: их нужно оборачивать в явную транзакцию ([модуль 10](../../overview.ru.md#часть-2-продвинутые-темы));
- не срабатывают перехватчики `SaveChanges`.

Сравнение с классическим путём для двух строк: `ExecuteUpdate` — одна команда, а цикл «загрузить — изменить — `SaveChanges`» — один `SELECT` и по `UPDATE` на строку (в примере 2 команды на сохранение). Код: [Ex05_BulkOperations.cs](code/Examples/Ex05_BulkOperations.cs).

## Атомарность и ошибки

`SaveChanges` выполняет все команды в одной транзакции. Если вторая запись нарушает внешний ключ, то откатывается и первая:

```csharp
context.Products.AddRange(good, bad);   // bad has CategoryId = 999
context.SaveChanges();                  // DbUpdateException
```

Результат: `DbUpdateException`, в базе по-прежнему 6 товаров, а `good` в исходном контексте остался `Added`. Исправьте причину и вызовите `SaveChanges` снова, либо очистите трекер (`ChangeTracker.Clear()`). Код: [Ex06_Atomicity.cs](code/Examples/Ex06_Atomicity.cs).

## Пакетирование

Провайдер может объединять несколько команд в один сетевой вызов. SQLite этого не делает: десять вставок — десять команд (проверено). SQL Server и другие провайдеры отправляют пакеты; размер ограничен `MaxBatchSize`.

## Лучшие практики

- Один `SaveChanges` на единицу работы.
- Для объектов извне — DTO + загрузка, либо `Attach` и явные `IsModified`.
- Массовые изменения по условию — `ExecuteUpdate`/`ExecuteDelete`.
- Обрабатывайте `DbUpdateException`; для повторов см. стратегии выполнения ([модуль 10](../../overview.ru.md#часть-2-продвинутые-темы)).

## Частые ошибки

- ❌ `Update` на неполном объекте → ✅ обнулит не пришедшие поля; используйте `Attach` и `IsModified`.
- ❌ Читать объект после `ExecuteUpdate` без `Reload` → ✅ трекер устарел.
- ❌ Продолжать работу с контекстом после неудачного `SaveChanges` → ✅ исправьте или `Clear()`.
- ❌ Считать, что `ExecuteDelete` каскадно обновит трекер → ✅ он этого не делает.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [базовая](basics.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, продвинутая теория](../../../csharp/modules/15-ef-core/advanced.ru.md)

## Источники

- [Disconnected Entities](https://learn.microsoft.com/en-us/ef/core/saving/disconnected-entities)
- [ExecuteUpdate and ExecuteDelete](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)
- [Efficient Updating](https://learn.microsoft.com/en-us/ef/core/performance/efficient-updating)
