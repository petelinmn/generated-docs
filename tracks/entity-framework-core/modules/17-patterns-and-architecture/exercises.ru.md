---
title: "Упражнения: паттерны и архитектура"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 17-patterns-and-architecture
part: 3
tags: [ef-core, repository, unit-of-work, ddd, aggregate, cqrs, dapper, specification, domain-events, code-review]
status: draft
updated: 2026-12-15
---

# Упражнения: паттерны и архитектура

🌐 **Русский** · [English](exercises.en.md)

Решения — в [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), тесты — в `code/Tests`; запуск: `dotnet test` в папке `code/`.

## 1. Спецификация «оформленные корзины клиента»

Составьте из двух спецификаций условие «оформлена и принадлежит клиенту» и посчитайте корзины Ada, если в базе: Ada оформлена, Ada открыта, Linus оформлена.

<details><summary>Подсказка</summary>

`new Spec<Cart>(c => c.Status == CartStatus.CheckedOut).And(new Spec<Cart>(c => c.Customer == customer))`.

</details>

<details><summary>Решение</summary>

```csharp
var spec = new Spec<Cart>(c => c.Status == CartStatus.CheckedOut)
    .And(new Spec<Cart>(c => c.Customer == customer));
spec.Apply(context.Carts).Count();
```

Результат: `1`.

</details>

## 2. Чтение через Dapper

Верните для каждой корзины пару «идентификатор, число позиций» ручным SQL по соединению EF Core.

<details><summary>Подсказка</summary>

`context.Database.GetDbConnection()`, `LEFT JOIN CartLines`, тип строки — `record CartRow(long Id, string Customer, long Items)`.

</details>

<details><summary>Решение</summary>

```csharp
connection.Query<CartRow>(
    "SELECT c.Id, c.Customer, COUNT(l.Id) AS Items FROM Carts c LEFT JOIN CartLines l ON l.CartId = c.Id GROUP BY c.Id, c.Customer ORDER BY c.Id")
    .Select(r => (r.Id, r.Items));
```

Результат: `(1, 2)`, `(2, 1)`.

</details>

## 3. Инвариант пустой корзины

Какое сообщение даёт `new Cart("Ada").CheckOut()`?

<details><summary>Подсказка</summary>

Проверка — в начале `CheckOut`.

</details>

<details><summary>Решение</summary>

```csharp
try { new Cart("Ada").CheckOut(); }
catch (InvalidOperationException e) { return e.Message; }
```

Результат: `An empty cart cannot be checked out.`

</details>

## 4. Очередь событий

Сколько событий держит агрегат после `CheckOut` и сколько после `SaveChanges` с перехватчиком `DomainEventInterceptor`?

<details><summary>Подсказка</summary>

Перехватчик очищает события после отправки.

</details>

<details><summary>Решение</summary>

```csharp
int held = cart.Events.Count;      // before SaveChanges
context.SaveChanges();
int heldAfter = cart.Events.Count; // the interceptor cleared them
```

Результат: `(1, 0)`.

</details>
