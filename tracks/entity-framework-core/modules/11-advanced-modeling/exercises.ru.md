---
title: "Упражнения: продвинутое моделирование"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 11-advanced-modeling
part: 2
tags: [ef-core, owned-types, inheritance, tph, tpt, tpc, value-conversion, json-columns, query-filters]
status: draft
updated: 2026-12-15
---

# Упражнения: продвинутое моделирование

🌐 **Русский** · [English](exercises.en.md)

Решения — в [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), тесты — в `code/Tests`; запуск: `dotnet test` в папке `code/`.

## 1. Поиск по владеемому типу

Верните имена клиентов, живущих в заданном городе (город — свойство владеемого `Address`).

<details><summary>Подсказка</summary>

`Where(c => c.Home!.City == city)`.

</details>

<details><summary>Решение</summary>

```csharp
context.Clients.Where(c => c.Home!.City == city).Select(c => c.Name).ToArray();
```

Для `London`: `["Ada"]`.

</details>

## 2. Статистика платежей

По иерархии TPH верните общую сумму всех платежей и число наличных.

<details><summary>Подсказка</summary>

`OfType<CashPayment>()`; сумму `decimal` на SQLite считайте в памяти.

</details>

<details><summary>Решение</summary>

```csharp
(context.Payments.AsEnumerable().Sum(p => p.Amount), context.Payments.OfType<CashPayment>().Count());
```

Для 10 (карта) + 5 + 7 (наличные): `(22, 2)`.

</details>

## 3. Мягкое удаление

Пометьте один документ удалённым и покажите число видимых и всех документов.

<details><summary>Подсказка</summary>

`IgnoreQueryFilters()` для общего числа.

</details>

<details><summary>Решение</summary>

```csharp
context.Docs.First().IsDeleted = true;
context.SaveChanges();
return (context.Docs.Count(), context.Docs.IgnoreQueryFilters().Count());
```

Результат: `(1, 2)`.

</details>

## 4. Поиск по JSON

Найдите документы, у которых в JSON-настройках есть заданный тег.

<details><summary>Подсказка</summary>

`Where(d => d.Settings.Tags.Contains(tag))`.

</details>

<details><summary>Решение</summary>

```csharp
context.Docs.Where(d => d.Settings.Tags.Contains(tag)).OrderBy(d => d.Title).Select(d => d.Title).ToArray();
```

Для `red`: `["x"]`.

</details>
