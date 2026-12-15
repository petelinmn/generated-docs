---
title: "Транзакции: экспертная теория"
lang: ru
track: entity-framework-core
kind: module
doc: expert
slug: 10-transactions
part: 2
tags: [ef-core, transactions, savepoint, isolation-level, execution-strategy]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Транзакции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Код: [Ex04_Strategy.cs](code/Examples/Ex04_Strategy.cs).

## Под капотом

- **Неявная транзакция.** `SaveChanges` через `IRelationalConnection` открывает транзакцию, если команд несколько (или всегда — по `AutoTransactionBehavior`), выполняет пакеты, затем фиксирует. Если уже есть `CurrentTransaction`, использует её.
- **Стратегия выполнения.** `IExecutionStrategy` оборачивает действие в цикл: `Execute(() => ...)` вызывает делегат, при исключении, которое `ShouldRetryOn` считает временным, ждёт и повторяет, пока не исчерпает `maxRetryCount`; после этого бросает `RetryLimitExceededException`. По умолчанию для SQLite — `NonRetryingExecutionStrategy` (проверено), для SQL Server — включается явно `EnableRetryOnFailure()`.
- **Почему повторяется вся единица.** Если сбой пришёл при `Commit`, неизвестно, применены ли изменения. Поэтому делегат должен содержать транзакцию целиком и быть повторяемым.
- **Зачем `Clear` при повторе.** Контекст хранит состояния прошлой попытки: после отката база «забыла» вставку, а трекер — нет, и следующая попытка упирается в конфликт идентичности (см. подвохи).
- **`TransactionScope`.** Поддерживается на уровне ADO.NET провайдера: подключение входит в ambient-транзакцию; для SQL Server работает, для других провайдеров зависит от реализации. Распределённые транзакции в .NET Core ограничены.

## Справочник

| API | Что делает |
|---|---|
| `Database.BeginTransaction([isolation])` | явная транзакция |
| `IDbContextTransaction.Commit/Rollback` | завершение |
| `CreateSavepoint` / `RollbackToSavepoint` / `ReleaseSavepoint` | точки сохранения |
| `Database.UseTransaction(dbTransaction)` | присоединиться к чужой |
| `Database.CurrentTransaction` | текущая транзакция или `null` |
| `Database.AutoTransactionBehavior` | `WhenNeeded` / `Always` / `Never` |
| `Database.CreateExecutionStrategy()` | стратегия выполнения |
| `EnableRetryOnFailure(...)` | включить повторы (SQL Server, Npgsql) |
| `ExecutionStrategy.ShouldRetryOn(ex)` | какие ошибки считать временными |
| `ExecutionStrategy.Execute / ExecuteAsync` | выполнить единицу с повторами |
| `RetryLimitExceededException` | повторы исчерпаны |

## Подвохи

### Подвох 1. Повтор с «грязным» трекером

Вторая попытка с тем же контекстом без `ChangeTracker.Clear()` падает: первая вставка получила ключ 7, откат вернул счётчик, новая вставка снова получает 7 — конфликт идентичности: `DbUpdateException` с внутренним `InvalidOperationException` (проверено). Решение — `Clear()` в начале единицы или новый контекст на попытку.

### Подвох 2. Явная транзакция вне `Execute` при включённых повторах

Если стратегия повторяет, `BeginTransaction` **обязательно** должен быть внутри делегата `Execute`, иначе при включённых повторах EF Core выбросит `InvalidOperationException` («стратегия не поддерживает пользовательские транзакции»).

> ⚠️ Проверить: исключение для транзакции вне `Execute` описано по документации и в примерах не воспроизводилось (на SQLite стратегия не повторяет).

### Подвох 3. Побочные эффекты внутри повторяемой единицы

Отправка письма или вызов API внутри делегата выполнится несколько раз. Выносите их за пределы или делайте идемпотентными.

### Подвох 4. `AutoTransactionBehavior.Never`

Ошибка на втором из двух объектов оставляет в базе первый (проверено: `1`). Без явной транзакции вы теряете атомарность `SaveChanges`.

### Подвох 5. Неизвестный исход при сбое `Commit`

Разрыв соединения на фиксации не говорит, применилась ли транзакция. Повторяемая единица должна быть идемпотентной или проверять результат.

### Подвох 6. Нетранзиентные ошибки не повторяются

`InvalidOperationException` не вызывает повторов: одна попытка (проверено). Список временных ошибок задаёт `ShouldRetryOn`; предел — `RetryLimitExceededException` после 4 попыток (первая + 3 повтора, проверено).

