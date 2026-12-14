---
title: "09 · Поиск заказов по номеру"
lang: ru
track: csharp
kind: code-review
doc: task
slug: 09-order-search
part: 2
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 09 · Поиск заказов по номеру 🟡

🌐 **Русский** · [English](09-order-search.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

PR добавляет поиск заказов в многопользовательском (multi-tenant) приложении на EF Core.

- Пользователь видит только заказы клиентов своей организации (`tenantId` берётся из токена).
- Ищутся заказы, номер которых начинается с `prefix`; `prefix` пользователь вводит сам.
- Результат отсортирован по номеру, страницы нумеруются **с 1**.
- Если подходящих заказов достаточно, на странице ровно `pageSize` записей.
- Таблица заказов большая. `ShopContext` приходит из DI, на каждый HTTP-запрос свой.

## Код

`OrderSearch.cs`:

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop.Search;

public class Customer
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Name { get; set; } = "";
}

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public string Number { get; set; } = "";
}

public class ShopContext(DbContextOptions<ShopContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
}

public sealed record OrderItem(string Number, string CustomerName);

public sealed class OrderSearch(ShopContext db)
{
    public async Task<List<OrderItem>> FindAsync(
        int tenantId, string prefix, int page, int pageSize, CancellationToken ct = default)
    {
        var orders = await db.Orders
            .FromSqlRaw($"SELECT * FROM Orders WHERE Number LIKE '{prefix}%'")
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var result = new List<OrderItem>();

        foreach (var order in orders)
        {
            var customer = await db.Customers.FirstAsync(c => c.Id == order.CustomerId, ct);

            if (customer.TenantId == tenantId)
            {
                result.Add(new OrderItem(order.Number, customer.Name));
            }
        }

        return result;
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 2 блокера и 3 важные. Ещё есть два места, которые выглядят подозрительно, но верны.

</details>

<details><summary>Проблема 1</summary>

**Строка 34 · блокер · SQL-инъекция**

`prefix` подставляется в текст запроса. Ввод `' OR 1=1 --` отменяет условие, а дальше можно читать другие таблицы и менять данные. Компилятор предупреждает об этом (`EF1002`).

Исправление: LINQ (`o.Number.StartsWith(prefix)`) или `FromSql` с интерполяцией: он превращает значения в параметры.

**Комментарий к PR:** «Блокер: SQL-инъекция через `prefix`. Перепиши на LINQ».

</details>

<details><summary>Проблема 2</summary>

**Строки 34–36 · важно · постраничный вывод без `OrderBy`**

Без сортировки база не обещает порядок строк: страницы могут пересекаться и пропускать записи, а требование «отсортировано по номеру» не выполнено. Надёжный порядок должен быть однозначным: номер и затем `Id`.

Теста на это нет: на маленькой базе порядок случайно совпадает.

**Комментарий к PR:** «`Skip`/`Take` без `OrderBy` — нестабильные страницы. Добавь `OrderBy(Number).ThenBy(Id)`».

</details>

<details><summary>Проблема 3</summary>

**Строка 35 · важно · первая страница пропускается**

Страницы нумеруются с 1, а `Skip(page * pageSize)` на первой странице пропускает `pageSize` записей.

Исправление: `Skip((page - 1) * pageSize)` и проверка `page >= 1`.

**Комментарий к PR:** «Страницы с единицы: должно быть `(page - 1) * pageSize`».

</details>

<details><summary>Проблема 4</summary>

**Строки 41–48 · блокер · фильтр по организации после постраничной выборки**

Страница набирается из заказов всех организаций, и только потом чужие отбрасываются. Пользователь видит неполные или пустые страницы, хотя его заказы есть. А изоляция данных держится на проверке в цикле, которую легко потерять при правке.

Исправление: условие по `TenantId` в самом запросе, до `Skip`/`Take`. Надёжнее всего — глобальный фильтр запросов (query filter).

**Комментарий к PR:** «Блокер: фильтр tenant применяется после пагинации, страницы будут пустыми. Перенеси в запрос».

</details>

<details><summary>Проблема 5</summary>

**Строка 43 · важно · N+1 запрос**

На каждый заказ страницы выполняется отдельный запрос клиента: для 50 записей — 51 обращение к базе.

Исправление: проекция `Select(o => new OrderItem(o.Number, o.Customer.Name))` даёт один запрос с `JOIN`.

**Комментарий к PR:** «N+1: клиент загружается в цикле. Одна проекция решит это».

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

- **Строка 16.** `Customer Customer { get; set; } = null!;` — обычный способ описать обязательную навигацию при включённых nullable reference types.
- **Строка 28.** `ShopContext` не освобождается в `OrderSearch`. Так и нужно: его создаёт и освобождает контейнер DI.

</details>

<details><summary>Замечания вне счёта</summary>

Запросы только на чтение загружают отслеживаемые сущности: `AsNoTracking` или проекция это убирают. Не ограничен `pageSize`: клиент может запросить всю таблицу.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/OrderSearch.cs](code/Fixed/OrderSearch.cs), [code/Tests/SearchTests.cs](code/Tests/SearchTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~SearchTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [15 · EF Core](../modules/15-ef-core/overview.ru.md)
- [Пагинация и фильтрация](../recipes/pagination-filtering/overview.ru.md)
- [07 · LINQ](../modules/07-linq/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [EF Core: SQL queries](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)
- [EF Core: pagination](https://learn.microsoft.com/en-us/ef/core/querying/pagination)
- [EF Core: global query filters](https://learn.microsoft.com/en-us/ef/core/querying/filters)

</details>
