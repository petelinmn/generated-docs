---
title: "04 · Отчёт о продажах за период"
lang: ru
track: csharp
kind: code-review
doc: task
slug: 04-sales-report
part: 1
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 04 · Отчёт о продажах за период 🟢

🌐 **Русский** · [English](04-sales-report.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

PR добавляет отчёт о продажах за выбранный период.

- В отчёт входят только **оплаченные** заказы с датой от `from` до `to` включительно.
- Показатели: выручка, число заказов, средний чек с округлением до копеек.
- Три лучших покупателя по сумме покупок, от большей суммы к меньшей; при равенстве — по имени.
- Если подходящих заказов нет, отчёт состоит из нулей и пустого списка. Это не ошибка.
- `orders` читается из базы при каждом перечислении, поэтому перечислить его нужно один раз.

## Код

`SalesReport.cs`:

```csharp
namespace Shop.Reports;

public sealed record Order(string Customer, DateOnly Date, decimal Total, bool IsPaid);

public sealed record CustomerSpend(string Customer, decimal Spent);

public sealed record SalesReport(
    decimal Revenue, int Orders, decimal Average, IReadOnlyList<CustomerSpend> TopCustomers);

public static class SalesReportBuilder
{
    public static SalesReport Build(IEnumerable<Order> orders, DateOnly from, DateOnly to)
    {
        var inPeriod = orders.Where(o => o.Date >= from && o.Date <= to);

        var revenue = inPeriod.Where(o => o.IsPaid).Sum(o => o.Total);
        var count = inPeriod.Count();

        var top = inPeriod
            .Where(o => o.IsPaid)
            .GroupBy(o => o.Customer)
            .Take(3)
            .Select(g => new CustomerSpend(g.Key, g.Sum(o => o.Total)))
            .OrderByDescending(c => c.Spent)
            .OrderBy(c => c.Customer)
            .ToList();

        var average = Math.Round(revenue / count, 2, MidpointRounding.AwayFromZero);

        return new SalesReport(revenue, count, average, top);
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

**Строки 14–19 · важно · источник читается три раза**

`Where` выполняется отложенно: `inPeriod` — это описание запроса, а не результат. `Sum`, `Count` и `ToList` перечисляют `orders` заново, то есть делают три обращения к базе. Между ними данные могут измениться, и показатели отчёта перестанут сходиться друг с другом.

Исправление: один раз материализовать выборку через `ToList()` и считать по ней.

**Комментарий к PR:** «`inPeriod` перечисляется трижды, это три запроса к базе. Нужен один `ToList()`».

</details>

<details><summary>Проблема 2</summary>

**Строка 17 · важно · неоплаченные заказы в числе заказов**

Выручка считается по оплаченным заказам, а `count` — по всем за период. Число заказов завышено, средний чек занижен.

Исправление: один общий фильтр `IsPaid` и диапазона дат для всех показателей.

**Комментарий к PR:** «`count` не фильтрует по `IsPaid`: средний чек получается меньше настоящего».

</details>

<details><summary>Проблема 3</summary>

**Строка 22 · блокер · `Take(3)` стоит до сортировки**

Берутся первые три покупателя в порядке появления в данных, и только потом они сортируются. Лучший покупатель, оказавшийся четвёртым, в список не попадёт. На тестовых данных из трёх покупателей ошибка не видна.

Исправление: сначала агрегировать и сортировать, потом `Take(3)`.

**Комментарий к PR:** «Блокер: `Take(3)` берёт случайную тройку, а не лучшую. Перенеси после сортировки».

</details>

<details><summary>Проблема 4</summary>

**Строки 24–25 · важно · второй `OrderBy` отменяет первый**

`OrderBy` задаёт новый порядок с нуля. В результате список отсортирован по имени, а сумма влияет только на порядок при одинаковых именах, которых после группировки не бывает.

Исправление: `.OrderByDescending(c => c.Spent).ThenBy(c => c.Customer)`.

**Комментарий к PR:** «Для вторичного ключа нужен `ThenBy`, иначе сортировка по сумме теряется».

</details>

<details><summary>Проблема 5</summary>

**Строка 28 · блокер · деление на ноль на пустом периоде**

Если заказов нет, `count` равен 0, и деление `decimal` бросает `DivideByZeroException`. Требования говорят, что пустой отчёт — обычный случай.

Исправление: при нуле заказов возвращать средний чек 0.

**Комментарий к PR:** «Блокер: за период без заказов отчёт падает с `DivideByZeroException`».

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

- **Строка 14.** `o.Date <= to` действительно включает последний день: `Date` имеет тип `DateOnly`, времени в нём нет.
- **Строка 16.** `Sum` по пустой последовательности `decimal` возвращает 0, а не бросает исключение. Защищать нужно только деление.

</details>

<details><summary>Замечания вне счёта</summary>

Группировка по имени покупателя объединит двух разных людей с одинаковым именем: в модели нет идентификатора покупателя. Это вопрос к модели данных, и задать его автору стоит.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/SalesReport.cs](code/Fixed/SalesReport.cs), [code/Tests/SalesTests.cs](code/Tests/SalesTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~SalesTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [07 · LINQ](../modules/07-linq/overview.ru.md)
- [06 · Коллекции и обобщения](../modules/06-collections-and-generics/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Enumerable.ThenBy](https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.thenby)
- [Introduction to LINQ queries](https://learn.microsoft.com/en-us/dotnet/csharp/linq/get-started/introduction-to-linq-queries)

</details>
