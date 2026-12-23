---
title: "Внутреннее устройство: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 15-internals
part: 3
tags: [ef-core, expression-trees, iqueryable, linq-translation, internals]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Внутреннее устройство: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Запросы LINQ](../03-querying-with-linq/basics.ru.md), [C# · LINQ](../../../csharp/modules/07-linq/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 03](../03-querying-with-linq/basics.ru.md) запросы писались на LINQ и выполнялись базой как SQL. Откуда берётся SQL, если в коде лежит C#-лямбда? Ответ — деревья выражений: EF Core не вызывает ваш код, а читает его как данные. От понимания этого механизма зависит, почему одни запросы работают, другие падают с ошибкой «could not be translated», а третьи молча тянут всю таблицу. Этот модуль объясняет механизм на минимальном уровне, достаточном для повседневной работы.

Модуль отвечает на вопросы:

1. **Что такое дерево выражения** и чем оно отличается от делегата.
2. **Почему `Func` вместо `Expression` загружает всю таблицу.**
3. **Когда запрос выполняется** и как собирать его по частям.
4. **Как построить предикат во время выполнения.**
5. **Что значит «запрос не удалось перевести»** и как это исправить.

После модуля можно предсказать, во что превратится запрос, и найти типичную причину ошибок трансляции. Следующий шаг — [перехватчики и аудит](../16-interceptors-and-auditing/basics.ru.md).

## Подготовка

Нужен проект из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#подготовка) и модель магазина: [code/Examples/Shop.cs](code/Examples/Shop.cs) (полностью показана в [модуле 03](../03-querying-with-linq/basics.ru.md#подготовка)). Положите `Shop.cs` и `Ex02_Expressions.cs` рядом с `Program.cs`; тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Каждый пример получает свежую базу. В тестовых данных 6 товаров, у четырёх остаток больше 5.

## Путь запроса

Аналогия: письмо переводчику. Вы пишете запрос на C#, а базе нужен SQL. Переводчик (EF Core) не может выполнить вашу программу вместо базы, поэтому он читает запрос как текст и переводит его. «Текстом» служит дерево выражения: структура данных, описывающая, что вызывается и с чем. Компилятор C# строит её из лямбды, если метод принимает `Expression<Func<...>>`.

```mermaid
flowchart LR
    L["LINQ-запрос на C#"] --> E["Дерево выражения<br/>(данные)"]
    E --> T["EF Core:<br/>перевод и оптимизация"]
    T --> S["SQL-команда"]
    S --> DB[("База")]
    DB --> M["Материализация:<br/>строки → объекты"]
```

Каждый этап можно увидеть: дерево — через `query.Expression`, SQL — через `ToQueryString()`, команды — через журнал.

## Лямбда — это код или данные

Одна и та же запись `p => p.Stock > 5` может стать делегатом (кодом) или деревом выражения (данными) в зависимости от типа, в который её присваивают. Файл `Ex02_Expressions.cs`:

```csharp
// Example: why IQueryable takes expression trees, and how to build one by hand.
// Module: entity-framework-core/15-internals (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Expressions
{
    // A lambda is code (Func) or data (Expression<Func>). EF Core needs the data.
    public static (string delegateType, string expressionBody) Lambdas()
    {
        Func<Product, bool> func = p => p.Stock > 5;
        Expression<Func<Product, bool>> expression = p => p.Stock > 5;
        return (func.GetType().Name, expression.Body.ToString());
    }

    // The same filter as Func runs in memory after loading the whole table; as Expression it becomes SQL.
    public static (int rowsLoadedWithFunc, int rowsLoadedWithExpression) WhereTranslation(ShopDatabase db)
    {
        int Loaded(Func<ShopContext, IEnumerable<Product>> query)
        {
            int n = 0;
            using ShopContext c = db.CreateContext();
            // The tracker holds everything that was materialized.
            _ = query(c).ToList();
            n = c.ChangeTracker.Entries().Count();
            return n;
        }

        Func<Product, bool> func = p => p.Stock > 5;
        return (Loaded(c => c.Products.AsEnumerable().Where(func)), Loaded(c => c.Products.Where(p => p.Stock > 5)));
    }

    // Building a predicate at run time: p => p.<property> > value.
    public static IQueryable<Product> FilterBy(IQueryable<Product> source, string property, int value)
    {
        ParameterExpression p = Expression.Parameter(typeof(Product), "p");
        Expression body = Expression.GreaterThan(Expression.Property(p, property), Expression.Constant(value));
        return source.Where(Expression.Lambda<Func<Product, bool>>(body, p));
    }

    // A method EF Core cannot translate is an error at run time, not at compile time.
    public static bool UntranslatableFails(ShopDatabase db)
    {
        using ShopContext c = db.CreateContext();
        try
        {
            _ = c.Products.Where(p => Local(p.Name)).ToList();
            return false;
        }
        catch (InvalidOperationException e)
        {
            return e.Message.Contains("could not be translated");
        }
    }

    static bool Local(string name) => name.Length > 3;
}
```

Часть `Program.cs`:

```csharp
using Examples;

static ShopDatabase Fresh() => new();

Console.WriteLine(Expressions.Lambdas());
```

```text
(Func`2, (p.Stock > 5))
```

`Func<Product, bool>` — делегат: готовый скомпилированный код, его можно вызвать, но нельзя «прочитать». `Expression<Func<Product, bool>>` — дерево: у него есть тело (`Body`), которое печатается как `(p.Stock > 5)`: операция «больше», слева обращение к свойству `Stock`, справа константа `5`. EF Core обходит такое дерево и для каждого узла подбирает кусок SQL. `DbSet<T>` реализует `IQueryable<T>`, и его методы (`Where`, `Select`, `OrderBy`) принимают именно `Expression<Func<...>>`: так лямбда в запросе попадает в EF Core в виде данных.

## Func вместо Expression грузит всю таблицу

Если фильтр оказался делегатом, EF Core не может его перевести, и фильтрация идёт в памяти:

```csharp
using (var db = Fresh()) Console.WriteLine(Expressions.WhereTranslation(db));
```

```text
(6, 4)
```

Метод считает объекты, попавшие в трекер. С переменной типа `Func` (после `AsEnumerable()`) загружены все `6` товаров, а `Where` выполнен в C#; с лямбдой, превращённой в `Expression`, загружено только `4`, потому что условие `Stock > 5` ушло в SQL. Подвох: переменная типа `Func` вместо `Expression` компилируется без ошибок и даёт тот же результат, но тянет всю таблицу, а на миллионе строк это миллион объектов. Правило: фильтры, которые передаются отдельной переменной или параметром метода, объявляйте как `Expression<Func<...>>`.

## Построение запроса по частям

`IQueryable` накапливает вызовы в одно дерево, а SQL уходит только при перечислении (`ToList`, `foreach`, `Count`): это *отложенное выполнение*, знакомое по [модулю 03](../03-querying-with-linq/basics.ru.md#отложенное-выполнение). Поэтому запрос можно собирать по условиям:

```csharp
using var db = Fresh();
int commands = 0;
using var context = db.CreateContext(_ => commands++);

