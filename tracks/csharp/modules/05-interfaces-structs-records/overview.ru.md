---
title: "Интерфейсы, структуры, записи"
lang: ru
track: csharp
kind: module
doc: overview
slug: 05-interfaces-structs-records
part: 1
levels: [1, 2, 3, 4]
tags: [interface, abstract-class, struct, record, value-semantics, value-equality, with-expression, deconstruction, equals]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Интерфейсы, структуры, записи

🌐 **Русский** · [English](overview.en.md)

## Коротко

Кроме классов, в C# есть три инструмента для описания типов. Интерфейс задаёт контракт без реализации; структура — значимый тип, который копируется при присваивании; запись (`record`) — тип для данных с автоматическим равенством по значению, `ToString`, `with` и деконструкцией. Выбор между ними определяет, как объекты хранятся, копируются и сравниваются.

## Ключевые идеи

- **Интерфейс — контракт:** класс реализует сколько угодно интерфейсов; с C# 8 есть реализации по умолчанию, с C# 11 — `static abstract` члены.
- **Явная реализация** разрешает конфликты имён: `IA.Run` и `IB.Run` в одном классе.
- **Структура — значимый тип:** присваивание копирует; нет наследования; изменяемые структуры порождают скрытые копии, поэтому структуры делают `readonly`.
- **Запись — данные с равенством по значению:** `==`, `Equals`, `GetHashCode`, `ToString`, `with`, деконструкция; `with` копирует поверхностно.
- **Равенство:** класс по умолчанию сравнивается по ссылке, структура и запись — по значению; `Equals` и `GetHashCode` переопределяют вместе.
- **Ключи коллекций неизменяемы:** изменение хеша «теряет» элемент в `HashSet`.
- **Упаковка:** структура через интерфейсный параметр — выделение 24 байт; через обобщённый метод с ограничением — нет.

## Минимальный пример

```csharp
public record Person(string Name, int Age);

var a = new Person("Ann", 30);
var b = new Person("Ann", 30);

Console.WriteLine(a == b);                // True — equality by value
Console.WriteLine(a with { Age = 31 });   // Person { Name = Ann, Age = 31 }
```

## Когда применять, а когда нет

- ✅ Интерфейс — контракт, сменные реализации, подмена в тестах.
- ✅ `record` — DTO, сообщения, ключи словарей, значения предметной области.
- ✅ `readonly record struct` — маленькие неизменяемые значения.
- ❌ `record` для сущностей с идентичностью и изменяемым состоянием — равенство по значению им вредит.
- ❌ Изменяемые или большие структуры.
- ❌ Интерфейс «на всякий случай» с единственной реализацией.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | интерфейсы, структуры, записи; равенство ссылок и значений; что выбрать |
| [2. Продвинутая теория](advanced.ru.md) | реализация по умолчанию, явная реализация, `static abstract`, `IEquatable<T>` и `GetHashCode`, изменяемые структуры и защитные копии, записи в иерархиях |
| [3. Экспертная теория](expert.ru.md) | что компилятор генерирует для записей, структуры и упаковка, справочник, подвохи, 18 вопросов с собеседований |
| [4. Самопроверка](quiz.ru.md) | 11 вопросов и [5 упражнений](exercises.ru.md) с решениями |
| 5. Запускаемые примеры | ещё не создан — `/learn csharp 05-interfaces-structs-records level 5` |
| 6. Тесты | ещё не создан — `/learn csharp 05-interfaces-structs-records level 6` |

## Связанные материалы

- Пререквизиты: [04 · ООП: классы и объекты](../04-oop-basics/overview.ru.md), [02 · Типы и переменные](../02-types-and-variables/overview.ru.md)
- Дальше: [06 · Коллекции и обобщения](../06-collections-and-generics/overview.ru.md)
- Упаковка и выделения: [12 · Память и GC](../12-memory-and-gc/overview.ru.md)
- Образцы, первичные конструкторы, `required`/`init`: [11 · Современный C#](../11-modern-csharp/overview.ru.md)
- То же в других треках: [Python](../../../python/overview.ru.md) — `Protocol`, `dataclass`
- Рецепты и библиотеки: [FluentValidation](../../libraries/fluentvalidation/overview.ru.md), [NSubstitute](../../libraries/nsubstitute/overview.ru.md), [Refit](../../libraries/refit/overview.ru.md)
- [System.Text.Json](../12c-system-text-json/overview.ru.md)
[TypeScript: объекты и интерфейсы](../../../typescript/modules/03-objects-and-interfaces/overview.ru.md)
- [Функции, структуры, методы в Go](../../../golang/modules/03-functions-structs-methods/overview.ru.md)
- [Интерфейсы в Go](../../../golang/modules/04-interfaces/overview.ru.md)
- [Трейты и дженерики в Rust](../../../rust/modules/08-traits-and-generics/overview.ru.md)
- [Продвинутая система типов Rust](../../../rust/modules/16-advanced-types/overview.ru.md)
