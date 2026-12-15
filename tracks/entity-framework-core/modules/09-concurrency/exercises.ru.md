---
title: "Упражнения: конкурентный доступ"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 09-concurrency
part: 2
tags: [ef-core, concurrency, optimistic-concurrency, concurrency-token, rowversion]
status: draft
updated: 2026-12-15
---

# Упражнения: конкурентный доступ

🌐 **Русский** · [English](exercises.en.md)

Решения — в [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), тесты — в `code/Tests`; запуск: `dotnet test` в папке `code/`.

## 1. Перевод денег

Переведите сумму со счёта Ada на счёт Linus одним `SaveChanges`.

<details><summary>Подсказка</summary>

Оба изменения в одной транзакции: или оба применены, или ни одного.

</details>

<details><summary>Решение</summary>

```csharp
ada.Balance -= amount;
linus.Balance += amount;
context.SaveChanges();
```

Для `30`: `(70, 80)`.

</details>

## 2. Списание с повтором

Спишите сумму с Ada; при конфликте повторите операцию в новом контексте не более трёх раз и верните баланс и число попыток.

<details><summary>Подсказка</summary>

Цикл `while (true)` с `catch ... when (attempts < 3)`.

</details>

<details><summary>Решение</summary>

```csharp
while (true)
{
    attempts++;
    using BankContext context = db.CreateContext();
    Account ada = context.Accounts.Single(a => a.Owner == "Ada");
    ada.Balance -= amount;
    try { context.SaveChanges(); return (db.BalanceOf("Ada"), attempts); }
    catch (DbUpdateConcurrencyException) when (attempts < 3) { }
}
```

Если конкурент добавил `5` до первой записи: `(95, 2)`.

</details>

## 3. Какие столбцы конфликтуют

Проверьте, падает ли сохранение устаревшего объекта, если изменён маркер, и если изменён только другой столбец.

<details><summary>Подсказка</summary>

Используйте два контекста и измените `Balance` в первом.

</details>

<details><summary>Решение</summary>

```csharp
(bool failedNote, _) = Conflict.NonTokenColumn(db);
(string exception, _) = Conflict.SecondWriterFails(db);
return (exception == nameof(DbUpdateConcurrencyException), failedNote);
```

Результат: `(true, true)` — маркер проверяется для любого обновления строки.

</details>

## 4. Атомарный вклад

Добавьте сумму на счёт Ada, не загружая его, и верните баланс.

<details><summary>Подсказка</summary>

`ExecuteUpdate` с `SetProperty`.

</details>

<details><summary>Решение</summary>

```csharp
context.Accounts.Where(a => a.Owner == "Ada")
    .ExecuteUpdate(s => s.SetProperty(a => a.Balance, a => a.Balance + amount));
```

Для `25`: `125`.

</details>
