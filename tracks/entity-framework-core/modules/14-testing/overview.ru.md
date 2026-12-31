---
title: "Тестирование кода с EF Core"
lang: ru
track: entity-framework-core
kind: module
doc: overview
slug: 14-testing
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, testing, sqlite-in-memory, inmemory-provider, testcontainers, test-isolation, timeprovider]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Тестирование кода с EF Core

🌐 **Русский** · [English](overview.en.md)

## Коротко

Код, который работает с EF Core, нужно тестировать на базе, которая ведёт себя как настоящая. Провайдер InMemory этого не делает: он не проверяет уникальные индексы, внешние ключи и транзакции. SQLite in-memory ближе к реальности и работает без Docker; для проверки поведения конкретной СУБД берут контейнер. Остальное — изоляция тестов, управляемое время и проверка числа команд.

## Ключевые идеи

- **InMemory — не база:** уникальные индексы, внешние ключи, транзакции и сырой SQL в нём не работают.
- **SQLite in-memory** — быстрый компромисс: настоящий реляционный провайдер, один открытый `SqliteConnection`.
- **Контейнер с той же СУБД** (Testcontainers) проверяет то, что SQLite не умеет.
- **Изоляция:** новая база на тест, откат транзакции или очистка между тестами.
- **Время — зависимость:** `TimeProvider` вместо `DateTime.UtcNow`.
- **Охранный тест на число команд** ловит возврат N+1.
- **Не мокайте `DbSet`:** запросы LINQ нельзя проверить на моке.

## Минимальный пример

```csharp
using var connection = new SqliteConnection("DataSource=:memory:");
connection.Open();                       // the database lives while the connection is open
var options = new DbContextOptionsBuilder<BlogContext>().UseSqlite(connection).Options;
using var context = new BlogContext(options);
context.Database.EnsureCreated();
```

## Когда использовать и когда нет

- ✅ Тесты сервисов и запросов на SQLite in-memory: быстро и без инфраструктуры.
- ✅ Контейнер с боевой СУБД для всего, что зависит от её диалекта.
- ❌ InMemory как «тестовая база»: он пропустит нарушения, которые поймает боевая.
- ❌ Мок `DbSet<T>`: он проверяет вашу фантазию о запросе, а не сам запрос.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | InMemory против SQLite, что InMemory не проверяет |
| [2. Продвинутая](advanced.ru.md) | `TimeProvider`, откат транзакции, охранный тест на число команд |
| [3. Экспертная](expert.ru.md) | стратегии изоляции, контейнеры, подвохи, вопросы с собеседований, чек-лист code review |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/`  |

## Связанные материалы

- Дальше: [15 · Внутреннее устройство](../15-internals/overview.ru.md)
- Предыдущий модуль: [Производительность](../13-performance/overview.ru.md)
- [Тестирование](../../../testing/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [10 · Тестирование (SQLAlchemy)](../../../sqlalchemy/modules/10-testing/overview.ru.md)
