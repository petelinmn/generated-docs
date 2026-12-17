---
title: "01 · Отчёт по оплаченным заказам"
lang: ru
track: entity-framework-core
kind: code-review
doc: task
slug: 01-paid-orders
part: 1
tags: [code-review]
versions: ".NET 11, EF Core 11, SQLite, xUnit v3"
status: draft
updated: 2026-12-16
---


# 01 · Отчёт по оплаченным заказам 🟢

🌐 **Русский** · [English](01-paid-orders.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Отчёт для страницы «Крупные заказы». Требования:

- `PaidOrdersOver(minTotal)` возвращает оплаченные заказы с суммой не меньше `minTotal` (в копейках): номер заказа, имя клиента, сумма. Сначала самые большие.
- В таблице заказов миллионы строк, а подходящих заказов десятки: фильтрация и сортировка выполняются в базе, одним запросом.
- Данные только читаются.

## Код

`PaidOrders.cs`:

```csharp
using Microsoft.EntityFrameworkCore;

namespace Review.PaidOrders;

public sealed class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public sealed class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public long TotalCents { get; set; }
    public bool Paid { get; set; }
}

public sealed record OrderRow(int OrderId, string Customer, long TotalCents);

public sealed class ShopDb(DbContextOptions<ShopDb> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
}

public static class Reports
{
    public static List<OrderRow> PaidOrdersOver(ShopDb db, long minTotal)
    {
        var rows = new List<OrderRow>();
        foreach (var order in db.Orders.ToList())
        {
            if (order.Paid && order.TotalCents >= minTotal)
            {
                var customer = db.Customers.Find(order.CustomerId)!;
                rows.Add(new OrderRow(order.Id, customer.Name, order.TotalCents));
            }
        }
        return rows.OrderByDescending(r => r.TotalCents).ToList();
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 32 · блокер · вся таблица загружается в память**

`ToList()` выполняет запрос без условий и приносит все миллионы заказов, а проверка `Paid` и `TotalCents` идёт уже в приложении. Условия должны быть частью запроса (`Where` до `ToList`), чтобы их выполнила база, а индексы работали.

**Комментарий к PR:** «Блокер: фильтр после `ToList()`»

</details>

<details><summary>Проблема 2</summary>

**Строка 32 · важно · загруженные сущности отслеживаются**

Отчёт только читает данные, но каждая сущность попадает в `ChangeTracker`, и контекст хранит их копии. Проекция в DTO не отслеживается; для сущностей используй `AsNoTracking()`.

**Комментарий к PR:** «Отслеживание не нужно: проекция или `AsNoTracking`»

</details>

<details><summary>Проблема 3</summary>

**Строка 36 · блокер · запрос на каждого клиента (N+1)**

`Find` обращается к базе всякий раз, когда клиента ещё нет в контексте: на отчёт из N клиентов уходит N+1 запросов, а время растёт с числом результатов. Подтяни связанные данные одним запросом: проекция `Select` с `o.Customer.Name` или `Include`.

**Комментарий к PR:** «Блокер: N+1, нужна проекция с навигацией»

</details>

<details><summary>Проблема 4</summary>

**Строка 40 · важно · сортировка в памяти**

Сортировка выполняется над уже загруженными данными. `OrderByDescending` должен стоять до материализации, и тогда он превратится в `ORDER BY` базы.

**Комментарий к PR:** «`OrderByDescending` до `ToList()`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 15.** Сумма в `long` копейках, а не в `decimal` или `double`, — правильный выбор: целые числа не накапливают погрешность, а провайдер SQLite не умеет сортировать `decimal` в `ORDER BY`.

</details>

<details><summary>Замечания вне счёта</summary>

Для запроса нужен индекс по `(Paid, TotalCents)`; без него база всё равно сканирует таблицу, хотя и не передаёт её по сети.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/PaidOrders.cs](code/Fixed/PaidOrders.cs), [code/Tests/PaidOrdersTests.cs](code/Tests/PaidOrdersTests.cs).

```bash
cd tracks/entity-framework-core/code-review/code
dotnet test --filter "FullyQualifiedName~PaidOrdersTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [Запросы LINQ](../modules/03-querying-with-linq/overview.ru.md)
- [Загрузка связанных данных](../modules/07-loading-related-data/overview.ru.md)
- [Производительность](../modules/13-performance/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Efficient querying](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying)
- [Tracking vs. no-tracking queries](https://learn.microsoft.com/en-us/ef/core/querying/tracking)
- [Loading related data](https://learn.microsoft.com/en-us/ef/core/querying/related-data/)

</details>
