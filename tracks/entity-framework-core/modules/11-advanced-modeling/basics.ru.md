---
title: "Продвинутое моделирование: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 11-advanced-modeling
part: 2
tags: [ef-core, owned-types, inheritance, tph, tpt, tpc, value-conversion, json-columns, query-filters]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Продвинутое моделирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы моделирования](../02-modeling-basics/basics.ru.md). Код: [Ex02_Owned.cs](code/Examples/Ex02_Owned.cs), вспомогательный [Mem.cs](code/Examples/Mem.cs).

## Владеемые типы

Объект-значение без собственной идентичности (адрес) хранят в таблице владельца:

```csharp
public record Address(string Street, string City);
modelBuilder.Entity<Client>().OwnsOne(c => c.Home);
```

Столбцы таблицы `Clients`: `Id`, `Name`, `Home_Street`, `Home_City`, `Contact`, `Tier`, `LastSeen` — свойства владеемого типа получили префикс `Home_`. Владеемый объект всегда загружается вместе с владельцем (без `Include`): `Home.City == "London"`. В запросах его свойства доступны как обычные: `Where(c => c.Home!.City == "London")`.

## Конвертеры значений

Конвертер превращает значение при записи и чтении:

```csharp
b.Property(c => c.Contact).HasConversion(e => e!.Value, s => new Email(s));
b.Property(c => c.Tier).HasConversion<string>();
```

В базе: `Contact = 'ada@example.com'`, `Tier = 'Gold'` (проверено через сырой SQL). Фильтровать можно по исходному типу: `c.Tier == Tier.Gold` EF Core переводит в сравнение со строкой. Встроенные конвертеры: enum ↔ строка, `bool` ↔ число, `Guid` ↔ строка и др.

## Теневые свойства

Столбец без свойства в классе:

```csharp
b.Property<DateTime>("LastSeen");
context.Entry(client).Property("LastSeen").CurrentValue = stamp;
context.Clients.Select(c => EF.Property<DateTime>(c, "LastSeen"));
```

Среди `typeof(Client).GetProperties()` свойства `LastSeen` нет, а в таблице столбец есть и значение сохраняется. Применяют для служебных полей (время изменения, пользователь).

## Частые ошибки

- ❌ Владеемый тип с собственной таблицей без нужды → ✅ по умолчанию он живёт в таблице владельца.
- ❌ Конвертер без обработки `null` → ✅ проверяйте обнуляемость (`e!.Value` допустимо, когда свойство не `null`).
- ❌ Искать по теневому свойству без `EF.Property` → ✅ оно недоступно как член класса.

## Связанные материалы

- [Обзор](overview.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [Основы моделирования](../02-modeling-basics/overview.ru.md)

## Источники

- [Owned Entity Types](https://learn.microsoft.com/en-us/ef/core/modeling/owned-entities)
- [Value Conversions](https://learn.microsoft.com/en-us/ef/core/modeling/value-conversions)
- [Shadow and Indexer Properties](https://learn.microsoft.com/en-us/ef/core/modeling/shadow-properties)
