---
title: "Продвинутое моделирование"
lang: ru
track: entity-framework-core
kind: module
doc: overview
slug: 11-advanced-modeling
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, owned-types, inheritance, tph, tpt, tpc, value-conversion, json-columns, query-filters]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Продвинутое моделирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

Когда модели недостаточно простых сущностей: значимые объекты хранят как владеемые типы, иерархии классов отображают на таблицы (TPH, TPT, TPC), значения преобразуют конвертерами, документы кладут в JSON-столбцы, а мягкое удаление и мультиарендность выражают глобальными фильтрами запросов.

## Ключевые идеи

- **Владеемые типы** (`OwnsOne`) — объекты-значения в таблице владельца: `Home_Street`, `Home_City`.
- **Наследование:** TPH (одна таблица и `Discriminator`, по умолчанию), TPT (таблица на тип), TPC (таблица на конкретный тип).
- **Конвертеры значений:** `HasConversion` — enum как строка, объект-значение как текст.
- **Теневые свойства:** столбец без свойства класса, доступ через `EF.Property` и `Entry`.
- **JSON-столбцы:** `OwnsOne(...).ToJson()` — документ в одном столбце, но с запросами.
- **Глобальные фильтры:** `HasQueryFilter` добавляет условие в каждый запрос; `IgnoreQueryFilters` отключает.
- **Именованные фильтры** можно выключать по имени, не трогая остальные.

## Минимальный пример

```csharp
modelBuilder.Entity<Client>(b =>
{
    b.OwnsOne(c => c.Home);                          // Home_Street, Home_City
    b.Property(c => c.Tier).HasConversion<string>(); // "Gold"
});
```

## Когда использовать и когда нет

- ✅ Владеемые типы и конвертеры — для объектов-значений (адрес, деньги, email).
- ✅ TPH — по умолчанию для иерархий; TPT/TPC — когда нужна нормализация или чистые таблицы.
- ❌ Глобальные фильтры для бизнес-правил, которые нужны не везде.
- ❌ JSON-столбцы как замена нормальной схемы для данных, по которым часто ищут и соединяют.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | владеемые типы, конвертеры, теневые свойства |
| [2. Продвинутая](advanced.ru.md) | TPH, TPT, TPC, их SQL |
| [3. Экспертная](expert.ru.md) | глобальные фильтры, JSON-столбцы, подвохи, вопросы с собеседований, чек-лист code review |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/`  |

## Связанные материалы

- Дальше: [12 · Сырой SQL](../12-raw-sql/overview.ru.md)
- Предыдущий модуль: [Транзакции](../10-transactions/overview.ru.md)
- [Основы моделирования](../02-modeling-basics/overview.ru.md)
- [Перехватчики и аудит](../16-interceptors-and-auditing/overview.ru.md): мягкое удаление и арендаторы через перехватчики
- [Словарь трека](../../glossary.ru.md)
- [11 · Наследование и свои типы (SQLAlchemy)](../../../sqlalchemy/modules/11-inheritance-and-custom-types/overview.ru.md)