## Чек-лист code review

- [ ] Явная транзакция есть там, где атомарной должна быть цепочка шагов, и нет вокруг одного `SaveChanges`.
- [ ] `Commit` стоит в конце успешного пути; транзакция короткая, без внешних вызовов внутри.
- [ ] `AutoTransactionBehavior.Never` не используется без явной транзакции.
- [ ] Повторяемая единица внутри `Execute` начинается с `ChangeTracker.Clear()` и не имеет побочных эффектов.
- [ ] Уровень изоляции выбран осознанно и проверен на реальной СУБД.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| Неявная транзакция | ничего писать не нужно | только один `SaveChanges` |
| Явная транзакция | атомарность нескольких шагов | дольше блокировки |
| Стратегия выполнения | устойчивость к временным сбоям | повторяемость кода, нет пользовательских транзакций вне `Execute` |
| `TransactionScope` | ambient-модель | зависит от провайдера, распределённые ограничены |
| Сага / компенсации | между сервисами | сложность |

## Вопросы с собеседований

**1. Атомарен ли `SaveChanges`?**

<details><summary>Ответ</summary>

Да: он выполняется в транзакции; при ошибке откатывается всё (проверено: ни одной записи).

</details>

**2. Когда нужна явная транзакция?**

<details><summary>Ответ</summary>

Когда атомарной должна быть цепочка: несколько `SaveChanges`, `ExecuteUpdate`, сырой SQL.

</details>

**3. Что произойдёт, если выйти из `using` без `Commit`?**

<details><summary>Ответ</summary>

Транзакция откатится при `Dispose` (проверено: 6 товаров).

</details>

**4. Что такое точка сохранения?**

<details><summary>Ответ</summary>

Метка внутри транзакции, к которой можно откатиться, не отменяя предыдущую работу (`CreateSavepoint`/`RollbackToSavepoint`).

</details>

**5. (Подвох) `AutoTransactionBehavior.Never` и ошибка на втором объекте — что в базе?**

<details><summary>Ответ</summary>

Первый объект сохранён (проверено: `1`): атомарность потеряна.

</details>

**6. Как разделить транзакцию между двумя контекстами?**

<details><summary>Ответ</summary>

Одно соединение и `UseTransaction(dbTransaction)` у второго контекста.

</details>

**7. Что такое стратегия выполнения и зачем она?**

<details><summary>Ответ</summary>

Объект, повторяющий единицу работы целиком при временных сбоях; нужен для облачных баз.

</details>

**8. (Подвох) Почему повторяемую единицу нужно начинать с `ChangeTracker.Clear()`?**

<details><summary>Ответ</summary>

Иначе трекер хранит состояние отменённой попытки и вторая вставка упирается в конфликт идентичности (проверено).

</details>

**9. Сколько раз выполнится делегат при `maxRetryCount: 3`, если всегда бросает временную ошибку?**

<details><summary>Ответ</summary>

4 раза, затем `RetryLimitExceededException` (проверено).

</details>

**10. Повторяются ли нетранзиентные ошибки?**

<details><summary>Ответ</summary>

Нет: одна попытка и исходное исключение (проверено).

</details>

**11. Какие уровни изоляции вы знаете и что даёт `Serializable`?**

<details><summary>Ответ</summary>

`ReadUncommitted`, `ReadCommitted`, `RepeatableRead`, `Serializable`, `Snapshot`; `Serializable` исключает аномалии ценой блокировок или повторов. Поддержка зависит от СУБД.

</details>

## Шпаргалка

```text
SaveChanges                 уже атомарен
BeginTransaction/Commit     несколько шагов; без Commit — откат
Savepoint                   откат части
UseTransaction              общая транзакция (одно соединение)
ExecutionStrategy.Execute   повтор всей единицы; Clear() в начале
AutoTransactionBehavior     Never — частичный результат
```

## Связанные материалы

- [Обзор](overview.ru.md), [базовая](basics.ru.md), [продвинутая](advanced.ru.md)
- [C# · EF Core, экспертная теория](../../../csharp/modules/15-ef-core/expert.ru.md)
- [PostgreSQL — транзакции и изоляция](../../../postgresql/overview.ru.md)
- [Microsoft SQL Server — транзакции и изоляция](../../../mssql/overview.ru.md)

## Источники

- [Connection Resiliency](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency)
- [Using Transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
- [Isolation levels](https://learn.microsoft.com/en-us/dotnet/api/system.data.isolationlevel)
