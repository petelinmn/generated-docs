---
title: "Конкурентный доступ: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 09-concurrency
part: 2
tags: [ef-core, concurrency, optimistic-concurrency, concurrency-token, rowversion]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Конкурентный доступ: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [сохранение данных](../04-saving-data/basics.ru.md). Код: [Bank.cs](code/Examples/Bank.cs), [Ex02_Conflict.cs](code/Examples/Ex02_Conflict.cs).

## Потерянное обновление

Два пользователя открыли один счёт с балансом 100. Первый добавил 10, второй — 20. Без защиты второй `UPDATE` запишет `120` и затрёт первое изменение: правильный итог 130.

## Маркер конкурентности

```csharp
modelBuilder.Entity<Account>().Property(a => a.Balance).IsConcurrencyToken();
// or [ConcurrencyCheck] on the property
```

EF Core запоминает исходное значение маркера и добавляет его в условие `UPDATE`/`DELETE`:

```sql
UPDATE "Accounts" SET "Balance" = @p0
WHERE "Id" = @p1 AND "Balance" = @p2
```

Если строка уже изменена, условие не совпадает, затронуто 0 строк, и EF Core бросает исключение.

## Конфликт на практике

```csharp
Account a1 = first.Accounts.Single(a => a.Owner == "Ada");    // 100
Account a2 = second.Accounts.Single(a => a.Owner == "Ada");   // 100
a1.Balance += 10; first.SaveChanges();                        // 110
a2.Balance += 20; second.SaveChanges();                       // DbUpdateConcurrencyException
```

Результат: исключение, в базе остаётся `110` — ничего не потеряно молча. Маркер проверяется в `WHERE` **любого** обновления строки: даже если второй автор менял только `Note`, конфликт всё равно возникает (проверено: `failed == true`, заметка не сохранена).

## Что делать с исключением

Минимум — показать пользователю «данные изменились, перечитайте» и перезагрузить: `e.Entries.Single().Reload()`. Стратегии подробнее — в [продвинутой теории](advanced.ru.md).

## Частые ошибки

- ❌ Забыть маркер и получить потерянные обновления → ✅ поставьте его на изменяемые данные.
- ❌ Ловить исключение и повторять запись «как есть» → ✅ решите, чьи данные побеждают.
- ❌ Считать, что маркер защищает только изменённый столбец → ✅ он проверяется при любом `UPDATE` строки.

## Связанные материалы

- [Обзор](overview.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [C# · Параллелизм (потоки и синхронизация)](../../../csharp/modules/18-concurrency/overview.ru.md)

## Источники

- [Handling Concurrency Conflicts](https://learn.microsoft.com/en-us/ef/core/saving/concurrency)
- [Concurrency Tokens](https://learn.microsoft.com/en-us/ef/core/modeling/concurrency)
