---
title: "Основы моделирования: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 02-modeling-basics
part: 1
tags: [ef-core, model, fluent-api, keys, default-values, entity-type-configuration]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Основы моделирования: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md): соглашения, атрибуты, Fluent API.

## Классы конфигурации

Когда сущностей много, `OnModelCreating` превращается в свалку. `IEntityTypeConfiguration<T>` переносит настройку сущности в её собственный класс:

```csharp
public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers");
        builder.Property(c => c.FullName).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(254).HasColumnName("email_address");
        builder.HasIndex(c => c.Email).IsUnique();
        builder.Property(c => c.CreditLimit).HasPrecision(18, 2).HasDefaultValue(100m);
        builder.Property(c => c.RegisteredUtc).HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.Ignore(c => c.Display);
    }
}
```

Подключают их по одному (`modelBuilder.ApplyConfiguration(new CustomerConfiguration())`) или все сразу: `modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyContext).Assembly)`. Результат для SQLite:

```text
CREATE TABLE "customers" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_customers" PRIMARY KEY AUTOINCREMENT,
    "FullName" TEXT NOT NULL,
    "email_address" TEXT NOT NULL,
    "CreditLimit" TEXT NOT NULL DEFAULT '100.0',
    "RegisteredUtc" TEXT NOT NULL DEFAULT (CURRENT_TIMESTAMP)
);

CREATE UNIQUE INDEX "IX_customers_email_address" ON "customers" ("email_address");
```

(В примере кода выбран только `CustomerConfiguration` через фильтр: `ApplyConfigurationsFromAssembly` принимает необязательный предикат.) Код: [Ex02_FluentApi.cs](code/Examples/Ex02_FluentApi.cs).

## Кто главнее: соглашение, атрибут или Fluent API

Приоритет растёт слева направо: **соглашение → атрибут → Fluent API**. Если у `Title` стоит `[MaxLength(200)]`, а в `OnModelCreating` — `HasMaxLength(50)`, то в модели будет 50:

```csharp
// (200, 50): max length from the annotation, and after the Fluent API call
```

Это даёт удобное правило: атрибуты — значения по умолчанию для класса, Fluent API — окончательное слово для конкретного контекста.

## Значения по умолчанию

- `HasDefaultValue(100m)` — константа в схеме (`DEFAULT '100.0'`).
- `HasDefaultValueSql("CURRENT_TIMESTAMP")` — выражение на стороне базы.
- Значение подставляется, если свойство при `Add` содержит значение по умолчанию для CLR-типа (`0` для `decimal`). Для нового клиента без `CreditLimit`:

```csharp
// (beforeSave, afterSave, afterReload) = (0, 100, 100)
```

После `SaveChanges` EF Core читает сгенерированное значение обратно в объект (для SQLite через `RETURNING`).

- `ValueGeneratedOnAdd`/`OnAddOrUpdate`/`Never` явно задают, кто генерирует значение.

## Виды ключей

| Ключ | Настройка | Особенности |
|---|---|---|
| Суррогатный `int` | соглашение | генерирует база; до `SaveChanges` равен `0` |
| `Guid` | соглашение для `Guid Id` | EF Core создаёт значение при `Add`, ещё до `SaveChanges` |
| Составной | `HasKey(l => new { l.OrderId, l.LineNumber })` | типичен для таблиц связей и строк документов |
| Естественный | `ValueGeneratedNever()` | значение задаёт приложение (код страны) |
| Альтернативный | `HasAlternateKey(d => d.Serial)` | уникален и может быть целью внешнего ключа |

```csharp
// (before, after) for an int key: (0, 1) — set only by SaveChanges
// (emptyBefore, assignedAfterAdd) for a Guid key: (True, True) — set by Add
```

Составной ключ отвергает дубликаты, но на двух уровнях. Повторный `Add` с тем же ключом в том же контексте бросает `InvalidOperationException` сразу (трекер замечает конфликт), в другом контексте — `DbUpdateException` только при `SaveChanges` (нарушение первичного ключа). Код: [Ex04_Keys.cs](code/Examples/Ex04_Keys.cs).

## Чтение модели

Модель доступна в коде: `context.Model`.

```csharp
IEntityType type = context.Model.FindEntityType(typeof(Product))!;
type.GetProperties().Select(p => p.Name /* ... */);
```

Для `Product` получается список (имя: тип, признак `?`, ключ):

```text
Id: Int32 [key]
CategoryId: Int32
CreatedUtc: DateTime
Description: String?
IsActive: Boolean
Name: String
Price: Decimal
StockLevel: Int32?
```

А `ToDebugString()` печатает компактное описание всех сущностей, ключей и индексов (для `Customer` в примере: `Email (string) Required Index MaxLength(254)`, `Indexes: Email Unique`). Код: [Ex05_ModelInspection.cs](code/Examples/Ex05_ModelInspection.cs).

## Лучшие практики

- Настройка в классах `IEntityTypeConfiguration<T>`, по одному на сущность.
- Не повторять то, что уже даёт соглашение.
- Проверять результат через `GenerateCreateScript()` или миграцию.
- Явно ограничивать длину строк и точность `decimal`: без этого в SQL Server строки станут `nvarchar(max)`.
- Включить nullable-контекст: он напрямую управляет обязательностью столбцов.

## Частые ошибки

- ❌ Атрибут и Fluent API задают разное и их путают → ✅ помнить приоритет: победит Fluent API.
- ❌ Ожидать, что значение по умолчанию подставится при `Add` с явным значением → ✅ оно применяется только к «пустому» (CLR-default) значению.
- ❌ Использовать `Guid.NewGuid()` как ключ в самих сущностях без нужды → ✅ дайте EF Core создать ключ; случайные GUID плохи для кластерных индексов, поэтому провайдеры генерируют упорядоченные.
- ❌ Менять составной ключ существующей строки → ✅ ключ — это идентичность; создайте новую строку.

## Сравнение с другими треками

- SQLAlchemy (Python) описывает модель в самих классах (`Column(...)`); у EF Core — соглашения плюс отдельный Fluent API: [Python · Работа с БД](../../../python/modules/20-databases/overview.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [базовая](basics.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, продвинутая теория](../../../csharp/modules/15-ef-core/advanced.ru.md)

## Источники

- [Entity Properties: default values](https://learn.microsoft.com/en-us/ef/core/modeling/generated-properties)
- [Keys](https://learn.microsoft.com/en-us/ef/core/modeling/keys)
- [Creating and Configuring a Model: grouping configuration](https://learn.microsoft.com/en-us/ef/core/modeling/#grouping-configuration)
