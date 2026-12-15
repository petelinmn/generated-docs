---
title: "Тестирование кода с EF Core: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 14-testing
part: 3
tags: [ef-core, testing, sqlite-in-memory, inmemory-provider, testcontainers, test-isolation, timeprovider]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Тестирование кода с EF Core: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Код: [Ex02_InMemoryVsSqlite.cs](code/Examples/Ex02_InMemoryVsSqlite.cs). Модель — блог из двух сущностей: `User` с уникальным `Email` и `Post`, связанный с ним внешним ключом.

## Что тестировать и на чём

Код, использующий EF Core, зависит от базы: ограничений, типов, порядка, транзакций. Тест на «поддельной» базе проверяет поддельное поведение. Три варианта, от простого к точному:

| Вариант | Скорость | Что проверяет |
|---|---|---|
| Провайдер InMemory | максимальная | только LINQ над коллекцией, ничего реляционного |
| SQLite in-memory | высокая | реальные ограничения, SQL, транзакции — но диалект SQLite |
| Контейнер с боевой СУБД | ниже | поведение именно вашей базы |

## Провайдер InMemory не проверяет ограничения

Проверено на модели блога (`UniqueIndex`, `ForeignKey`, `RelationalFeatures`):

```csharp
// InMemory: both users with the same e-mail are saved
memory.Users.AddRange(new User { Email = "a@x" }, new User { Email = "a@x" });
memory.SaveChanges();            // no exception, memory.Users.Count() == 2

// SQLite: the unique index rejects the duplicate
sqlite.Users.AddRange(new User { Email = "a@x" }, new User { Email = "a@x" });
sqlite.SaveChanges();            // DbUpdateException
```

Результаты запуска:

| Проверка | InMemory | SQLite |
|---|---|---|
| Уникальный индекс, дубль | сохранено 2 строки | `DbUpdateException` |
| Внешний ключ на несуществующую строку | сохранена 1 строка | `DbUpdateException` |
| `Database.ExecuteSqlRaw("SELECT 1")` | `InvalidOperationException` | работает |
| `Database.BeginTransaction()` | `InvalidOperationException` | работает |

Вывод: тест на InMemory зелёный, а в проде — ошибка. Документация EF Core прямо не рекомендует InMemory для тестов, где важно поведение базы.

## SQLite in-memory

База в памяти живёт, пока открыто соединение. Откройте один `SqliteConnection` и передайте его в `UseSqlite(connection)` — каждый новый контекст тогда увидит те же данные:

```csharp
var connection = new SqliteConnection("DataSource=:memory:");
connection.Open();
var options = new DbContextOptionsBuilder<BlogContext>().UseSqlite(connection).Options;
using (var context = new BlogContext(options)) context.Database.EnsureCreated();
```

В коде примеров это класс `Mem<TContext>` ([Mem.cs](code/Examples/Mem.cs)). Закрыли соединение — база исчезла, поэтому каждый тест получает чистую базу бесплатно.

## Не мокайте DbSet

Мок `DbSet<T>` нельзя проверить на корректность: LINQ над списком в памяти выполняется иначе, чем SQL (регистр строк, `null`, порядок, трансляция). Запрос, который не транслируется в SQL, пройдёт на моке и упадёт в проде. Репозиторий-обёртку можно мокать на уровне сервиса, но сам запрос проверяйте на базе.

## Связанные материалы

- [Продвинутый уровень](advanced.ru.md): время, откат транзакции, охранный тест.
- [Транзакции](../10-transactions/basics.ru.md), [сырой SQL](../12-raw-sql/basics.ru.md).
- [Тестирование](../../../testing/overview.ru.md).

## Источники

См. список ниже.

## Связанные материалы

- [Обзор](overview.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [Тестирование](../../../testing/overview.ru.md)

## Источники

- [Testing EF Core Applications](https://learn.microsoft.com/en-us/ef/core/testing/)
- [Choosing a testing strategy](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy)