bool onlyInStock = true;
IQueryable<Product> query = context.Products;
if (onlyInStock) query = query.Where(p => p.Stock > 0);
query = query.OrderBy(p => p.Name);                  // still nothing sent
Console.WriteLine($"after build: {commands}");
query.ToList();                                      // one command
Console.WriteLine($"after ToList: {commands}");
Console.WriteLine(query.Expression);
```

```text
after build: 0
after ToList: 1
[Microsoft.EntityFrameworkCore.Query.EntityQueryRootExpression].Where(p => (p.Stock > 0)).OrderBy(p => p.Name)
```

Пока запрос собирался, команд не было (`0`). Последняя строка показывает накопленное дерево: корень (`EntityQueryRootExpression` — набор товаров), затем `Where` и `OrderBy`, добавленные в порядке вызова. При `ToList()` дерево целиком переведено в одну команду (`1`). Ветвления `if` на этапе сборки превращаются в разные деревья, а не в разные запросы: так строят фильтры списков с необязательными условиями.

## Динамический предикат

Когда имя свойства известно только во время выполнения (сортировка и фильтр по выбору пользователя), дерево строят вручную. Метод `FilterBy` собирает `p => p.<свойство> > значение`:

```csharp
using var db = Fresh();
using var context = db.CreateContext();

