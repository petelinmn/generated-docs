---
title: "Тестирование кода с EF Core: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 14-testing
part: 3
tags: [ef-core, testing, sqlite-in-memory, inmemory-provider, testcontainers, test-isolation, timeprovider]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Тестирование кода с EF Core: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Код: [Ex03_TestPatterns.cs](code/Examples/Ex03_TestPatterns.cs).

## Сервис под тестом

```csharp
public class BlogService(BlogContext context, TimeProvider clock)
{
    public bool Register(string email) { /* false if the e-mail is taken */ }
    public Post Publish(string email, string title) { /* CreatedAt = clock.GetUtcNow() */ }
}
```

Контекст и часы приходят снаружи, поэтому тест подставляет свои. Подробнее про уникальность — в [Ex03_TestPatterns.cs](code/Examples/Ex03_TestPatterns.cs): `Register` дважды с одним адресом возвращает `(true, false)` и оставляет одну строку.

## Время как зависимость

`DateTime.UtcNow` в сервисе делает тест недетерминированным. Принимайте `TimeProvider` и подставляйте в тесте свой:

```csharp
public sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
```

Тест с `new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.Zero)` получает ту же дату из `Publish(...).CreatedAt` (проверено). В проде передайте `TimeProvider.System`. Для дат, записываемых в базу, это главный способ избежать плавающих тестов.

## Откат транзакции после теста

Быстрый способ изоляции — открыть транзакцию и не фиксировать её:

```csharp
using var transaction = context.Database.BeginTransaction();
new BlogService(context, TimeProvider.System).Register("ada@x");
int inside = context.Users.Count();   // 1
transaction.Rollback();
// a new context sees 0 rows
```

Результат: `(1, 0)`. Работает, пока тестируемый код сам не фиксирует транзакцию и не открывает свою (см. [транзакции](../10-transactions/basics.ru.md)).

## Охранный тест на число команд

Запрос на каждого пользователя (N+1) работает правильно и проходит обычные тесты, но тормозит в проде. Тест может считать команды через `LogTo` (как в [Mem.cs](code/Examples/Mem.cs)):

```csharp
// 3 users: the slow version and the fixed one
(4, 1)    // PostCountsSlow() sends 1 + 3 commands, PostCounts() sends 1
```

Тест `Assert.Equal(1, commands)` падает, если кто-то вернёт цикл с запросами. Это дешёвая защита от регрессии производительности (см. [производительность](../13-performance/basics.ru.md)).

## Что проверять в тестах

| Что | Как |
|---|---|
| Правила и ограничения | реальная база, а не InMemory |
| Результат запроса | данные подготовлены, проверяем значения, а не SQL-текст |
| Число команд | счётчик через `LogTo` |
| Время | `TimeProvider` |
| Конкурентность | два контекста на одной базе |

## Связанные материалы

- [Базовый уровень](basics.ru.md), [экспертный уровень](expert.ru.md).
- [Конкурентность](../09-concurrency/basics.ru.md), [транзакции](../10-transactions/basics.ru.md).

## Источники

См. список ниже.

## Связанные материалы

- [Обзор](overview.ru.md), [базовая](basics.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, продвинутая теория](../../../csharp/modules/15-ef-core/advanced.ru.md)
- [Тестирование](../../../testing/overview.ru.md)

## Источники

- [Testing EF Core Applications](https://learn.microsoft.com/en-us/ef/core/testing/)
- [TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider)
