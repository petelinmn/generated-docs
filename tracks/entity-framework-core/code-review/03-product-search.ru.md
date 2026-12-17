---
title: "03 · Поиск товаров"
lang: ru
track: entity-framework-core
kind: code-review
doc: task
slug: 03-product-search
part: 3
tags: [code-review]
versions: ".NET 11, EF Core 11, SQLite, xUnit v3"
status: draft
updated: 2026-12-16
---


# 03 · Поиск товаров 🔴

🌐 **Русский** · [English](03-product-search.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Поиск по названию для витрины; строка `term` приходит от пользователя. Требования:

- Товары, название которых **содержит** `term` без учёта регистра; символы `%` и `_` в запросе — обычные символы.
- Порядок: по названию, затем по номеру; страницы нумеруются с нуля.
- Размер страницы — от 1 до 100 (больше — усекается до 100, меньше 1 — ошибка).
- Данные только читаются.

## Код

`ProductSearch.cs`:

```csharp
using Microsoft.EntityFrameworkCore;

namespace Review.ProductSearch;

public sealed class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public sealed class StoreDb(DbContextOptions<StoreDb> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}

public static class Search
{
    public static async Task<List<Product>> Find(StoreDb db, string term, int page, int pageSize)
    {
        var sql = "SELECT * FROM Products WHERE Name LIKE '%" + term + "%'";
        return await db.Products
            .FromSqlRaw(sql)
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 1 блокер, 3 важные и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 20 · блокер · SQL-инъекция**

Строка пользователя вклеена в текст запроса. Значение `zzz' OR 1=1 OR Name LIKE '` превращает условие в «всегда истина» и отдаёт весь каталог; через `UNION` можно прочитать чужие таблицы. Значения передают параметрами: `FromSqlInterpolated`, а лучше обычный LINQ (`EF.Functions.Like`). `FromSqlRaw` со склейкой строк недопустим.

**Комментарий к PR:** «Блокер: SQL-инъекция, нужны параметры»

</details>

<details><summary>Проблема 2</summary>

**Строка 20 · важно · `%` и `_` не экранируются**

Даже с параметрами подстановочные символы пользователя остаются подстановочными: поиск «%» возвращает всё. Экранируй `\`, `%` и `_` и передай символ экранирования третьим аргументом `EF.Functions.Like`.

**Комментарий к PR:** «Экранируй подстановочные символы»

</details>

<details><summary>Проблема 3</summary>

**Строка 23 · важно · страницы без `ORDER BY`**

Порядок строк без `ORDER BY` не определён: страницы могут пересекаться или пропускать товары. По требованию порядок — название, затем номер; второй ключ делает порядок полностью определённым при одинаковых названиях.

**Комментарий к PR:** «Нужен `OrderBy(...).ThenBy(...)`»

</details>

<details><summary>Проблема 4</summary>

**Строка 24 · важно · размер страницы не ограничен**

Клиент просит `pageSize=1000000` и получает весь каталог: нагрузка и память. Ограничь сверху и проверяй нижнюю границу. Номер страницы тоже проверяют: отрицательный даёт неверное смещение.

**Комментарий к PR:** «Ограничь `pageSize` и проверь границы»

</details>

<details><summary>Проблема 5</summary>

**Строка 25 · мелочь · сущности отслеживаются без необходимости**

Результат только показывают, поэтому отслеживание изменений тратит память. Добавь `AsNoTracking()`.

**Комментарий к PR:** «nit: `AsNoTracking()`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 18.** Метод принимает контекст параметром, а не создаёт свой: так им управляет вызывающий (время жизни, транзакция), а тест подставляет базу в памяти. Это правильно.

</details>

<details><summary>Замечания вне счёта</summary>

`LIKE '%…%'` с ведущим `%` не использует обычный индекс, и на большой таблице нужен полнотекстовый поиск.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/ProductSearch.cs](code/Fixed/ProductSearch.cs), [code/Tests/ProductSearchTests.cs](code/Tests/ProductSearchTests.cs).

```bash
cd tracks/entity-framework-core/code-review/code
dotnet test --filter "FullyQualifiedName~ProductSearchTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [Сырой SQL](../modules/12-raw-sql/overview.ru.md)
- [Запросы LINQ](../modules/03-querying-with-linq/overview.ru.md)
- [Производительность](../modules/13-performance/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [SQL queries](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)
- [EF.Functions.Like](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbfunctionsextensions.like)
- [Pagination](https://learn.microsoft.com/en-us/ef/core/querying/pagination)

</details>
