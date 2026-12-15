---
title: "Внутреннее устройство: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 15-internals
part: 3
tags: [ef-core, internals, expression-trees, iqueryable, model, detect-changes, snapshot, query-pipeline]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Внутреннее устройство: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Код: [Ex03_Model.cs](code/Examples/Ex03_Model.cs).

## Модель и метаданные

Из свойств `DbSet`, соглашений, атрибутов и `OnModelCreating` EF Core строит **модель** (`IModel`). Она доступна через `context.Model` и содержит типы сущностей, свойства, ключи, связи. Проверено на магазине:

```csharp
IEntityType entity = context.Model.FindEntityType(typeof(Product))!;
entity.GetTableName();                           // "Products"
entity.FindPrimaryKey()!.Properties.Single().Name; // "Id"
entity.GetProperties().Select(p => $"{p.Name}:{p.ClrType.Name}");
// Id:Int32, CategoryId:Int32, Name:String, Price:Decimal, Stock:Int32
```

Внешние ключи: `CategoryId->Category`, поведение удаления `Cascade` (по соглашению для обязательной связи). Типы сущностей всей модели: `Category, Customer, Order, OrderLine, Product`.

## Модель строится один раз

Построение модели дорого, поэтому результат кэшируется по типу контекста. Два экземпляра одного контекста видят один объект модели (проверено: `ReferenceEquals` даёт `True`). `OnModelCreating` вызывается один раз за время жизни процесса для типа контекста, а не на каждый экземпляр. Следствие: в `OnModelCreating` нельзя использовать данные конкретного экземпляра (например, идентификатор арендатора) — модель общая. Для таких случаев есть фильтры с параметрами контекста (см. [продвинутое моделирование](../11-advanced-modeling/basics.ru.md)).

## Внутренние сервисы

У EF Core собственный сервис-провайдер: генератор SQL, кэш запросов, трекер изменений, фабрики. Он создаётся по конфигурации опций и кэшируется, поэтому разные контексты с одинаковой конфигурацией делят его (и кэш запросов, см. [производительность](../13-performance/advanced.ru.md)). До сервисов можно добраться через `IInfrastructure<IServiceProvider>`:

```csharp
IServiceProvider services = ((IInfrastructure<IServiceProvider>)context).Instance;
services.GetService(typeof(IModel));                    // not null
services.GetService(typeof(IQuerySqlGeneratorFactory)); // not null
```

Результат `(True, True)`. В прикладном коде так делать не нужно: это точка расширения для провайдеров и библиотек. Подмена сервисов — `ReplaceService<TService, TImplementation>()`, это крайняя мера.

## Когда это нужно знать

| Ситуация | Что объясняет |
|---|---|
| Запрос «не транслируется» | дерево выражения и ограничения трансляции |
| Медленный первый запрос | компиляция и кэш запросов |
| `OnModelCreating` с данными экземпляра | модель общая, строится один раз |
| «Магическая» связь | соглашения, `context.Model.ToDebugString()` |

## Связанные материалы

- [Базовый уровень](basics.ru.md), [экспертный уровень](expert.ru.md).
- [Основы моделирования](../02-modeling-basics/basics.ru.md).

## Источники

См. список ниже.

## Связанные материалы

- [Обзор](overview.ru.md), [базовая](basics.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, продвинутая теория](../../../csharp/modules/15-ef-core/advanced.ru.md)
- [LINQ в C#](../../../csharp/modules/07-linq/overview.ru.md)

## Источники

- [Model building](https://learn.microsoft.com/en-us/ef/core/modeling/)
- [Dependency Injection and EF Core internals](https://learn.microsoft.com/en-us/ef/core/extensions/)
