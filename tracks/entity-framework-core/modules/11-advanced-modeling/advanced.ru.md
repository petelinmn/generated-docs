---
title: "Продвинутое моделирование: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 11-advanced-modeling
part: 2
tags: [ef-core, owned-types, inheritance, tph, tpt, tpc, value-conversion, json-columns, query-filters]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Продвинутое моделирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Код: [Ex03_Inheritance.cs](code/Examples/Ex03_Inheritance.cs).

Иерархия: абстрактный `Payment` (`Id`, `Amount`), наследники `CardPayment` (`Last4`) и `CashPayment` (`Change`).

## Три стратегии

| Стратегия | Таблицы | Включение |
|---|---|---|
| TPH (Table Per Hierarchy) | одна: `Payments` | по умолчанию |
| TPT (Table Per Type) | `Payments`, `CardPayment`, `CashPayment` | `UseTptMappingStrategy()` |
| TPC (Table Per Concrete type) | `CardPayment`, `CashPayment` | `UseTpcMappingStrategy()` |

### TPH

Одна таблица: столбцы `Id`, `Amount`, `Discriminator`, `Last4`, `Change`. Дискриминатор показывает тип строки: `CardPayment`, `CashPayment`. Столбцы наследников допускают `NULL`. Запрос одного типа:

```sql
SELECT "p"."Id", "p"."Amount", "p"."Discriminator", "p"."Last4"
FROM "Payments" AS "p" WHERE "p"."Discriminator" = 'CardPayment'
```

Плюс: нет соединений, самая быстрая. Минус: широкая таблица с `NULL`.

### TPT

Базовая таблица хранит общие поля, у каждого наследника — своя таблица с ключом-ссылкой. Запрос наследника:

```sql
... FROM "Payments" AS "p" LEFT JOIN "CardPayment" AS "c" ON "p"."Id" = "c"."Id" WHERE "c"."Id" IS NOT NULL
```

Плюс: нормализованные таблицы без `NULL`. Минус: соединения, медленнее на больших иерархиях.

### TPC

Таблицы только для конкретных типов, каждая содержит и общие, и собственные столбцы. Базовой таблицы нет. Плюс: без соединений при запросе одного типа. Минус: запрос по базовому типу — `UNION`, а ключи нельзя генерировать базой через простой `IDENTITY` по всей иерархии.

## Запросы по иерархии

`context.Payments.Count()` — все; `context.Payments.OfType<CardPayment>().Count()` — только карточные: `(2, 1)`. Работает одинаково во всех стратегиях.

## Как выбирать

- По умолчанию — TPH.
- Много разных столбцов у наследников и важна целостность (`NOT NULL`) — TPT.
- Запросы почти всегда к конкретным типам — TPC.
- Если наследование ради кода, а не данных, подумайте о композиции.

## Частые ошибки

- ❌ Не зарегистрировать наследников при TPT/TPC → ✅ `InvalidOperationException`: абстрактный тип нельзя создать, пока в модели нет конкретных наследников (проверено).
- ❌ Выбрать TPT «потому что красиво» → ✅ измерьте стоимость соединений.
- ❌ Ожидать `IDENTITY` в TPC → ✅ нужна общая последовательность или `Guid`.

> ⚠️ Проверить: утверждение про генерацию ключей в TPC описано по документации EF Core.

## Связанные материалы

- [Обзор](overview.ru.md), [базовая](basics.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, продвинутая теория](../../../csharp/modules/15-ef-core/advanced.ru.md)
- [Основы моделирования](../02-modeling-basics/overview.ru.md)

## Источники

- [Inheritance](https://learn.microsoft.com/en-us/ef/core/modeling/inheritance)
- [Owned Entity Types](https://learn.microsoft.com/en-us/ef/core/modeling/owned-entities)
