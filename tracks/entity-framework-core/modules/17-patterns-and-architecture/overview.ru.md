---
title: "Паттерны и архитектура"
lang: ru
track: entity-framework-core
kind: module
doc: overview
slug: 17-patterns-and-architecture
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, repository, unit-of-work, ddd, aggregate, cqrs, dapper, specification, domain-events, code-review]
versions: "EF Core 11.0, Dapper 2.1, .NET 11"
status: draft
updated: 2026-12-15
---

# Паттерны и архитектура

🌐 **Русский** · [English](overview.en.md)

## Коротко

EF Core уже реализует два классических паттерна: `DbContext` — единица работы (Unit of Work), `DbSet` — репозиторий. Поэтому вопрос не «нужен ли слой репозитория», а «что он добавляет». Этот модуль разбирает, когда он оправдан (репозиторий на агрегат), как моделировать агрегаты DDD с закрытым состоянием, как разделять чтение и запись (CQRS), использовать Dapper рядом с EF Core и рассылать доменные события после фиксации.

## Ключевые идеи

- **`DbContext` — Unit of Work:** один `SaveChanges` — одна транзакция, сколько бы агрегатов в нём ни было.
- **Репозиторий на агрегат, а не на таблицу:** методы на языке предметной области (`OpenCartsOf`), а не `IQueryable` наружу.
- **Агрегат** сам хранит инварианты: закрытые сеттеры, коллекция за полем, изменения через методы; `DbSet` есть только у корня.
- **Спецификация** — именованное, переиспользуемое условие запроса, которое можно тестировать отдельно.
- **CQRS по-простому:** запись — через агрегат, чтение — проекцией `AsNoTracking` или Dapper по тому же соединению.
- **Доменные события** собирает агрегат, а перехватчик отдаёт их после успешной фиксации.
- **Не усложнять заранее:** для простых CRUD-приложений прямой `DbContext` в сервисе лучше обёртки.

## Минимальный пример

```csharp
public void AddItem(string sku, int quantity, decimal unitPrice)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
    CartLine? existing = _lines.SingleOrDefault(l => l.Sku == sku);
    if (existing is null) _lines.Add(new CartLine(sku, quantity, unitPrice)); else existing.Increase(quantity);
}
```

## Когда использовать и когда нет

- ✅ Богатая предметная область с правилами: агрегаты и репозиторий на корень.
- ✅ Экраны-списки и отчёты: проекции или Dapper вместо загрузки агрегатов.
- ❌ Универсальный `IRepository<T>` поверх `DbSet<T>`: дублирует `DbContext` и прячет возможности EF Core.
- ❌ Паттерны ради паттернов в небольшом CRUD-сервисе.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | Unit of Work и репозиторий, агрегат с инвариантами, отображение через поле |
| [2. Продвинутая](advanced.ru.md) | спецификации, доменные события, CQRS, Dapper рядом |
| [3. Экспертная](expert.ru.md) | границы агрегатов, подвохи, разборы code review, вопросы с собеседований, чек-лист |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/` |

## Связанные материалы

- Предыдущий модуль: [Перехватчики и аудит](../16-interceptors-and-auditing/overview.ru.md)
- Следующий модуль: [Миграции в production](../18-migrations-in-production/overview.ru.md)
- Слои, агрегаты и outbox в приложении: [C# · 21 · Архитектура приложений](../../../csharp/modules/21-architecture/overview.ru.md)
- [Сохранение данных](../04-saving-data/overview.ru.md), [Транзакции](../10-transactions/overview.ru.md)
- [Паттерны доступа к данным](../../../software-design/modules/09-data-access-patterns/overview.ru.md), [Предметно-ориентированное проектирование](../../../software-design/modules/11-domain-driven-design/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
