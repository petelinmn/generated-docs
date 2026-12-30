---
title: "LINQ"
lang: ru
track: csharp
kind: module
doc: overview
slug: 07-linq
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [linq, query-syntax, method-syntax, deferred-execution, iterators, yield, expression-trees, iqueryable, group-join, closures]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-30
---

# LINQ

🌐 **Русский** · [English](overview.en.md)

## Коротко

LINQ (Language Integrated Query) — единый способ запрашивать данные из любых последовательностей: фильтровать, преобразовывать, сортировать, группировать, соединять и агрегировать. Запросы пишутся цепочкой методов (`Where`, `Select`, `OrderBy`, …) или в SQL-подобном синтаксисе, а в `IQueryable` те же выражения переводятся в SQL. Ключевая идея — отложенное выполнение: запрос выполняется при перечислении, а не при объявлении.

## Ключевые идеи

- **Операторы — методы расширения** `IEnumerable<T>`; запросный синтаксис компилятор переписывает в вызовы методов.
- **Отложенное выполнение:** запрос видит изменения источника и захваченных переменных; `ToList()` фиксирует снимок.
- **Стриминг и буферизация:** `Where`/`Select` отдают элементы по одному, `OrderBy`/`GroupBy` читают всё, `Join` — всю вторую последовательность.
- **Многократный перебор** выполняет запрос и его источник заново: материализуйте результат.
- **Пустые данные:** `First`/`Single`/`Max` бросают исключения, `FirstOrDefault` и `Max` для `int?` — нет; `Sum` для `int` проверяет переполнение.
- **Итераторы `yield`** — конечные автоматы: ленивы, проверка аргументов откладывается.
- **`IEnumerable` или `IQueryable`:** делегат в памяти или дерево выражений для провайдера (EF Core).

## Минимальный пример

```csharp
var people = new[] { new P("Ann", "IT", 30), new P("Bob", "HR", 25), new P("Cid", "IT", 35) };

var names = people
    .Where(p => p.Age > 26)
    .OrderByDescending(p => p.Age)
    .Select(p => p.Name)
    .ToList();                                  // Cid, Ann

record P(string Name, string Dept, int Age);
```

## Когда применять, а когда нет

- ✅ Фильтрация, проекция, группировка и соединение коллекций в читаемом виде.
- ✅ Запросы к базе данных через EF Core.
- ✅ Ленивые последовательности (`yield`).
- ❌ Побочные эффекты в `Where`/`Select`.
- ❌ Многократный перебор «ленивого» источника без материализации.
- ❌ LINQ в самом горячем коде без замеров — цикл может быть быстрее.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | лямбды, основные операторы, выбор элемента, отложенное выполнение, запросный синтаксис, группировка, материализация |
| [2. Продвинутая теория](advanced.ru.md) | стриминг и буферизация, многократное перечисление, замыкания, пустые последовательности, соединения, новые операторы, итераторы, `IQueryable` |
| [3. Экспертная теория](expert.ru.md) | перевод запросного синтаксиса, конечный автомат итератора, оптимизации `Enumerable`, деревья выражений, асинхронный LINQ, справочник, подвохи, 17 вопросов с собеседований |
| [4. Самопроверка](quiz.ru.md) | 11 вопросов и [5 упражнений](exercises.ru.md) с решениями |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` — решение `Code.slnx` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/` |

## Связанные материалы

- Пререквизиты: [06 · Коллекции и обобщения](../06-collections-and-generics/overview.ru.md), [09 · Делегаты, события, лямбды](../09-delegates-events-lambdas/overview.ru.md)
- LINQ к базе данных: [15 · EF Core](../15-ef-core/overview.ru.md)
- Измерение выделений: [12 · Память и GC](../12-memory-and-gc/overview.ru.md)
- `IAsyncEnumerable<T>` и асинхронные потоки: [10 · Async/await](../10-async-await/overview.ru.md)
- Образцы и extension members: [11 · Современный C#](../11-modern-csharp/overview.ru.md)
- Деревья выражений: [20 · Рефлексия и генераторы кода](../20-reflection-and-source-generators/overview.ru.md)
- То же в других треках: [Python](../../../python/overview.ru.md) — генераторы списков, `itertools`
- Рецепты и библиотеки: [Пагинация и фильтрация](../../recipes/pagination-filtering/overview.ru.md)
- [Соединения в SQL (PostgreSQL)](../../../postgresql/modules/04-joins-and-subqueries/overview.ru.md)
- Аналог в Python: [Итераторы и генераторы](../../../python/modules/07-iterators-and-generators/overview.ru.md)
- Аналог в Python: [Comprehensions и функциональный стиль](../../../python/modules/08-comprehensions-and-functional/overview.ru.md)
- Аналог в Python: [Анализ данных (pandas, Polars)](../../../python/modules/21-data-analysis/overview.ru.md)
- [Дженерики и итераторы Go](../../../golang/modules/08-generics-and-iterators/overview.ru.md)
- [Замыкания и итераторы в Rust](../../../rust/modules/10-closures-and-iterators/overview.ru.md)
- Что стоит за `OrderBy`: [сортировки](../../../algorithms/modules/05-sorting/overview.ru.md)
- LINQ в разметке: [Blazor: компоненты и Razor](../../../blazor/modules/02-components-and-razor/overview.ru.md)
- [QuickGrid](../../../blazor/libraries/quickgrid/overview.ru.md)
- Все операторы: [07a · Каталог операторов LINQ](../07a-linq-operators-catalog/overview.ru.md) — поведение, выполнение и стоимость
