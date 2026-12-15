---
title: "Основы моделирования"
lang: ru
track: entity-framework-core
kind: module
doc: overview
slug: 02-modeling-basics
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, model, conventions, fluent-api, data-annotations, primary-key]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Основы моделирования

🌐 **Русский** · [English](overview.en.md)

## Коротко

Модель (model) в EF Core — это описание того, как классы C# отображаются на таблицы и столбцы. Большая часть модели выводится из кода по **соглашениям** (conventions): ключ, имена, обязательность столбцов. Остальное настраивают атрибутами (data annotations) или **Fluent API** в `OnModelCreating`. Модуль учит читать и писать модель и видеть, что из неё получится в базе.

## Ключевые идеи

- **Соглашения решают большую часть работы:** свойство `Id` или `<Тип>Id` — ключ, `string?` — `NULL`, `string` и типы значений — `NOT NULL`, навигации — внешние ключи.
- **Сущности находятся автоматически:** тип попадает в модель, если на него есть `DbSet` или ссылка из другой сущности; у типа без `DbSet` таблица называется по имени класса.
- **Три способа настройки:** соглашения → атрибуты → Fluent API; каждый следующий переопределяет предыдущий.
- **`IEntityTypeConfiguration<T>`** выносит настройку сущности в отдельный класс, а `ApplyConfigurationsFromAssembly` подключает их все.
- **Ключи бывают разные:** суррогатный `int`, составной, естественный (назначает приложение), `Guid` (создаёт EF Core при `Add`), альтернативный.
- **Значения по умолчанию задаёт база:** `HasDefaultValue`, `HasDefaultValueSql`; EF Core читает сгенерированное значение обратно после `SaveChanges`.
- **Модель можно прочитать:** `context.Model` и `ToDebugString()` показывают, что EF Core вывел на самом деле.

## Минимальный пример

```csharp
public class Product
{
    public int Id { get; set; }                  // primary key by convention: "Id" or "<Type>Id"

    public required string Name { get; set; }    // non-nullable reference type -> NOT NULL

    public string? Description { get; set; }     // nullable reference type -> NULL

    public decimal Price { get; set; }           // value type -> NOT NULL
}
```

Без единой строки настройки EF Core создаёт таблицу `Products` с автоинкрементным ключом `Id`, `Name TEXT NOT NULL`, `Description TEXT NULL` и `Price TEXT NOT NULL` (для SQLite).

## Когда применять и когда нет

- ✅ Соглашения — для типичных случаев: меньше кода и меньше расхождений.
- ✅ Fluent API — когда нужны индексы, составные ключи, точность, значения по умолчанию, переименование.
- ✅ Классы конфигурации — когда сущностей больше нескольких.
- ❌ Атрибуты на классах домена — если не хочется зависеть от EF Core и `System.ComponentModel.DataAnnotations`: Fluent API держит настройку вне модели домена.
- ❌ Настройка того, что уже даёт соглашение: она только шумит.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | соглашения; ключи и обязательность; имена таблиц; атрибуты и Fluent API; ошибка «нет ключа» |
| [2. Продвинутая теория](advanced.ru.md) | `IEntityTypeConfiguration`; приоритеты настроек; значения по умолчанию; виды ключей; чтение модели |
| [3. Экспертная теория](expert.ru.md) | как строится модель; справочник соглашений, атрибутов и Fluent API; подвохи; вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/` |

## Связанные материалы

- Дальше: [03 · Запросы LINQ](../03-querying-with-linq/overview.ru.md)
- Пререквизиты: [01 · ORM и DbContext](../01-orm-and-dbcontext/overview.ru.md)
- То же в одном модуле: [C# · EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
- Типы C#, nullable: [C# · Типы и переменные](../../../csharp/modules/02-types-and-variables/overview.ru.md)
- Схема на стороне базы: [SQL](../../../sql/overview.ru.md), [PostgreSQL](../../../postgresql/overview.ru.md)
- То же в других треках: [Python · Работа с БД](../../../python/modules/20-databases/overview.ru.md) (декларативные модели SQLAlchemy)