var names = Expressions.FilterBy(context.Products, "Stock", 5).OrderBy(p => p.Id).Select(p => p.Name);
Console.WriteLine(string.Join(", ", names));
Console.WriteLine(Expressions.FilterBy(context.Products, "Stock", 5).ToQueryString());
```

```text
C# in Depth, Robot, Puzzle, Cards
SELECT "p"."Id", "p"."CategoryId", "p"."Name", "p"."Price", "p"."Stock"
FROM "Products" AS "p"
WHERE "p"."Stock" > 5
```

Дерево, построенное руками, EF Core переводит так же, как построенное компилятором: условие ушло в `WHERE`. Построение работает с проверкой на этапе выполнения: несуществующее имя свойства (`"Nope"`) даёт `ArgumentException: Instance property 'Nope' is not defined for type 'Examples.Product'`. Имя свойства из пользовательского ввода обязательно сверяйте с белым списком: иначе пользователь выберет любое свойство, включая служебные.

## Ошибка трансляции появляется во время выполнения

Метод вашего кода EF Core не умеет превратить в SQL, потому что дерево содержит вызов, о котором провайдер ничего не знает. Компилятор при этом молчит: ошибка проявляется при выполнении.

```csharp
using (var db = Fresh()) Console.WriteLine(Expressions.UntranslatableFails(db));
```

```text
True
```

Вызов `Where(p => Local(p.Name))` (метод `Local` проверяет длину имени) завершился исключением `InvalidOperationException` со словами `could not be translated`. Полный текст сообщения подсказывает выход: `The LINQ expression 'DbSet<Product>().Where(p => H.Local(p.Name))' could not be translated ... Either rewrite the query in a form that can be translated, or switch to client evaluation explicitly by inserting a call to 'AsEnumerable' ...`. Есть два исправления:

1. Выразить условие через то, что EF Core умеет переводить: `p.Name.Length > 3`.
2. Явно перейти в память через `AsEnumerable()` перед проблемным вызовом (все строки до этой точки будут загружены, поэтому сначала отфильтруйте в базе всё, что можно).

EF Core намеренно не «додумывает» перевод молча: невидимая клиентская фильтрация скрывала бы проблему производительности.

## Когда использовать

| Ситуация | Что взять |
|---|---|
| Фильтр передаётся в метод параметром | `Expression<Func<T, bool>>` |
| Условия запроса зависят от ввода пользователя | сборка по частям (`IQueryable` + `if`) |
| Имя поля известно во время выполнения | построение `Expression` вручную (с белым списком) |
| Ошибка «could not be translated» | перепишите на переводимые члены или `AsEnumerable()` |
| Нужно понять, что отправится в базу | `ToQueryString()`, `query.Expression`, журнал команд |
| Сложная динамика (фильтры по многим полям) | специальные библиотеки построения предикатов или сырой SQL ([модуль 12](../12-raw-sql/basics.ru.md)) |

| Критерий | `Expression<Func<...>>` | `Func<...>` |
|---|---|---|
| Что это | дерево (данные) | скомпилированный код |
| Можно перевести в SQL | да | нет |
| Где выполняется условие | в базе | в памяти, после загрузки |
| Скорость на большой таблице | высокая | низкая (грузит всё) |
| Допустимые вызовы | только переводимые провайдером | любой код C# |

Деревья выражений используются не только в EF Core: тот же механизм применяют ORM (NHibernate, LINQ to SQL), провайдеры LINQ к другим источникам и библиотеки сопоставления. В Python похожую роль для запросов играют конструкторы выражений (SQLAlchemy), а в Java — Criteria API. Основы LINQ описаны в треке [C#](../../../csharp/modules/07-linq/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. Что вернёт <code>WhereTranslation</code>, если в тестовых данных не будет товаров с остатком больше 5?</summary>

`(N, 0)`, где `N` — число товаров в таблице: версия с `Func` всё равно загрузит все товары (`N`), а версия с `Expression` отфильтрует в базе и не загрузит ни одного.

</details>

<details>
<summary>2. Выполнится ли запрос в первой строке <code>var q = context.Products.Where(p =&gt; p.Stock &gt; 0);</code>?</summary>

Нет: `Where` лишь добавляет условие к дереву, и до перечисления (`ToList`, `foreach`, `Count`) команд не будет: `after build: 0`.

</details>

<details>
<summary>3. Как исправить ошибку трансляции, если метод вашего кода нужен в фильтре?</summary>

Либо выразить логику переводимыми членами (`p.Name.Length > 3`), либо сначала отфильтровать в базе всё, что можно, и перейти на клиентскую часть через `AsEnumerable()`, понимая, что остальные строки будут загружены.

</details>

## Типичные ошибки новичков

- ❌ Объявить фильтр как `Func<T, bool>` и передавать в `Where` источника `IQueryable` → ✅ `Expression<Func<T, bool>>`.
- ❌ Вызывать свои методы внутри запроса → ✅ переводимые члены или фильтр после `AsEnumerable()`.
- ❌ Ставить `AsEnumerable()` в начале цепочки → ✅ после всех переводимых фильтров.
- ❌ Строить предикат по имени свойства из ввода без проверки → ✅ белый список имён.
- ❌ Ждать, что запрос выполнится при присваивании → ✅ он выполняется при перечислении.
- ❌ Считать ошибку трансляции ошибкой EF Core → ✅ это сигнал: провайдер не знает такого вызова.

## Итоги

- Запрос EF Core — дерево выражения, которое EF Core читает и переводит в SQL; вашу лямбду он не вызывает.
- `Func` вместо `Expression` компилируется, но выполняет фильтр в памяти и грузит всю таблицу.
- `IQueryable` накапливает вызовы в одно дерево и выполняется при перечислении; запрос удобно собирать по частям.
- Дерево можно построить вручную (динамические предикаты), при этом имена свойств проверяют.
- Непереводимые вызовы дают `InvalidOperationException` («could not be translated») во время выполнения.

**Дальше:** контекст видит каждый запрос и каждое сохранение. Как вмешаться в этот процесс (вести аудит, менять команды) — в [перехватчиках и аудите](../16-interceptors-and-auditing/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — модель, метаданные, внутренние сервисы
- До этого: [14 · Тестирование](../14-testing/basics.ru.md)
- Следующий модуль: [16 · Перехватчики и аудит](../16-interceptors-and-auditing/basics.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [C# · LINQ](../../../csharp/modules/07-linq/overview.ru.md)

## Источники

- [How Queries Work](https://learn.microsoft.com/en-us/ef/core/querying/how-query-works)
- [Expression trees](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/expression-trees/)
