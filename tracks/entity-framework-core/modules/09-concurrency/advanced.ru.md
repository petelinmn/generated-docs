---
title: "Конкурентный доступ: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 09-concurrency
part: 2
tags: [ef-core, concurrency, optimistic-concurrency, concurrency-token, rowversion]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Конкурентный доступ: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Код: [Ex03_Resolution.cs](code/Examples/Ex03_Resolution.cs).

В исключении есть `Entries` — сущности с конфликтом. Для каждой доступны три набора значений: `CurrentValues` (ваши), `OriginalValues` (те, что вы прочитали) и `GetDatabaseValues()` (сейчас в базе; `null`, если строку удалили).

## Победа базы

Отказаться от своих правок и взять свежие данные:

```csharp
catch (DbUpdateConcurrencyException e) { e.Entries.Single().Reload(); }
```

Баланс стал `110` (значение конкурента), правка `+20` потеряна по решению разработчика.

## Победа клиента

Принять значения базы как исходные и записать своё:

```csharp
var entry = e.Entries.Single();
entry.OriginalValues.SetValues(entry.GetDatabaseValues()!);
context.SaveChanges();   // our value wins: 500
```

Подходит, когда пользователь осознанно переписывает данные.

## Слияние с повтором

Для чисел и накопительных значений — применить свою разницу к текущему значению базы:

```csharp
decimal original = (decimal)entry.OriginalValues["Balance"]!;   // 100
decimal current  = (decimal)entry.GetDatabaseValues()!["Balance"]!;   // 110
decimal mine     = (decimal)entry.CurrentValues["Balance"]!;   // 120
entry.OriginalValues.SetValues(entry.GetDatabaseValues()!);
entry.CurrentValues["Balance"] = current + (mine - original);   // 130
```

Результат: `130`, потребовалось 2 попытки. Всегда ограничивайте число повторов (в примере — 3): иначе при постоянных конфликтах цикл не кончится.

## Повтор с чистого листа

Другой подход — повторить всю операцию целиком в новом контексте: прочитать, применить бизнес-правило, записать. Так проще, когда правило зависит от нескольких полей (в упражнении 2: вычитание с повтором, результат `(95, 2)`).

## Атомарные изменения вместо конфликтов

Если важна арифметика (счётчик, остаток), пусть считает база:

```csharp
context.Accounts.Where(a => a.Owner == "Ada")
    .ExecuteUpdate(s => s.SetProperty(a => a.Balance, a => a.Balance + 10));
```

Два последовательных вызова дали `120`: чтение-изменение-запись происходит в одной команде, конфликта нет. Но правила проверки (баланс не уйдёт в минус) придётся выразить в `Where` или ограничении базы.

## Лучшие практики

- Маркер на всё, что пользователи правят параллельно.
- Для чисел-накопителей — атомарный `ExecuteUpdate`.
- Ограничивайте число повторов и логируйте конфликты.
- В API возвращайте `409 Conflict` или `412` с версией, а не 500.

## Частые ошибки

- ❌ Бесконечный цикл повторов → ✅ ограничьте попытки.
- ❌ Перетирать данные без ведома пользователя → ✅ покажите различия и спросите.
- ❌ Использовать `Reload` внутри `catch` и не сообщить об этом → ✅ обновите интерфейс.

## Связанные материалы

- [Обзор](overview.ru.md), [базовая](basics.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, продвинутая теория](../../../csharp/modules/15-ef-core/advanced.ru.md)
- [C# · Параллелизм (потоки и синхронизация)](../../../csharp/modules/18-concurrency/overview.ru.md)

## Источники

- [Handling Concurrency Conflicts](https://learn.microsoft.com/en-us/ef/core/saving/concurrency)
- [ExecuteUpdate and ExecuteDelete](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)
- [Concurrency Tokens](https://learn.microsoft.com/en-us/ef/core/modeling/concurrency)
