---
title: "Конкурентный доступ"
lang: ru
track: entity-framework-core
kind: module
doc: overview
slug: 09-concurrency
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, concurrency, optimistic-concurrency, concurrency-token, rowversion]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Конкурентный доступ

🌐 **Русский** · [English](overview.en.md)

## Коротко

Когда два пользователя меняют одну строку, второй `UPDATE` может молча затереть первый (потерянное обновление). EF Core решает это оптимистично: свойство помечается маркером конкурентности, его исходное значение добавляется в `WHERE`, а если строка изменилась, `SaveChanges` бросает `DbUpdateConcurrencyException`.

## Ключевые идеи

- **Оптимистичный подход:** блокировок нет, конфликт обнаруживается при записи.
- **Маркер конкурентности:** `IsConcurrencyToken()`, `[ConcurrencyCheck]`, `[Timestamp]`/`IsRowVersion()`.
- **Проверка в `WHERE`:** `... WHERE "Id" = @p1 AND "Balance" = @p2`; ноль затронутых строк — конфликт.
- **Исключение:** `DbUpdateConcurrencyException` с записями `Entries`.
- **Разрешение:** победа базы (`Reload`), победа клиента, слияние значений.
- **Атомарные операции:** `ExecuteUpdate` с выражением в SQL конфликта не знает.
- **Строка могла быть удалена:** конфликт возможен и для `DELETE`.

## Минимальный пример

```csharp
ada.Balance += 20;
try { context.SaveChanges(); }
catch (DbUpdateConcurrencyException e)
{
    e.Entries.Single().Reload();   // database wins
}
```

## Когда использовать и когда нет

- ✅ Оптимистичная конкурентность — когда конфликты редки (формы, профили, заказы).
- ✅ `ExecuteUpdate` с выражением — для счётчиков и остатков.
- ❌ Горячие строки с постоянными конфликтами: нужны блокировки или очередь.
- ❌ Игнорировать исключение: потерянное обновление — это тихая порча данных.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | потерянное обновление, маркер, `DbUpdateConcurrencyException` |
| [2. Продвинутая](advanced.ru.md) | стратегии разрешения, повторы, `ExecuteUpdate` |
| [3. Экспертная](expert.ru.md) | SQL проверки, `rowversion`, удалённые строки, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/`  |

## Связанные материалы

- Дальше: [10 · Транзакции](../10-transactions/overview.ru.md)
- Предыдущий модуль: [Отслеживание изменений](../08-change-tracking/overview.ru.md)
- [C# · Параллелизм (потоки и синхронизация)](../../../csharp/modules/18-concurrency/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [12 · Конкурентность (SQLAlchemy)](../../../sqlalchemy/modules/12-concurrency/overview.ru.md)
